using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using static LocalCouponer.Verifier;

namespace LocalCouponer.EditorUtility
{
    public class CouponGenerator
    {
        public static string Generate(string data, string privateKey)
        {
            var signature = Sign(data, privateKey);
            return ToBase32(signature);
        }

        static byte[] Sign(string data, string privateKey)
        {
            try
            {
                using var rsa = RSA.Create();
                rsa.FromXmlString(privateKey);
                var hash = Hash(data);
                return rsa.SignHash(hash, HashAlgorithmName.SHA256, RSASignaturePadding.Pkcs1);
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to sign data: {ex.Message}");
            }
        }

        static string ToBase32(byte[] data)
        {
            const string base32Chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ234567";
            var result = new StringBuilder();
            
            for (int i = 0; i < data.Length; i += 5)
            {
                var byteCount = Math.Min(5, data.Length - i);
                var buffer = 0UL;
                
                for (int j = 0; j < byteCount; j++)
                    buffer = (buffer << 8) | data[i + j];
                
                var bitCount = byteCount * 8;
                while (bitCount > 0)
                {
                    int index;
                    if (bitCount >= 5)
                        index = (int)((buffer >> (bitCount - 5)) & 0x1F);
                    else
                        index = (int)((buffer << (5 - bitCount)) & 0x1F);
                    result.Append(base32Chars[index]);
                    bitCount -= 5;
                }
            }
            
            return result.ToString();
        }
    }
}
