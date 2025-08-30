namespace medical_quote.Entities;

public class Patient(
    string fullName,
    string email,
    string password,
    string contact,
    List<string> medicalHistory
) : UserBase(fullName, email, password)
{
    public List<string> MedicalHistory { get; set; } = medicalHistory;
    public string Contact { get; set; } = contact;
}
