using medical_quote.Entities;
using medical_quote.Interfaces.Repositories;

namespace medical_quote.Services.InMemoryStorageService;

public class DoctorInMemoryRepository : IDoctorRepository
{
    private readonly List<Doctor> doctors =
    [
        new("Jhon Doe ", "jhondoe@gmail.com", "password", Guid.NewGuid()),
    ];

    public Task<Doctor?> GetDoctorByEmailAsync(string email)
    {
        var doctor = doctors.FirstOrDefault(d => d.Email == email);
        return Task.FromResult(doctor);
    }
}
