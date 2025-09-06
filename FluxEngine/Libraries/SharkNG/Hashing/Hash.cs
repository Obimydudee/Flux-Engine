using System;
using System.Reflection.Metadata;
using System.Security.Cryptography;
using System.Text;

namespace FluxEngine.Libraries.SharkNG.Hashing
{
    internal class Hash
    {
        public enum HashOut {Hex, Base64}

        public static string SHA3_256(string input, HashOut output = HashOut.Hex)
        {
            HMACSHA3_256 hMACSHA3_256 = new HMACSHA3_256();
            byte[] storage = hMACSHA3_256.ComputeHash(Encoding.Default.GetBytes(input));
            switch (output) 
            {
                case HashOut.Hex:
                    string hex = string.Empty;
                    foreach (byte b in storage) {
                        hex += String.Format("{0:x2}", b);
                    }
                    return hex.Replace("-", "");
                case HashOut.Base64:
                    return Convert.ToBase64String(storage);
            }
            return null;
        }

        public static byte[] SHA3_256(byte[] input)
        {
            HMACSHA3_256 hMACSHA3_256 = new HMACSHA3_256();
            return hMACSHA3_256.ComputeHash(input);
        }

        public static string SHA3_384(string input, HashOut output = HashOut.Hex)
        {
            HMACSHA3_384 hMACSHA3_384 = new HMACSHA3_384();
            byte[] storage = hMACSHA3_384.ComputeHash(Encoding.Default.GetBytes(input));
            switch (output)
            {
                case HashOut.Hex:
                    string hex = string.Empty;
                    foreach (byte b in storage)
                    {
                        hex += String.Format("{0:x2}", b);
                    }
                    return hex.Replace("-", "");
                case HashOut.Base64:
                    return Convert.ToBase64String(storage);
            }
            return null;
        }

        public static byte[] SHA3_384(byte[] input)
        {
            HMACSHA3_384 hMACSHA3_384 = new HMACSHA3_384();
            return hMACSHA3_384.ComputeHash(input);
        }

        public static string SHA3_512(string input, HashOut output = HashOut.Hex)
        {
            HMACSHA3_512 hMACSHA3_512 = new HMACSHA3_512();
            byte[] storage = hMACSHA3_512.ComputeHash(Encoding.Default.GetBytes(input));
            switch (output)
            {
                case HashOut.Hex:
                    string hex = string.Empty;
                    foreach (byte b in storage)
                    {
                        hex += String.Format("{0:x2}", b);
                    }
                    return hex.Replace("-", "");
                case HashOut.Base64:
                    return Convert.ToBase64String(storage);
            }
            return null;
        }

        public static byte[] SHA3_512(byte[] input)
        {
            HMACSHA3_512 hMACSHA3_512 = new HMACSHA3_512();
            return hMACSHA3_512.ComputeHash(input);
        }
    }
}
