using System;

namespace medical_quote.Controllers.Patients.Dtos;

public class RegisterPatientRequest
{
    public required string Name { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public List<string> MedicalHistory { get; set; } = [];
}
