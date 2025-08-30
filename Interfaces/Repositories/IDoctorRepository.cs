using medical_quote.Entities;

namespace medical_quote.Interfaces.Repositories;

public interface IDoctorRepository
{
    Task<Doctor?> GetDoctorByEmailAsync(string email);
}
