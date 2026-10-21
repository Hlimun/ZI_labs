using System;
using System.Collections.Generic;
using System.Text;

namespace ZI.methods
{
    public interface Cipher
    {
        string Name { get; }
        string Encrypt (string text, string key);
        string Decrypt (string text, string key);
    }
}
