using System;
using System.Collections.Generic;
using System.Text;

namespace ZI.methods
{
    public class MethodSubstitution : Cipher
    {
        public string Name => "Подстановка";

        static List<char> normalAlphabet = new List<char>() { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
        //QWERTYUIOPASDFGHJKLZXCVBNM
        public string Encrypt (string text, string key)
        {
            var result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                int index = normalAlphabet.IndexOf(text[i]);
                if (index == -1)
                    throw new ArgumentException($"Символ '{text[i]}' отсутствует в алфавите");
                result[i] = key[index];
            }

            return new string(result);
        }

        public string Decrypt (string text, string key)
        {
            var result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                int index = key.IndexOf(text[i]);
                if (index == -1)
                    throw new ArgumentException($"Символ '{text[i]}' отсутствует в алфавите");
                result[i] = normalAlphabet[index];
            }

            return new string(result);
        }
    }
}
