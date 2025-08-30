using System;

namespace medical_quote.Entities;

public abstract class UserBase(string fullName, string email, string password)
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = fullName;
    public string Email { get; set; } = email;
    public string Password { get; set; } = password;

    public bool VerifyLogin(string email, string password)
    {
        return Email == email && Password == password;
    }
}
