using System;

namespace medical_quote.Controllers.Doctors.Dtos;

public class FinishQuoteRequest
{
    public required Guid DoctorId { get; set; }
    public required string Notes { get; set; }
}
