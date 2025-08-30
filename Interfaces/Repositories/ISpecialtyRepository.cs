using medical_quote.Entities;

namespace medical_quote.Interfaces.Repositories;

public interface ISpecialtyRepository
{
    public Task<IEnumerable<Specialty>> GetAllSpecialtiesAsync();
    public Task AddSpecialtyAsync(Specialty specialty);
}
