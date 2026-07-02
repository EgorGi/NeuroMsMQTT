using System;
using System.Security.Cryptography;
using System.Text;

namespace NeuroMS.Mqtt
{
    internal static class ApsaraSignatureHelper
    {
        public static string ComputeSignature(string textToSign, string secretKey)
        {
            if (string.IsNullOrWhiteSpace(textToSign))
                throw new ArgumentException("Text to sign is required.", nameof(textToSign));

            if (string.IsNullOrWhiteSpace(secretKey))
                throw new ArgumentException("Secret key is required.", nameof(secretKey));

            byte[] keyBytes = Encoding.UTF8.GetBytes(secretKey.Trim());
            byte[] textBytes = Encoding.UTF8.GetBytes(textToSign.Trim());

            using (var hmac = new HMACSHA1(keyBytes))
            {
                byte[] hashBytes = hmac.ComputeHash(textBytes);
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
}
