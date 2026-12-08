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
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.PeerToPeer;
using DotNetNuke.Common.Utilities;
using System.Web.UI.WebControls;
using DotNetNuke.Entities.Users;
using DotNetNuke.Security.Membership;
using DotNetNuke.Security.Roles;
using DotNetNuke.Services.Localization;
using DotNetNuke.UI.Skins.Controls;
using UpendoVentures.Auth.UpendoDnnSimpleAuthProvider.Data;
using DotNetNuke.Entities.Portals;
using System.Web;

namespace UpendoVentures.Auth.UpendoDnnSimpleAuthProvider.Components
{
    /// <summary>
    /// Class containing various methods used in Login.ascx.cs
    /// </summary>
    public class UtilityMethods
    {
        /// <summary>
        /// Checks an entered verification code for a user. A matching code works once; a code stops
        /// working after it expires or after too many incorrect entries.
        /// </summary>
        /// <param name="userName">The DNN username.</param>
        /// <param name="code">The code the user entered.</param>
        public static VerificationCodeResult VerifyCode(string userName, string code)
        {
            var objUser = UserController.GetUserByName(userName);
            if (objUser == null)
            {
                return VerificationCodeResult.NotRequested;
            }

            var input = (code ?? string.Empty).Trim();

            // Each change is a compare-and-swap on the stored value. When another request changed it
            // first, read it again and re-evaluate so every incorrect entry is counted.
            for (var attempt = 0; attempt < MaxUpdateAttempts; attempt++)
            {
                var record = VerificationCodeRepository.Instance.GetItemByUsername(objUser.Username);
                if (record == null)
                {
                    return VerificationCodeResult.NotRequested;
                }

                // An expired record is kept so the limit on requesting new codes still applies;
                // the next request replaces it.
                if (record.ExpirationDate <= DateTime.UtcNow)
                {
                    return VerificationCodeResult.Expired;
                }

                if (record.ValidationPacket == VerificationCodeProtector.LockedValue)
                {
                    return VerificationCodeResult.Locked;
                }

                if (!VerificationCodeProtector.TryRead(record.ValidationPacket, out var failures, out var salt, out var hash))
                {
                    // Used, or stored by an earlier version.
                    return VerificationCodeResult.Invalid;
                }

                if (failures >= VerificationCodeProtector.MaxFailedAttempts)
                {
                    return VerificationCodeResult.Locked;
                }

                if (VerificationCodeProtector.Matches(input, salt, hash))
                {
                    // Only the request that marks the code as used may sign in with it.
                    if (VerificationCodeRepository.Instance.TryReplaceValidationPacket(record.Id, record.ValidationPacket, VerificationCodeProtector.UsedValue))
                    {
                        return VerificationCodeResult.Valid;
                    }

                    continue;
                }

                var updated = VerificationCodeProtector.WithFailure(failures, salt, hash);
                if (VerificationCodeRepository.Instance.TryReplaceValidationPacket(record.Id, record.ValidationPacket, updated))
                {
                    return updated == VerificationCodeProtector.LockedValue
                        ? VerificationCodeResult.Locked
                        : VerificationCodeResult.Invalid;
                }
            }

            return VerificationCodeResult.Invalid;
        }

        private const int MaxUpdateAttempts = 10;


        // This method calculates the difference in seconds between the current UTC time
        // and the provided DateTime value, which is stored in UTC.
        // Parameters:
        // - DateTime DateTimeStored: The UTC DateTime value to calculate the difference from.
        // Returns:
        // - int: The difference in seconds between the current time and the provided DateTime.
        public static int CalculateDifferenceInSeconds(DateTime DateTimeStored)
        {
            // Get the current time
            DateTime currentTime = DateTime.UtcNow;

            // Calculate the difference between the current time and the provided DateTime
            TimeSpan difference = currentTime - DateTimeStored;

            // Get the total difference in seconds
            int differenceInSeconds = (int)difference.TotalSeconds;

            // Return the difference in seconds
            return differenceInSeconds;
        }

        // This method takes a total number of seconds and formats it into a string representation
        // in the format "hours:minutes:seconds".
        // Parameters:
        // - int totalSeconds: The total number of seconds to be formatted.
        // Returns:
        // - string: A formatted string representing the time in "hours:minutes:seconds" format.
        public static string FormatTime(int totalSeconds)
        {
            // Calculate the number of hours by dividing the totalSeconds by 3600 (60 seconds * 60 minutes)
            int hours = totalSeconds / 3600;

            // Calculate the remaining minutes after removing the hours, by using the modulo operator (%)
            // to get the remainder when dividing by 3600, and then dividing that by 60 (60 seconds per minute).
            int minutes = (totalSeconds % 3600) / 60;

            // Calculate the remaining seconds after removing both the hours and minutes, using the modulo operator (%)
            // to get the remainder when dividing by 60 (60 seconds per minute).
            int seconds = totalSeconds % 60;

            // Return the formatted time as a string using string interpolation.
            // The ":D2" format specifier ensures that both minutes and seconds are displayed as two digits,
            // with leading zeros if necessary.
            return $"{hours}:{minutes:D2}:{seconds:D2}";
        }

        // This method is used to retrieve the complete URL of a site's logo
        public static string GetSiteIconUrl()
        {
            // Get the configuration of the current portal using the PortalController's instance
            var portalSettings = DnnGlobal.Instance.GetCurrentPortalSettings();

            // Get the filename of the site logo from the portal settings
            string logoFile = portalSettings.LogoFile;

            // Build the complete URL of the logo by combining portal alias, home directory, and logo filename
            string portalAlias = portalSettings.DefaultPortalAlias;
            string portalHomeDirectory = portalSettings.HomeDirectory;
            string completeLogoUrl = $"{portalAlias}{portalHomeDirectory}{logoFile}";
            bool isSecureConnection = HttpContext.Current.Request.IsSecureConnection;

            string logoUrl = isSecureConnection ? "https://" + completeLogoUrl : "http://" + completeLogoUrl;

            // Return the complete logo URL
            return logoUrl;
        }
    }

    /// <summary>
    /// The outcome of checking an entered verification code.
    /// </summary>
    public enum VerificationCodeResult
    {
        /// <summary>The code matched and has now been used.</summary>
        Valid,

        /// <summary>The code did not match, or was already used.</summary>
        Invalid,

        /// <summary>The code has expired.</summary>
        Expired,

        /// <summary>The code was entered incorrectly too many times.</summary>
        Locked,

        /// <summary>No code has been requested for the user.</summary>
        NotRequested,
    }
}
