using medical_quote.Entities;

namespace medical_quote.Interfaces.Repositories;

public interface IPatientRepository
{
    Task<Patient?> GetPatientByEmailAsync(string email);
    Task<bool> LoginAsync(string email, string password);
    Task RegisterPatientAsync(Patient patient);
    Task<Patient?> GetPatientByIdAsync(Guid patientId);
    Task Update(Patient patient);
}
