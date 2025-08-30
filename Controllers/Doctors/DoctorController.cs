using medical_quote.Controllers.Doctors.Dtos;
using medical_quote.Entities;
using medical_quote.Interfaces.Repositories;
using medical_quote.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace medical_quote.Controllers.Doctors;

[Route("api/[controller]")]
[ApiController]
public class DoctorController(
    IDoctorRepository doctorRepository,
    IEncryptorService encryptorService,
    ILogger<DoctorController> logger
) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDoctorRequest request)
    {
        var doctor = await doctorRepository.GetDoctorByEmailAsync(request.Email);
        if (doctor is null)
        {
            logger.LogWarning("Login attempt with unregistered email: {Email}", request.Email);
            return Unauthorized();
        }
        var success = encryptorService.Verify(request.Password, doctor.Password);
        if (!success)
        {
            logger.LogWarning("Failed login attempt for email: {Email}", request.Email);
            return Unauthorized();
        }
        logger.LogInformation("Successful login for email: {Email}", request.Email);
        return Ok();
    }
}
