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
        // Нужно реализовать по такому методу


        public string Encrypt(string text, string key)
        {
            int txtLength = text.Length;
            string[] key_mas_str = key.Split(' ');
            int[] key_mas = key_mas_str.Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();

            List<int> gamma =  gamFun(key_mas, txtLength);

            List<int> txtlist = new List<int>() { };
            List<char> chiper = new List<char>() { };

            var str = new StringBuilder();


            for (int i = 0; i < txtLength; i++)
            {
                int ch = text[i];
                int encrypted = (ch + gamma[i]) % key_mas[3];
                str.Append(encrypted.ToString("X2"));
            }

            return str.ToString();
        }

        public string Decrypt(string text, string key)
        {
            if (text.Length % 2 != 0)
                throw new ArgumentException("Некорректная hex-строка");

            int txtLength = text.Length / 2;
            int[] keyMas = key.Split(' ').Select(s => int.Parse(s)).ToArray();

            List<int> gamma = gamFun(keyMas, txtLength);

            var sb = new StringBuilder();
            for (int i = 0; i < txtLength; i++)
            {
                int symbol = Convert.ToInt32(text.Substring(i * 2, 2), 16);
                int decrypted = (symbol - gamma[i]) % keyMas[3];
                if (decrypted < 0) decrypted += keyMas[3];
                sb.Append((char)decrypted);
            }
            return sb.ToString();
        }

        private List<int> gamFun(int[] key, int txtLength)
        {
            List<int> gamma = new List<int>() { };
            
            for (int i = 0; i < txtLength; i++)
            {
                int T;
                if (i == 0)
                {
                    gamma.Add(key[2]);
                }
                else
                {
                    T = (key[0] * gamma[i - 1] + key[1]) % key[3];
                    gamma.Add(T);
                }
                Console.Write(gamma[i] + " ");
            }

            return gamma;
        }

        public Color ThemeColor => Color.Lavender; 
        public Color TextColor => Color.Indigo;
        public string KeyHint => "Введите A, C, T(0) через пробел (например: 5 11 32)";

        public bool TryValidate(string text, string key, bool isEncrypt, out Exception e)
        {
            e = default;
            return true;
        }
    }
}
