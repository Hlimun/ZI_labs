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
            for (int j = 0, k = 0; j < normal_text.Length;)
            {
                for (int i = 0; i < 15; i++, j++)
                {
                    int idx = Alphabet.IndexOf(normal_text[j]);
                    if (idx == -1)
                        throw new ArgumentException($"Символ '{normal_text[j]}' отсутствует в алфавите");

                    result[j] = normal_text[key_mas[i] + k];
                }
                k += 15;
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
            for (int j = 0, k = 0; j < normal_text.Length;)
            {
                for (int i = 0; i < 15; i++, j++)
                {
                    int idx = Alphabet.IndexOf(normal_text[j]);
                    if (idx == -1)
                        throw new ArgumentException($"Символ '{normal_text[j]}' отсутствует в алфавите");

                    result[j] = normal_text[rev_key[i] + k];
                }
                k += 15;
            }

            return new string(result);
        }

        //public string Decrypt(string text, string key)
        //{
        //    string normal_text = NormalLength(text);

        //    string[] key_mas_str = key.Split(' ');
        //    int[] key_mas = key_mas_str.Select(s => int.Parse(s, CultureInfo.InvariantCulture)).ToArray();

        //    var result = new char[normal_text.Length];
        //    for (int j = 0, k = 0; j < normal_text.Length;)
        //    {
        //        for (int i = 0; i < 15; i++, j++)
        //        {
        //            int idx = Alphabet.IndexOf(normal_text[j]);
        //            if (idx == -1)
        //                throw new ArgumentException($"Символ '{normal_text[j]}' отсутствует в алфавите");


        //            result[j] = normal_text[Array.IndexOf(key_mas, i) + k];
        //        }
        //        k += 15;
        //    }

        //    return new string(result);
        //}

        private string NormalLength(string text)
        {
            int x = text.Length;
            int xx = (15 - (x % 15)) % 15;

            var n_text = new char[x + xx];
            for (int i = 0; i < x; i++)
            {
                n_text[i] = text[i];
            }

            for (int i = 0; i < xx; i++)
            {
                n_text[x + i] = ' ';
            }

            return new string(n_text);
        }
    }
}

//static string Encrypt(string text, bool b)
//{
//    var result = new char[text.Length];
//    for (int j = 0, k = 0; j < text.Length;)
//    {
//        for (int i = 0; i < 15; i++, j++)
//        {
//            int idx = Alphabet.IndexOf(text[j]);
//            if (idx == -1)
//                throw new ArgumentException($"Символ '{text[j]}' отсутствует в алфавите");

//            if (b)
//            {
//                result[j] = text[CipherAlphabet[i] + k];
//            }
//            else
//            {
//                result[j] = text[Array.IndexOf(CipherAlphabet, i) + k];
//            }

//        }
//        k += 15;
//    }

//    return new string(result);
//}