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

using System;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace UpendoVentures.Auth.UpendoDnnSimpleAuthProvider.Components
{
    /// <summary>
    /// Stores verification codes as salted, one-way hashes and tracks failed entries.
    /// </summary>
    /// <remarks>
    /// A stored value has the form <c>2|failures|salt|hash</c>. The code itself is never stored.
    /// Values that are used, locked, or written by an earlier version never match any code.
    /// </remarks>
    public static class VerificationCodeProtector
    {
        /// <summary>The number of incorrect entries allowed before a code stops working.</summary>
        public const int MaxFailedAttempts = 5;

        /// <summary>The stored value of a code that has already been used to sign in.</summary>
        public const string UsedValue = "2|used";

        /// <summary>The stored value of a code that was entered incorrectly too many times.</summary>
        public const string LockedValue = "2|locked";

        private const int MaxCodeLength = 64;
        private const string Version = "2";
        private const char Separator = '|';
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 10000;

        /// <summary>
        /// Creates the stored value for a new code.
        /// </summary>
        public static string Protect(string code)
        {
            if (string.IsNullOrEmpty(code))
            {
                throw new ArgumentException("A verification code is required.", nameof(code));
            }

            var salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            return Format(0, salt, Hash(code, salt));
        }

        /// <summary>
        /// Reads a stored value. Returns false when it cannot accept a code (used, locked, or an older format).
        /// </summary>
        public static bool TryRead(string storedValue, out int failures, out byte[] salt, out byte[] hash)
        {
            failures = 0;
            salt = null;
            hash = null;

            if (string.IsNullOrEmpty(storedValue))
            {
                return false;
            }

            var parts = storedValue.Split(Separator);
            if (parts.Length != 4 || parts[0] != Version)
            {
                return false;
            }

            if (!int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out failures))
            {
                return false;
            }

            try
            {
                salt = Convert.FromBase64String(parts[2]);
                hash = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            return salt.Length == SaltSize && hash.Length == HashSize;
        }

        /// <summary>
        /// Checks an entered code against a stored salt and hash in constant time.
        /// </summary>
        public static bool Matches(string code, byte[] salt, byte[] hash)
        {
            // Codes are short; refusing long input keeps each check cheap.
            if (string.IsNullOrEmpty(code) || code.Length > MaxCodeLength || salt == null || hash == null)
            {
                return false;
            }

            var candidate = Hash(code, salt);
            var difference = candidate.Length ^ hash.Length;
            for (var i = 0; i < candidate.Length && i < hash.Length; i++)
            {
                difference |= candidate[i] ^ hash[i];
            }

            return difference == 0;
        }

        /// <summary>
        /// Returns the stored value after one more incorrect entry.
        /// </summary>
        public static string WithFailure(int failures, byte[] salt, byte[] hash)
        {
            var next = failures + 1;
            return next >= MaxFailedAttempts ? LockedValue : Format(next, salt, hash);
        }

        private static string Format(int failures, byte[] salt, byte[] hash)
        {
            return string.Join(
                Separator.ToString(),
                Version,
                failures.ToString(CultureInfo.InvariantCulture),
                Convert.ToBase64String(salt),
                Convert.ToBase64String(hash));
        }

        private static byte[] Hash(string code, byte[] salt)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(Encoding.UTF8.GetBytes(code), salt, Iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(HashSize);
            }
        }
    }
}
