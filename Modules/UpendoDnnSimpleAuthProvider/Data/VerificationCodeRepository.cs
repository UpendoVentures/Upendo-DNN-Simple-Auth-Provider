/*
Copyright © Upendo Ventures, LLC

Permission is hereby granted, free of charge, to any person obtaining a copy of this software and 
associated documentation files (the "Software"), to deal in the Software without restriction, 
including without limitation the rights to use, copy, modify, merge, publish, distribute, sublicense, 
and/or sell copies of the Software, and to permit persons to whom the Software is furnished to do so, 
subject to the following conditions:

The above copyright notice and this permission notice shall be included in all copies or substantial 
portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR IMPLIED, INCLUDING BUT 
NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY, FITNESS FOR A PARTICULAR PURPOSE AND 
NONINFRINGEMENT. IN NO EVENT SHALL THE AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES 
OR OTHER LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM, OUT OF OR IN 
CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE SOFTWARE.
 */

using DotNetNuke.Common.Utilities;
using DotNetNuke.Data;
using DotNetNuke.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using UpendoVentures.Auth.UpendoDnnSimpleAuthProvider.Models;

namespace UpendoVentures.Auth.UpendoDnnSimpleAuthProvider.Data
{
    public interface IVerificationCodeRepository
    {
        void CreateItem(VerificationCode t);
        void DeleteItem(int Id);
        void DeleteItem(VerificationCode t);
        IEnumerable<VerificationCode> GetItems();
        VerificationCode GetItem(int Id);
        VerificationCode GetItemByUsername(string username);
        bool TryReplaceValidationPacket(int id, string expectedPacket, string newPacket);
        void UpdateItem(VerificationCode t);
    }

    public class VerificationCodeRepository : ServiceLocator<IVerificationCodeRepository, VerificationCodeRepository>, IVerificationCodeRepository
    {
        public void CreateItem(VerificationCode t)
        {
            using (IDataContext ctx = DataContext.Instance())
            {
                var rep = ctx.GetRepository<VerificationCode>();
                rep.Insert(t);
            }
        }

        public void DeleteItem(int Id)
        {
            var t = GetItem(Id);
            DeleteItem(t);
        }

        public void DeleteItem(VerificationCode t)
        {
            using (IDataContext ctx = DataContext.Instance())
            {
                var rep = ctx.GetRepository<VerificationCode>();
                rep.Delete(t);
            }
        }

        public IEnumerable<VerificationCode> GetItems()
        {
            IEnumerable<VerificationCode> t;
            using (IDataContext ctx = DataContext.Instance())
            {
                var rep = ctx.GetRepository<VerificationCode>();
                t = rep.Get();
            }
            return t;
        }

        public VerificationCode GetItem(int Id)
        {
            VerificationCode t;
            using (IDataContext ctx = DataContext.Instance())
            {
                var rep = ctx.GetRepository<VerificationCode>();
                t = rep.GetById(Id);
            }
            return t;
        }

        /// <summary>
        /// Gets the current verification record for a user with a single parameterized query.
        /// Duplicate records (for example from two quick requests) are removed, keeping the newest.
        /// Records dated in the future (stored before timestamps moved to UTC, or from clock changes)
        /// are removed so they cannot extend a code's lifetime or a lockout.
        /// </summary>
        /// <param name="username">The DNN username. Matching follows the database collation.</param>
        /// <returns>The current record, or null when the user has none.</returns>
        public VerificationCode GetItemByUsername(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                return null;
            }

            using (IDataContext ctx = DataContext.Instance())
            {
                var rep = ctx.GetRepository<VerificationCode>();
                var items = rep.Find("WHERE Username = @0", username.Trim())
                    .OrderByDescending(x => x.Id)
                    .ToList();

                if (items.Count == 0)
                {
                    return null;
                }

                foreach (var duplicate in items.Skip(1))
                {
                    rep.Delete(duplicate);
                }

                var current = items[0];
                if (current.CreatedOnDate > DateTime.UtcNow.Add(AllowedClockSkew))
                {
                    rep.Delete(current);
                    return null;
                }

                return current;
            }
        }

        private static readonly TimeSpan AllowedClockSkew = TimeSpan.FromMinutes(5);

        /// <summary>
        /// Replaces a record's validation packet only if it still holds the expected value, in one statement.
        /// Concurrent requests therefore cannot both use the same code or both count the same failure.
        /// </summary>
        /// <returns>True when this call made the change.</returns>
        public bool TryReplaceValidationPacket(int id, string expectedPacket, string newPacket)
        {
            if (expectedPacket == null || newPacket == null)
            {
                return false;
            }

            var provider = DataProvider.Instance();
            var sql = "UPDATE " + provider.DatabaseOwner + "[" + provider.ObjectQualifier + "Upendo_SimpleAuthVerification] "
                + "SET [ValidationPacket] = @0 WHERE [Id] = @1 AND [ValidationPacket] = @2; SELECT @@ROWCOUNT;";

            int affected;
            using (IDataContext ctx = DataContext.Instance())
            {
                affected = ctx.ExecuteScalar<int>(System.Data.CommandType.Text, sql, newPacket, id, expectedPacket);
            }

            // Keep the repository cache (see the Cacheable attribute on the model) in step with the table.
            DataCache.RemoveCache("ValidationPacket");
            return affected == 1;
        }

        public void UpdateItem(VerificationCode t)
        {
            using (IDataContext ctx = DataContext.Instance())
            {
                var rep = ctx.GetRepository<VerificationCode>();
                rep.Update(t);
            }
        }

        protected override System.Func<IVerificationCodeRepository> GetFactory()
        {
            return () => new VerificationCodeRepository();
        }
   
    }
}