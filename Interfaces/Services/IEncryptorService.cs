namespace medical_quote.Interfaces.Services;

public interface IEncryptorService
{
    string Encrypt(string input);
    bool Verify(string input, string hash);
}
