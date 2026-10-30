using System;
using System.Collections.Generic;
using System.Text;

namespace ZI.methods
{
    public class TextException : Exception
    {
        public TextException(string message) : base(message)
        {

        }
    }

    public class  KeyLengthException : Exception
    {
        public KeyLengthException(int  keyLength, int maxKeyLength) : base($"Ключ должен состоять ровно из {maxKeyLength} символов, разделенных пробелом, а оказался {keyLength}")
        {
            KeyLength = keyLength;
            MaxKeyLength = maxKeyLength;
        }

        public int KeyLength { get; }
        public int MaxKeyLength { get; }
    }

    public class KeyValueException : Exception
    {
        public KeyValueException(string message) : base(message)
        {

        } 
    }
}