namespace ZI.methods
{
    public interface ICipher
    {
        string Name { get; }
        string Encrypt (string text, string key);
        string Decrypt (string text, string key);
        Color ThemeColor { get; }
        Color TextColor { get; }
        string KeyHint { get; }

        bool TryValidate(string text, string key, bool isEncrypt, out Exception e);
    }
}
