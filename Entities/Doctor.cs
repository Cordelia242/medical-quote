namespace medical_quote.Entities;

public class Doctor(string fullName, string email, string password, Guid specialityId) : UserBase(fullName, email, password)
{
    public Guid SpecialtyId { get; set; } = specialityId;

}
