using System.Security.Cryptography;
using System.Text;

namespace Account_Service.CognitoAuth
{
    public static class HashHelper
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="hashpassword"></param>
        /// <returns></returns>
        // ReSharper disable once InconsistentNaming
        public static string CreateHashSHA512(string hashpassword)
        {

            var bytes = Encoding.UTF8.GetBytes(hashpassword);
            using (var hash = SHA512.Create())
            {
                var hashedInputBytes = hash.ComputeHash(bytes);
                var hashedInputStringBuilder = new StringBuilder(128);
                foreach (var b in hashedInputBytes)
                {
                    hashedInputStringBuilder.Append(b.ToString("X2"));
                }

                return hashedInputStringBuilder.ToString();
            }
        }
    }
}
