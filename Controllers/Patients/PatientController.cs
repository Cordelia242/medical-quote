using medical_quote.Controllers.Patients.Dtos;
using medical_quote.Entities;
using medical_quote.Interfaces.Repositories;
using medical_quote.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace medical_quote.Controllers.Patients;

[Route("api/[controller]")]
[ApiController]
public class PatientController(
    IPatientRepository patientRepository,
    IEncryptorService encryptorService,
    ILogger<PatientController> logger
) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginPatientRequest request)
    {
        var patient = await patientRepository.GetPatientByEmailAsync(request.Email);
        if (patient is null)
        {
            logger.LogWarning("Login attempt with unregistered email: {Email}", request.Email);
            return Unauthorized();
        }

        var success = encryptorService.Verify(request.Password, patient.Password);
        if (!success)
        {
            logger.LogWarning("Failed login attempt for email: {Email}", request.Email);
            return Unauthorized();
        }
        logger.LogInformation("Successful login for email: {Email}", request.Email);
        return Ok();
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterPatientRequest request)
    {
        var hashedPassword = encryptorService.Encrypt(request.Password);
        var patient = new Patient(
            request.Name,
            request.Email,
            hashedPassword,
            request.MedicalHistory
        );

        logger.LogInformation("Registered new patient: {Patient}", patient.Email);
        await patientRepository.RegisterPatientAsync(patient);

        return Ok(patient);
    }

    [HttpPut("history/patient/{patientId:guid}")]
    public async Task<IActionResult> UpdateMedicalHistory(
        [FromRoute] Guid patientId,
        [FromBody] UpdateMedicalHistoryRequest request
    )
    {
        var patient = await patientRepository.GetPatientByIdAsync(patientId);
        if (patient is null)
            return NotFound();

        patient.MedicalHistory.AddRange(request.MedicalHistory);
        await patientRepository.Update(patient);
        return Ok(patient);
    }
}
