using medical_quote.Entities;

namespace medical_quote.Interfaces.Repositories;

public interface IQuoteRepository
{
    Task<IEnumerable<Quote>> GetQuotesByDoctorIdAsync(Guid doctorId);
    Task<IEnumerable<Quote>> GetQuotesBySpecialtyIdAsync(Guid specialtyId);
    Task<Quote?> GetQuoteByIdAsync(Guid quoteId);
    Task RegisterQuoteAsync(Quote quote);
    Task UpdateQuoteAsync(Quote quote);
}
