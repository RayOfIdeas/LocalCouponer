using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace LocalCouponer
{
    public static class Verifier
    {
        public static bool Verify(string coupon, string expectedData, string verifierCode)
        {
            if (string.IsNullOrEmpty(coupon) || string.IsNullOrEmpty(expectedData))
                return false;

            try
            {
                var hash = Hash(expectedData);
                var signature = FromBase32(coupon);
                using var rsa = RSA.Create();
                rsa.FromXmlString(verifierCode);
                return rsa.VerifyHash(hash, signature, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
            catch
            {
                return false;
            }
        }

        public static byte[] Hash(string data)
        {
            using var sha256 = SHA256.Create();
            return sha256.ComputeHash(Encoding.UTF8.GetBytes(data));
        }
        
        static byte[] FromBase32(string base32)
        {
            const string base32Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            base32 = base32.ToUpper().Trim();
            
            var result = new List<byte>();
            var buffer = 0UL;
            var bitsInBuffer = 0;
            
            foreach (char c in base32)
            {
                var value = base32Chars.IndexOf(c);
                if (value < 0) continue;
                
                buffer = (buffer << 5) | (uint)value;
                bitsInBuffer += 5;
                
                if (bitsInBuffer >= 8)
                {
                    result.Add((byte)(buffer >> (bitsInBuffer - 8)));
                    bitsInBuffer -= 8;
                }
            }
            
            return result.ToArray();
        }

    }
}
