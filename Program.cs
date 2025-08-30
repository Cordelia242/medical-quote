using medical_quote.Interfaces.Repositories;
using medical_quote.Interfaces.Services;
using medical_quote.Services.EncryptorService;
using medical_quote.Services.InMemoryStorageService;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .ReadFrom.Configuration(builder.Configuration)
    .CreateLogger();

builder.Host.UseSerilog();

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddSingleton<IPatientRepository, PatientInMemoryRepository>();
builder.Services.AddSingleton<IDoctorRepository, DoctorInMemoryRepository>();
builder.Services.AddSingleton<IQuoteRepository, QuoteInMemoryRepository>();
builder.Services.AddSingleton<ISpecialtyRepository, SpecialtyInMemoryRepository>();
builder.Services.AddTransient<IEncryptorService, EncryptorService>();
builder.Services.AddControllers();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
