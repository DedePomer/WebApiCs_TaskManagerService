using System.Security.Cryptography;
using System.Text;

namespace WebApiCs_TaskManageService.Helpers
{
    internal static class HashHelper
    {
        internal static string GetHashString(string text)
        {
            string textHash;
            byte[] hash;

            byte[] textBytes = Encoding.UTF8.GetBytes(text);
            using (SHA256 sha = SHA256.Create())
            {
                hash = sha.ComputeHash(textBytes);
            }

            textHash = Convert.ToBase64String(hash);

            return textHash;
        }
    }
}
