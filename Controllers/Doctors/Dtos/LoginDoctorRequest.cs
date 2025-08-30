using System;

namespace medical_quote.Controllers.Doctors.Dtos;

public class LoginDoctorRequest
{
    public required string Email { get; set; }
    public required string Password { get; set; }
}
