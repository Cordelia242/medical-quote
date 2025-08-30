using BCrypt.Net;
using medical_quote.Interfaces.Services;

namespace medical_quote.Services.EncryptorService;

public class EncryptorService : IEncryptorService
{
    public string Encrypt(string input)
    {
        return BCrypt.Net.BCrypt.HashPassword(input);
    }

    public bool Verify(string input, string hash)
    {
        return BCrypt.Net.BCrypt.Verify(input, hash);
    }
}
