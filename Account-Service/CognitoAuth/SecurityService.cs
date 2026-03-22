namespace Account_Service.CognitoAuth
{
    public class SecurityService
    {
        public static string HashPassword(string password)
        {
            #region Password Hashing
            // Generate Hash
            var generatepasswordhash = HashHelper.CreateHashSHA512(password).ToLower();

            return generatepasswordhash;

            #endregion Password Hashing
        }
    }
}
