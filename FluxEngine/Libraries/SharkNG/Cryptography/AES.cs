using FluxEngine.Libraries.SharkNG.Cryptography.Types;
using System;
using System.Security.Cryptography;
using System.Text;

namespace FluxEngine.Libraries.SharkNG.Cryptography
{
    internal class AES
    {
        CipherMode cipherMode;
        public AES(AES_TYPE Mode = AES_TYPE.CBC) 
        {
            switch (Mode) 
            {
                case AES_TYPE.CBC:
                    cipherMode = CipherMode.CBC;
                    break;
                case AES_TYPE.CFB:
                    cipherMode = CipherMode.CFB;
                    break;
                case AES_TYPE.OFB:
                    cipherMode = CipherMode.OFB;
                    break;
                case AES_TYPE.CTS:
                    cipherMode = CipherMode.CTS;
                    break;
                case AES_TYPE.ECB:
                    cipherMode = CipherMode.ECB;
                    break;


            }
        }

        public byte[] Encrypt(byte[] input, byte[] key, byte[] salt = null, int iteration = 1000 )
        {
            RijndaelManaged aes;
            Rfc2898DeriveBytes _key = new(key, salt, iteration);
            aes = new();
            aes.Key = _key.GetBytes(aes.KeySize / 8);
            aes.Mode = cipherMode;
            aes.GenerateIV();
            aes.GenerateKey();
            ICryptoTransform _cT = aes.CreateEncryptor(aes.Key, aes.IV);
            using (MemoryStream _mS = new())
            {
                _mS.Write(BitConverter.GetBytes(aes.IV.Length), 0, sizeof(int));
                _mS.Write(aes.IV, 0, aes.IV.Length);
                using (CryptoStream _cS = new(_mS, _cT, CryptoStreamMode.Write))
                {
                    using (StreamWriter _sW = new(_cS))
                    {
                        _sW.Write(input);
                    }
                }
                return _mS.ToArray();
            }
        }

        private byte[] ReadByteArray(Stream s)
        {
            byte[] rawLength = new byte[sizeof(int)];
            if (s.Read(rawLength, 0, rawLength.Length) != rawLength.Length)
            {
                throw new SystemException("Stream did not contain properly formatted byte array");
            }

            byte[] buffer = new byte[BitConverter.ToInt32(rawLength, 0)];
            if (s.Read(buffer, 0, buffer.Length) != buffer.Length)
            {
                throw new SystemException("Did not read byte array properly");
            }

            return buffer;
        }


        public byte[] Decrypt(byte[] input, byte[] key, byte[] salt = null, int iteration = 1000)
        {
            RijndaelManaged aes;
            Rfc2898DeriveBytes _key = new(key, salt, iteration);
            
            using (MemoryStream _mS = new(input))
            {
                aes = new();
                aes.Key = _key.GetBytes(aes.KeySize / 8);
                aes.IV = ReadByteArray(_mS);
                aes.Mode = cipherMode;
                ICryptoTransform _cT = aes.CreateDecryptor(aes.Key, aes.IV);
                using (CryptoStream _cS = new(_mS, _cT, CryptoStreamMode.Read))
                {
                    using (StreamReader _sW = new(_cS))
                    {
                        return Encoding.Default.GetBytes(_sW.ReadToEnd());
                    }
                }
                
            }
        }


    }
}
