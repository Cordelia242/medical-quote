using System;
using medical_quote.Entities;
using medical_quote.Interfaces.Repositories;

namespace medical_quote.Services.InMemoryStorageService;

public class QuoteInMemoryRepository(ILogger<QuoteInMemoryRepository> logger) : IQuoteRepository
{
    private readonly List<Quote> quotes =
    [
        new(
            new Guid("f47ac10b-58cc-4372-a567-0e02b2c3d479"),
            DateTime.UtcNow.AddDays(1),
            new Guid("f47ac10b-58cc-4372-a567-0e02b2c3d479")
        ),
    ];

    public Task<Quote?> GetQuoteByIdAsync(Guid quoteId)
    {
        var quote = quotes.FirstOrDefault(q => q.Id == quoteId);
        return Task.FromResult(quote);
    }

    public Task<IEnumerable<Quote>> GetQuotesByDoctorIdAsync(Guid doctorId)
    {
        return Task.FromResult(quotes.Where(q => q.DoctorId == doctorId));
    }

    public Task<IEnumerable<Quote>> GetQuotesBySpecialtyIdAsync(Guid specialtyId)
    {
        return Task.FromResult(quotes.Where(q => q.SpecialtyId == specialtyId));
    }

    public Task RegisterQuoteAsync(Quote quote)
    {
        quotes.Add(quote);
        logger.LogInformation("Registered new quote: {QuoteId}", quote.Id);
        return Task.CompletedTask;
    }

    public Task UpdateQuoteAsync(Quote quote)
    {
        var existingQuote = quotes.FirstOrDefault(q => q.Id == quote.Id);
        if (existingQuote != null)
        {
            existingQuote.DoctorId = quote.DoctorId;
            existingQuote.SpecialtyId = quote.SpecialtyId;
            logger.LogInformation("Updated quote: {QuoteId}", quote.Id);
        }
        return Task.CompletedTask;
    }
}
