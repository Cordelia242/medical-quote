using System;
using medical_quote.Entities;
using medical_quote.Interfaces.Repositories;

namespace medical_quote.Services.InMemoryStorageService;

public class SpecialtyInMemoryRepository(ILogger<SpecialtyInMemoryRepository> logger)
    : ISpecialtyRepository
{
    private readonly List<Specialty> specialties =
    [
        new("Cardiologia"),
        new("Neurologia"),
        new("Pediatria"),
    ];

    public Task AddSpecialtyAsync(Specialty specialty)
    {
        specialties.Add(specialty);
        logger.LogInformation("Added specialty: {Specialty}", specialty.Name);
        return Task.CompletedTask;
    }

    public Task<IEnumerable<Specialty>> GetAllSpecialtiesAsync()
    {
        return Task.FromResult(specialties.AsEnumerable());
    }
}
