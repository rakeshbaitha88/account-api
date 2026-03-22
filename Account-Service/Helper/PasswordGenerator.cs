using System.Security.Cryptography;
using System.Text;

namespace Account_Service.Helper
{
    public static class PasswordGenerator
    {
        public static string GeneratePassword()
        {
            const string letters = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
            const string specials = "@#$%&*";
            const string digits = "0123456789";

            var sb = new StringBuilder();

            sb.Append(GetRandomChar(letters, 3));
            sb.Append(GetRandomChar(specials, 2));
            sb.Append(GetRandomChar(digits, 4));

            return sb.ToString();
        }

        private static string GetRandomChar(string chars, int length)
        {
            var result = new char[length];
            for (int i = 0; i < length; i++)
            {
                int index = RandomNumberGenerator.GetInt32(chars.Length);
                result[i] = chars[index];
            }
            return new string(result);
        }
    }
}
