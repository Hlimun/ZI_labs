using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Net.WebSockets;
using System.Text;

//static readonly int[] CipherAlphabet = new int[] { 9, 3, 6, 4, 14, 0, 2, 10, 13, 1, 5, 11, 7, 12, 8 };
// 9 3 6 4 14 0 2 10 13 1 5 11 7 12 8
namespace ZI.methods
{
    public class MethodRearrangement : ICipher
    {
        public string Name => "Перестановка";

        static readonly string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ ";

        private string Encrypt(string text, int[] key)
        {
            int fullBlockLength = (text.Length / 15) * 15;
            int padding = (15 - (text.Length % 15)) % 15;

            var result = new char[text.Length + padding];

            for (int i = 0; i < fullBlockLength; i++)
            {
                int blockNum = (i / 15) * 15;
                int posInBlock = i % 15;
                result[i] = text[key[posInBlock] + blockNum];
            }

            if (padding > 0)
            {
                char[] lastBlock = new char[15];
                int colLastBlock = text.Length - fullBlockLength;

                for (int i = fullBlockLength; i < text.Length; i++)
                {
                    lastBlock[i - fullBlockLength] = text[i];
                }

                for (int i = 0; i < padding; i++)
                {
                    lastBlock[i + colLastBlock] = ' ';
                }

                for (int i = 0; i < 15; i++)
                {
                    result[fullBlockLength + i] = lastBlock[key[i]];
                }
            }

            return new string(result);
        }

        public string Encrypt(string text, string key)
        {
            string[] key_mas_str = key.Split(' ');
            int[] key_mas = key_mas_str.Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();

            return Encrypt(text, key_mas);
        }

        public string Decrypt(string text, string key)
        {
            string[] key_mas_str = key.Split(' ');
            int[] key_mas = key_mas_str.Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();

            int[] rev_key = new int[key_mas.Length];

            for (int i = 0; i < key_mas.Length; i++)
            {
                rev_key[i] = key_mas.IndexOf(i);
            }

            return Encrypt(text, rev_key);
        }

        // TODO: избавиться, переписать метод шифрования без создания копии строки с добавленынми пробелами.
        //private string NormalLength(string text)
        //{
        //    int x = (15 - (text.Length % 15)) % 15;
        //    return text.PadRight(text.Length + x, ' ');
        //}

        public Color ThemeColor => Color.Honeydew; 
        public Color TextColor => Color.DarkOliveGreen;
        public string KeyHint => "Введите 15 чисел (0-14) через пробел";

        public bool TryValidate(string text, string key, bool isEncrypt, out Exception exc)
        {
            foreach (char c in text)
            {
                if ((c < 'A' || c > 'Z') && c != ' ')
                {
                    exc = new TextException();
                    return false;
                }
            }

            string[] keyMas = key.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            if (keyMas.Length != 15)
            {
                exc = new KeyLengthException(keyMas.Length);
                return false;
            }

            bool[] seen = new bool[15];

            foreach (string oneKey in keyMas)
            {
                if (!int.TryParse(oneKey, out int num))
                {
                    exc = new KeyValueException("Ключ может содержать только числа");
                    return false;
                }

                if (num < 0 || num > 14)
                {
                    exc = new KeyValueException("Числа в ключе должны быть в диапазоне от 0 до 14");
                    return false;
                }

                if (seen[num])
                {
                    exc = new KeyValueException("Числа в ключе не должны повторяться");
                    return false;
                }

                seen[num] = true;
            }

            exc = default;
            return true;
        }
    }

    public class TextException : Exception
    {
        public TextException() : base("Текст может содержать только заглавные латинские буквы (A-Z) и пробел")
        {
        }
    }

    public class KeyLengthException : Exception
    {
        public KeyLengthException(int keyLength) : base($"Ключ должен состоять ровно из 15 чисел, разделенных пробелом, а оказался {keyLength}")
        {
            KeyLength = keyLength;
        }

        public int KeyLength { get; }
    }

    public class KeyValueException : Exception
    {
        public KeyValueException(string message) : base(message)
        {
            
        }
    }
}
