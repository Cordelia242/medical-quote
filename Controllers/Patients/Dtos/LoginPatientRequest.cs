namespace medical_quote.Controllers.Patients.Dtos;

public class LoginPatientRequest
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}
