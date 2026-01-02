using System.Security.Cryptography;
using System.Text;

namespace Yolo_VS_Proje.Security
{
    internal static class SecurityInfo
    {
        internal const string AdminUser = "admin";

        // "asd123" 
        private const string PasswordSha256Hex =
            "54d5cb2d332dbdb4850293caae4559ce88b65163f1ea5d4e4b3ac49d772ded14";

        //giriş ekranındaki bilgileri kontrol ediyor
        internal static bool Validate(string user, string pass)
        {
            if (string.IsNullOrWhiteSpace(user) || string.IsNullOrEmpty(pass))
                return false;

            if (!string.Equals(user.Trim(), AdminUser, System.StringComparison.Ordinal))
                return false;

            var passHex = ToSha256Hex(pass);
            return string.Equals(passHex, PasswordSha256Hex, System.StringComparison.OrdinalIgnoreCase);
        }

        // hex to string dönüştürme
        private static string ToSha256Hex(string input)
        {
            using var sha = SHA256.Create();
            var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
            var sb = new StringBuilder(bytes.Length * 2);
            foreach (var b in bytes) sb.Append(b.ToString("x2"));
            return sb.ToString();
        }
    }
}
