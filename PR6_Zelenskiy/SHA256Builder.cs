using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace PR6_Zelenskiy
{
    internal class SHA256Builder
    {
        public static string ConvertToHash(string text)
        {
            SHA256 sha256 = SHA256.Create();
            byte[] bytes = Encoding.ASCII.GetBytes(text);
            byte[] hash = sha256.ComputeHash(bytes);
            StringBuilder sb = new StringBuilder();
            foreach (var item in hash)
                sb.Append(item.ToString("X2"));

            return sb.ToString();
        }
    }
}
