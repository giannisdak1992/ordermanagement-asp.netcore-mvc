namespace OrderManagementApp.Security
{
    public class EncryptionUtil
    {
        public static string Encrypt(string password)
        {
            var encryptedPassword = BCrypt.Net.BCrypt.HashPassword(password);
            return encryptedPassword;
        }

        public static bool IsValidPassword(string password, string hassPassword)
        {
            return BCrypt.Net.BCrypt.Verify(password, hassPassword);
        }
    }
}
