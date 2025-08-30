using medical_quote.Entities;
using medical_quote.Interfaces.Repositories;

namespace medical_quote.Services.InMemoryStorageService;

public class PatientInMemoryRepository(ILogger<PatientInMemoryRepository> logger)
    : IPatientRepository
{
    private readonly List<Patient> patients =
    [
        new("Jane Doe", "Janedoe@gmail.com", "password", []),
    ];

    public Task<Patient?> GetPatientByEmailAsync(string email)
    {
        var patient = patients.FirstOrDefault(p => p.Email == email);
        return Task.FromResult(patient);
    }

    public Task<Patient?> GetPatientByIdAsync(Guid patientId)
    {
        var patient = patients.FirstOrDefault(p => p.Id == patientId);
        return Task.FromResult(patient);
    }

    public Task<bool> LoginAsync(string email, string password)
    {
        var doctor = patients.FirstOrDefault(d => d.VerifyLogin(email, password));
        return Task.FromResult(doctor != null);
    }

    public Task RegisterPatientAsync(Patient patient)
    {
        patients.Add(patient);
        logger.LogInformation("Registered new patient: {Patient}", patient.Email);
        return Task.CompletedTask;
    }

    public Task Update(Patient patient)
    {
        var existingPatient = patients.FirstOrDefault(p => p.Id == patient.Id);
        if (existingPatient != null)
        {
            existingPatient.FullName = patient.FullName;
            existingPatient.Email = patient.Email;
            existingPatient.Password = patient.Password;
            existingPatient.MedicalHistory = patient.MedicalHistory;
        }

        logger.LogInformation("Updated patient: {Patient}", patient.Email);
        return Task.CompletedTask;
    }
}
