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

using System.Security.Cryptography;
using System.Text;

namespace UpendoVentures.Auth.UpendoDnnSimpleAuthProvider.Components
{
    public class RandomCodeGenerator
    {
        private const string CharSet = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
        private const int CodeLength = 8;

        // Largest multiple of the character set size that fits in a byte; higher bytes are discarded
        // so every character is equally likely.
        private const int AcceptLimit = 256 - (256 % 62);

        public static string Generate()
        {
            var codeBuilder = new StringBuilder(CodeLength);
            var buffer = new byte[CodeLength * 2];

            using (var rng = RandomNumberGenerator.Create())
            {
                while (codeBuilder.Length < CodeLength)
                {
                    rng.GetBytes(buffer);
                    foreach (var value in buffer)
                    {
                        if (value >= AcceptLimit)
                        {
                            continue;
                        }

                        codeBuilder.Append(CharSet[value % CharSet.Length]);
                        if (codeBuilder.Length == CodeLength)
                        {
                            break;
                        }
                    }
                }
            }

            return codeBuilder.ToString();
        }
    }
}
