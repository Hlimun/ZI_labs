using System;

namespace ZI.methods
{
    public class MethodSubstitution : ICipher
    {
        public string Name => "Подстановка";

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

        public string Decrypt(string text, string key)
        {
            // TODO: исправить ошибку.
            var reverseKey = new char['Z'-'A'+1];

            for (int i = 0; i < key.Length; i++)
            {
                reverseKey[key[i] - 'A'] = (char)(i + 'A');
            }

            return Encrypt(text, new string(reverseKey));
        }

        public Color ThemeColor => Color.AliceBlue; 
        public Color TextColor => Color.DarkSlateGray;
        public string KeyHint => "Введите 26 букв (A-Z) без повторов";

        public bool TryValidate(string text, string key, bool isEncrypt, out Exception e)
        {
            foreach (char c in text)
            {
                if (c < 'A' || c > 'Z')
                {
                    e = new TextException("Текст может содержать только заглавные латинские буквы (A-Z)");
                    return false;
                }
            }

            bool[] seen = new bool[26];

            foreach (char c in key)
            {
                if (c < 'A' || c > 'Z')
                {
                    e = new KeyValueException("Ключ может содержать только заглавные латинские буквы (A-Z)");
                    return false;
                }

                int index = c - 'A';
                if (seen[index])
                {
                    e = new KeyValueException("Ключ не должен содержать повторяющихся символов");
                    return false;
                }
                seen[index] = true;
            }

            if (key.Length != 26)
            {
                e = new KeyLengthException(key.Length, 26);
                return false;
            }

            e = default;
            return true;
        }
    }
}
