namespace Account_Service.CognitoAuth
{
    public static class AppConnectionConfig
    {
        public static string DbConnection { get; set; } = string.Empty;

        public static string Audience { get; set; } = string.Empty;

        public static string Issuer { get; set; } = string.Empty;

        public static string ApiKey { get; set; } = string.Empty;

        public static string Expiry { get; set; } = string.Empty;

        public static string RefreshTokenExpiry { get; set; } = string.Empty;

        public static string CompanyFileUploadPath { get; set; } = string.Empty;

        public static string MapUrl { get; set; } = string.Empty;
    }
}
