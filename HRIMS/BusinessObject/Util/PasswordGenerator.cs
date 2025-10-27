using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Util
{
    public class PasswordGenerator
    {
        private static readonly Random _random = new Random();
        private const string Uppercase = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        private const string Lowercase = "abcdefghijklmnopqrstuvwxyz";
        private const string Digits = "0123456789";
        private const string SpecialChars = "!@#$%^&*()-_=+<>?";

        public static string GenerateRandomPassword(int length = 12)
        {
            if (length < 6) length = 6;

            StringBuilder password = new StringBuilder();

            password.Append(Uppercase[_random.Next(Uppercase.Length)]);
            password.Append(Lowercase[_random.Next(Lowercase.Length)]);
            password.Append(Digits[_random.Next(Digits.Length)]);
            password.Append(SpecialChars[_random.Next(SpecialChars.Length)]);

            string allChars = Uppercase + Lowercase + Digits + SpecialChars;
            for (int i = 4; i < length; i++)
            {
                password.Append(allChars[_random.Next(allChars.Length)]);
            }

            return new string(password.ToString().OrderBy(x => _random.Next()).ToArray());
        }
    }
}
