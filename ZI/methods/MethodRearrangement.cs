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
    public class MethodRearrangement : Cipher
    {
        public string Name => "Перестановка";

        static readonly string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ ";

        public string Encrypt(string text, string key)
        {
            string normal_text = NormalLength(text);

            string[] key_mas_str = key.Split(' ');
            int[] key_mas = key_mas_str.Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();

            var result = new char[normal_text.Length];

            for(int i = 0; i < normal_text.Length; i++)
            {
                int blockNum = (i / 15) * 15;
                int posInBlock = i % 15;
                result[i] = normal_text[key_mas[posInBlock] + blockNum];
            }

            return new string(result);
        }

        public string Decrypt(string text, string key)
        {
            string normal_text = NormalLength(text);

            string[] key_mas_str = key.Split(' ');
            int[] key_mas = key_mas_str.Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();

            int[] rev_key = new int[key_mas.Length];

            for(int i = 0; i < key_mas.Length; i++)
            {
                rev_key[i] = key_mas.IndexOf(i);
            }

            var result = new char[normal_text.Length];
            for(int i = 0; i < normal_text.Length; i++)
            {
                int blockNum = (i / 15) * 15;
                int posInBlock = i % 15;
                result[i] = normal_text[rev_key[posInBlock] + blockNum];
            }

            return new string(result);
        }

        private string NormalLength(string text)
        {
            int x = (15 - (text.Length % 15)) % 15;
            return text.PadRight(text.Length + x, ' ');
        }

        public Color ThemeColor => Color.Honeydew; 
        public Color TextColor => Color.DarkOliveGreen;
        public string KeyHint => "Введите 15 чисел (0-14) через пробел";

        public string Validate(string text, string key, bool isEncrypt)
        {
            return null;
        }
    }
}
