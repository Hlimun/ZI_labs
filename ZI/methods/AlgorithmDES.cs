using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace ZI.methods
{
    public class AlgorithmDES : ICipher
    {
        public string Name => "алгоритм DES";

        static readonly int[] IP =
        {
            58, 50, 42, 34, 26, 18, 10, 2,
            60, 52, 44, 36, 28, 20, 12, 4,
            62, 54, 46, 38, 30, 22, 14, 6,
            64, 56, 48, 40, 32, 24, 16, 8,
            57, 49, 41, 33, 25, 17, 9,  1,
            59, 51, 43, 35, 27, 19, 11, 3,
            61, 53, 45, 37, 29, 21, 13, 5,
            63, 55, 47, 39, 31, 23, 15, 7
        };

        static readonly int[] IP_INV =
        {
            40, 8, 48, 16, 56, 24, 64, 32,
            39, 7, 47, 15, 55, 23, 63, 31,
            38, 6, 46, 14, 54, 22, 62, 30,
            37, 5, 45, 13, 53, 21, 61, 29,
            36, 4, 44, 12, 52, 20, 60, 28,
            35, 3, 43, 11, 51, 19, 59, 27,
            34, 2, 42, 10, 50, 18, 58, 26,
            33, 1, 41, 9,  49, 17, 57, 25
        };

        static readonly int[] E =
        {
            32, 1,  2,  3,  4,  5,
            4,  5,  6,  7,  8,  9,
            8,  9,  10, 11, 12, 13,
            12, 13, 14, 15, 16, 17,
            16, 17, 18, 19, 20, 21,
            20, 21, 22, 23, 24, 25,
            24, 25, 26, 27, 28, 29,
            28, 29, 30, 31, 32, 1
        };

        static readonly int[] P =
        {
            16, 7,  20, 21,
            29, 12, 28, 17,
            1,  15, 23, 26,
            5,  18, 31, 10,
            2,  8,  24, 14,
            32, 27, 3,  9,
            19, 13, 30, 6,
            22, 11, 4,  25
        };

        static readonly int[] PC1 =
        {
            57, 49, 41, 33, 25, 17, 9,
            1,  58, 50, 42, 34, 26, 18,
            10, 2,  59, 51, 43, 35, 27,
            19, 11, 3,  60, 52, 44, 36,
            63, 55, 47, 39, 31, 23, 15,
            7,  62, 54, 46, 38, 30, 22,
            14, 6,  61, 53, 45, 37, 29,
            21, 13, 5,  28, 20, 12, 4
        };

        static readonly int[] PC2 =
        {
            14, 17, 11, 24, 1,  5,
            3,  28, 15, 6,  21, 10,
            23, 19, 12, 4,  26, 8,
            16, 7,  27, 20, 13, 2,
            41, 52, 31, 37, 47, 55,
            30, 40, 51, 45, 33, 48,
            44, 49, 39, 56, 34, 53,
            46, 42, 50, 36, 29, 32
        };

        static readonly int[] LS = { 1, 1, 2, 2, 2, 2, 2, 2, 1, 2, 2, 2, 2, 2, 2, 1 };

        static readonly int[,] S1 =
        {
            { 14, 4,  13, 1,  2,  15, 11, 8,  3,  10, 6,  12, 5,  9,  0,  7  },
            { 0,  15, 7,  4,  14, 2,  13, 1,  10, 6,  12, 11, 9,  5,  3,  8  },
            { 4,  1,  14, 8,  13, 6,  2,  11, 15, 12, 9,  7,  3,  10, 5,  0  },
            { 15, 12, 8,  2,  4,  9,  1,  7,  5,  11, 3,  14, 10, 0,  6,  13 }
        };

        static readonly int[,] S2 =
        {
            { 15, 1,  8,  14, 6,  11, 3,  4,  9,  7,  2,  13, 12, 0,  5,  10 },
            { 3,  13, 4,  7,  15, 2,  8,  14, 12, 0,  1,  10, 6,  9,  11,  5 },
            { 0,  14, 7,  11, 10, 4,  13, 1,  5,  8,  12, 6,  9,  3,  2,  15 },
            { 13, 8,  10, 1,  3,  15, 4,  2,  11, 6,  7,  12, 0,  5,  14,  9 }
        };

        static readonly int[,] S3 =
        {
            { 10, 0,  9,  14, 6,  3,  15, 5,  1,  13, 12, 7,  11, 4,  2,  8  },
            { 13, 7,  0,  9,  3,  4,  6,  10, 2,  8,  5,  14, 12, 11, 15, 1  },
            { 13, 6,  4,  9,  8,  15, 3,  0,  11, 1,  2,  12, 5,  10, 14, 7  },
            { 1,  10, 13, 0,  6,  9,  8,  7,  4,  15, 14, 3,  11, 5,  2,  12 }
        };

        static readonly int[,] S4 =
        {
            { 7,  13, 14, 3,  0,  6,  9,  10, 1,  2,  8,  5,  11, 12, 4,  15 },
            { 13, 8,  11, 5,  6,  15, 0,  3,  4,  7,  2,  12, 1,  10, 14, 9  },
            { 10, 6,  9,  0,  12, 11, 7,  13, 15, 1,  3,  14, 5,  2,  8,  4  },
            { 3,  15, 0,  6,  10, 1,  13, 8,  9,  4,  5,  11, 12, 7,  2,  14 }
        };

        static readonly int[,] S5 =
        {
            { 2,  12, 4,  1,  7,  10, 11, 6,  8,  5,  3,  15, 13, 0,  14, 9  },
            { 14, 11, 2,  12, 4,  7,  13, 1,  5,  0,  15, 10, 3,  9,  8,  6  },
            { 4,  2,  1,  11, 10, 13, 7,  8,  15, 9,  12, 5,  6,  3,  0,  14 },
            { 11, 8,  12, 7,  1,  14, 2,  13, 6,  15, 0,  9,  10, 4,  5,  3  }
        };

        static readonly int[,] S6 =
        {
            { 12, 1,  10, 15, 9,  2,  6,  8,  0,  13, 3,  4,  14, 7,  5,  11 },
            { 10, 15, 4,  2,  7,  12, 9,  5,  6,  1,  13, 14, 0,  11, 3,  8  },
            { 9,  14, 15, 5,  2,  8,  12, 3,  7,  0,  4,  10, 1,  13, 11, 6  },
            { 4,  3,  2,  12, 9,  5,  15, 10, 11, 14, 1,  7,  6,  0,  8,  13 }
        };

        static readonly int[,] S7 =
        {
            { 4,  11, 2,  14, 15, 0,  8,  13, 3,  12, 9,  7,  5,  10, 6,  1  },
            { 13, 0,  11, 7,  4,  9,  1,  10, 14, 3,  5,  12, 2,  15, 8,  6  },
            { 1,  4,  11, 13, 12, 3,  7,  14, 10, 15, 6,  8,  0,  5,  9,  2  },
            { 6,  11, 13, 8,  1,  4,  10, 7,  9,  5,  0,  15, 14, 2,  3,  12 }
        };

        static readonly int[,] S8 =
        {
            { 13, 2,  8,  4,  6,  15, 11, 1,  10, 9,  3,  14, 5,  0,  12, 7  }, // 13 2 8 4 6 15 11 1 10 9 3 14 5 0 12 7
            { 1,  15, 13, 8,  10, 3,  7,  4,  12, 5,  6,  11, 0,  14, 9,  2  }, // 1 15 13 8 10 3 7 4 12 5 6 11 0 14 9 2
            { 7,  11, 4,  1,  9,  12, 14, 2,  0,  6,  10, 13, 15, 3,  5,  8  }, // 7 11 4 1 9 12 14 2 0 6 10 13 15 3 5 8
            { 2,  1,  14, 7,  4,  10, 8,  13, 15,  12, 9,  0,  3,  5,  6,  11 } // 2 1 14 7 4 10 8 13 15 12 9 0 3 5 6 11
        };

        static readonly int[][,] SBox = {S1, S2, S3, S4, S5, S6, S7, S8};

        private bool[] BytesToBits(byte[] bytes)
        {
            bool[] bits = new bool[bytes.Length * 8];

            for (int i = 0; i < bytes.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    bits[i * 8 + j] = ((bytes[i] >> (7 - j)) & 1) == 1;
                }
            }

            return bits;
        }

        private byte[] BitsToBytes(bool[] bits)
        {
            byte[] bytes = new byte[bits.Length / 8];

            for (int i = 0; i < bytes.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    if (bits[i * 8 + j])
                    {
                        bytes[i] |= (byte)(1 << (7 - j));
                    }
                }
            }
            return bytes;
        }

        private bool[] Permute(bool[] data, int[] table)
        {
            bool[] permut = new bool[table.Length];
            for(int i = 0; i < table.Length; i++)
            {
                permut[i] = data[table[i] - 1];
            }
            
            return permut;
        }

        private bool[][] GenerateSubKeys(byte[] keys)
        {
            bool[][] subKeys = new bool[16][];

            bool[] bitsKey = BytesToBits(keys);
            bool[] afterKey = Permute(bitsKey, PC1);

            bool[] C = new bool[28];
            bool[] D = new bool[28];

            Array.Copy(afterKey, 0, C, 0, 28);
            Array.Copy(afterKey, 28, D, 0, 28);

            for (int i = 0; i < 16; i++)
            {
                C = CyclicShiftLeft(C, LS[i]);
                D = CyclicShiftLeft(D, LS[i]);

                bool[] linked = new bool[56];
                Array.Copy(C, 0, linked, 0, 28);
                Array.Copy(D, 0, linked, 28, 28);

                subKeys[i] = Permute(linked, PC2);
            }

            return subKeys;
        }

        private bool[] CyclicShiftLeft(bool[] arrayForShifting, int numberShift)
        {
            bool[] shifted = new bool[arrayForShifting.Length];

            for(int i = 0; i < arrayForShifting.Length; i++)
            {
                shifted[i] = arrayForShifting[(i + numberShift) % arrayForShifting.Length];
            }

            return shifted;
        }

        private bool[] FeistelFunction(bool[] R, bool[] K)
        {
            bool[] expansionE = Permute(R, E);

            bool[] xored = new bool[48];
            for (int i = 0; i < 48; i++)
                xored[i] = expansionE[i] ^ K[i];

            bool[] sBoxed = SBoxFunction(xored);

            bool[] result = Permute(sBoxed, P);

            return result;
        }

        private bool[] SBoxFunction(bool[] input48)
        {
            bool[] output32 = new bool[32];

            for(int i = 0; i < 8; i++)
            {
                bool b1 = input48[i * 6];
                bool b2 = input48[i * 6 + 1];
                bool b3 = input48[i * 6 + 2];
                bool b4 = input48[i * 6 + 3];
                bool b5 = input48[i * 6 + 4];
                bool b6 = input48[i * 6 + 5];

                int row = (b1 ? 2 : 0) + (b6 ? 1 : 0);
                int col = (b2 ? 8 : 0) + (b3 ? 4 : 0) + (b4 ? 2 : 0) + (b5 ? 1 : 0);

                int value = SBox[i][row, col];

                output32[i * 4 + 0] = ((value >> 3) & 1) == 1;
                output32[i * 4 + 1] = ((value >> 2) & 1) == 1;
                output32[i * 4 + 2] = ((value >> 1) & 1) == 1;
                output32[i * 4 + 3] = ((value >> 0) & 1) == 1;
            }

            return output32;
        }

        private byte[] EncryptOneBlock(byte[] block, bool[][] subKeys)
        {
            bool[] bits = BytesToBits(block);
            bool[] afterIP = Permute(bits, IP);

            bool[] L = new bool[32];
            bool[] R = new bool[32];

            Array.Copy(afterIP, 0, L, 0, 32);
            Array.Copy(afterIP, 32, R, 0, 32);

            for (int i = 0; i < 16; i++)
            {
                bool[] newL = R;
                bool[] feistelResult = FeistelFunction(R, subKeys[i]);
                bool[] newR = new bool[32];

                for (int j = 0; j < 32; j++)
                {
                    newR[j] = L[j] ^ feistelResult[j];
                }

                L = newL;
                R = newR;
            }

            bool[] final = new bool[64];
            Array.Copy(R, 0, final, 0, 32);
            Array.Copy(L, 0, final, 32, 32);

            bool[] chiper = Permute(final, IP_INV);

            return BitsToBytes(chiper);
        }

        private byte[] DecryptOneBlock(byte[] block, bool[][] subKeys)
        {
            bool[] bits = BytesToBits(block);
            bool[] afterIP = Permute(bits, IP);

            bool[] L = new bool[32];
            bool[] R = new bool[32];

            Array.Copy(afterIP, 0, L, 0, 32);
            Array.Copy(afterIP, 32, R, 0, 32);

            for (int i = 0; i < 16; i++)
            {
                bool[] newL = R;
                bool[] feistelResult = FeistelFunction(R, subKeys[15 - i]);
                bool[] newR = new bool[32];

                for (int j = 0; j < 32; j++)
                {
                    newR[j] = L[j] ^ feistelResult[j];
                }

                L = newL;
                R = newR;
            }

            bool[] final = new bool[64];
            Array.Copy(R, 0, final, 0, 32);
            Array.Copy(L, 0, final, 32, 32);

            bool[] chiper = Permute(final, IP_INV);

            return BitsToBytes(chiper);
        }

        // 0123456789ABCDEF
        // CC00CCFFF0AAF0AA
        // 133457799BBCDFF1

        public string Encrypt(string text, string key)
        {
            byte[] bytesKey = Convert.FromHexString(key);
            bool[][] subKeys = GenerateSubKeys(bytesKey);

            byte[] bytesText = Encoding.UTF8.GetBytes(text);

            int bytesForAdd = 8 - (bytesText.Length % 8);
            byte[] readyBytesTextForEncrypt = new byte[bytesText.Length + bytesForAdd];
            Array.Copy(bytesText, readyBytesTextForEncrypt, bytesText.Length);
            for(int i = bytesText.Length; i < readyBytesTextForEncrypt.Length; i++)
            {
                readyBytesTextForEncrypt[i] = (byte)bytesForAdd;
            }

            var resultHex = new StringBuilder();
            for(int i = 0; i < readyBytesTextForEncrypt.Length; i += 8)
            {
                byte[] block = new byte[8];
                Array.Copy(readyBytesTextForEncrypt, i, block, 0, 8);

                byte[] encryptBlock = EncryptOneBlock(block, subKeys);
                resultHex.Append(Convert.ToHexString(encryptBlock));
            }

            return resultHex.ToString();
        }

        public string Decrypt(string text, string key)
        {
            byte[] bytesKey = Convert.FromHexString(key);

            bool[][] subKeys = GenerateSubKeys(bytesKey);

            byte[] bytes = Convert.FromHexString(text);

            byte[] decryptBytes = new byte[bytes.Length];
            for (int i = 0; i < bytes.Length; i += 8)
            {
                byte[] block = new byte[8];
                Array.Copy(bytes, i, block, 0, 8);

                byte[] decryptBlock = DecryptOneBlock(block, subKeys);
                Array.Copy(decryptBlock, 0, decryptBytes, i, 8);
            }

            int paddingSize = decryptBytes[decryptBytes.Length - 1];

            int origLength = decryptBytes.Length - paddingSize;
            byte[] result = new byte[origLength];
            Array.Copy(decryptBytes, result, origLength);

            return Encoding.UTF8.GetString(result);
        }

        public Color ThemeColor => Color.MistyRose; 
        public Color TextColor => Color.DarkRed;
        public string KeyHint => "Введите 16 Hex-символов (например: 133457799BBCDFF1)";


        public bool TryValidate(string text, string key, bool isEncrypt, out Exception exc)
        {
            if (!isEncrypt)
            {
                if (text.Length % 16 != 0)
                {
                    exc = new TextException("Длина шифртекста (Hex) должна быть кратна 16");
                    return false;
                }

                foreach (char c in text)
                {
                    bool isHex = (c >= '0' && c <= '9') || (c >= 'A' && c <= 'F');

                    if (!isHex)
                    {
                        exc = new TextException("Шифртекст должен состоять только из Hex-символов (0-9, A-F)");
                        return false;
                    }
                }
            }

            if (key.Length != 16)
            {
                exc = new KeyLengthException(key.Length, 16);
                return false;
            }

            foreach (char oneKey in key)
            {
                bool isHexKey = (oneKey >= '0' && oneKey <= '9') || (oneKey >= 'A' && oneKey <= 'F');

                if (!isHexKey)
                {
                    exc = new TextException("Ключ должен состоять только из Hex-символов (0-9, A-F)");
                    return false;
                }
            }

            exc = default;
            return true;
        }
    }
}
