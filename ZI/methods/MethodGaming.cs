using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace ZI.methods
{
    public class MethodGaming : ICipher
    {
        public string Name => "Гаммирование";

        //const int A = 21, C = 33, T_0 = 20, B = 256;

        // cmsg[i] = msg[i] (+) key[i]
        // msg[i] = cmsg[i] (+) key[i]

        private int B = 256;

        public string Encrypt(string text, string key)
        {
            int[] keyMas = key.Split(' ').Select(s => int.Parse(s)).ToArray();

            var str = new StringBuilder(text.Length * 2);

            int T = keyMas[2];

            for (int i = 0; i < text.Length; i++)
            {
                int encrypted = text[i] ^ T;
                str.Append(encrypted.ToString("X2"));
                T = (keyMas[0] * T + keyMas[1]) % B;
            }

            return str.ToString();
        }

        public string Decrypt(string text, string key)
        {
            int[] keyMas = key.Split(' ').Select(s => int.Parse(s)).ToArray();

            int txtLength = text.Length / 2;

            var sb = new StringBuilder(txtLength);

            int T = keyMas[2];

            for (int i = 0; i < txtLength; i++)
            {
                int symbol = Convert.ToInt32(text.Substring(i * 2, 2), 16);
                int decrypted = symbol ^ T;
                sb.Append((char)decrypted);
                T = (keyMas[0] * T + keyMas[1]) % B;
            }
            return sb.ToString();
        }

        public Color ThemeColor => Color.Lavender; 
        public Color TextColor => Color.Indigo;
        public string KeyHint => "Введите A, C, T(0) через пробел (например: 5 11 32)";

        public bool TryValidate(string text, string key, bool isEncrypt, out Exception exc)
        {
            if (!isEncrypt)
            {
                if(text.Length % 2 != 0)
                {
                    exc = new TextException("Длина шифртекста (Hex) должна быть четной");
                    return false;
                }

                foreach(char c in text)
                {
                    bool isHex = ( c >= '0' && c <= '9') || (c >= 'A' && c <= 'F');

                    if (!isHex)
                    {
                        exc = new TextException("Шифртекст должен состоять только из Hex-символов (0-9, A-F)");
                        return false;
                    }
                }
            }

            string[] keyMas = key.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (keyMas.Length != 3)
            {
                exc = new KeyLengthException(keyMas.Length, 3);
                return false;
            }

            foreach (string oneKey in keyMas)
            {
                if (!int.TryParse(oneKey, out int num))
                {
                    exc = new KeyValueException("Ключ может содержать только числа");
                    return false;
                }

                if (num < 0)
                {
                    exc = new KeyValueException("Числа в ключе должны быть больше 0");
                    return false;
                }
            }

            exc = default;
            return true;
        }
    }
}
