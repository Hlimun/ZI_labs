using System;
using System.Collections.Generic;
using System.Text;

namespace ZI.methods
{
    public class MethodSubstitution : Cipher
    {
        public string Name => "Подстановка";

        //static List<char> normalAlphabet = new List<char>() { 'A', 'B', 'C', 'D', 'E', 'F', 'G', 'H', 'I', 'J', 'K', 'L', 'M', 'N', 'O', 'P', 'Q', 'R', 'S', 'T', 'U', 'V', 'W', 'X', 'Y', 'Z' };
        private const string normalAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        //QWERTYUIOPASDFGHJKLZXCVBNM
        public string Encrypt (string text, string key)
        {
            var result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                int index = text[i] - 'A';
                result[i] = key[index];
            }

            return new string(result);
        }

        public string Decrypt (string text, string key)
        {
            int[] reverseKey = new int[256];
            for(int i = 0; i < 256; i++)
            {
                reverseKey[i] = -1;
            }

            for(int i = 0; i < key.Length; i++)
            {
                reverseKey[key[i]] = i;
            }

            var result = new char[text.Length];
            for (int i = 0; i < text.Length; i++)
            {
                int index = reverseKey[text[i]];
                result[i] = normalAlphabet[index];
            }

            return new string(result);
        }

        public Color ThemeColor => Color.AliceBlue; 
        public Color TextColor => Color.DarkSlateGray;
        public string KeyHint => "Введите 26 букв (A-Z) без повторов";

        public string Validate(string text, string key, bool isEncrypt)
        {
            if(string.IsNullOrEmpty(text))
            {
                return "Текст не может быть пустым";
            }

            if (string.IsNullOrEmpty(key))
            {
                return "Ключ не может быть пустым";
            }

            if (key.Length != 26)
            {
                return "Ключ должен состоять ровно из 26 символов";
            }

            bool[] seen = new bool[26];

            foreach (char c in key)
            {
                if (c < 'A' || c > 'Z')
                    return "Ключ может содержать только заглавные латинские буквы (A-Z)";

                int index = c - 'A';
                if (seen[index])
                    return "Ключ не должен содержать повторяющихся символов";
                seen[index] = true;
            }

            foreach (char c in text)
            {
                if (c < 'A' || c > 'Z')
                    return "Текст может содержать только заглавные латинские буквы (A-Z)";
            }

            return null;
        }
    }
}
