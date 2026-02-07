using System;
using System.Collections.Generic;
using System.Security.Cryptography;

namespace LocalCouponer.EditorUtility
{
    public class KeysGenerator
    {
        public static (string privateKey, string publicKey) Generate()
        {
            using var rsa = RSA.Create(2048);
            var privateKey = rsa.ToXmlString(true);
            var publicKey = rsa.ToXmlString(false);
            return (privateKey, publicKey);
        }

        public static void EmbedPublicKey(
            string publicKey, 
            string scriptFilePath = null, 
            string publicKeyDeclaration = "const string VERIFIER_CODE =")
        {
            if (string.IsNullOrEmpty(scriptFilePath) || !System.IO.File.Exists(scriptFilePath))
                throw new Exception($"File not found: {scriptFilePath}");

            var lines = new List<string>(System.IO.File.ReadAllLines(scriptFilePath));
            for (int i = 0; i < lines.Count; i++)
            {
                if (lines[i].Contains(publicKeyDeclaration))
                {
                    var tabs = lines[i][..lines[i].IndexOf(publicKeyDeclaration)];
                    lines[i] = $"{tabs}{publicKeyDeclaration} \"{publicKey}\";";
                    break;
                }
            }
            System.IO.File.WriteAllLines(scriptFilePath, lines);
        }
    }
}
