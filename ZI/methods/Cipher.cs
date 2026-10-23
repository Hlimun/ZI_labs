namespace ZI.methods
{
    public interface Cipher
    {
        string Name { get; }
        string Encrypt (string text, string key);
        string Decrypt (string text, string key);
        Color ThemeColor { get; }
        Color TextColor { get; }
        string KeyHint { get; }
        string Validate(string text, string key, bool isEncrypt);
    }
}
