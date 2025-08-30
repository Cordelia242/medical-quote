using medical_quote.Entities;
using medical_quote.Interfaces.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace medical_quote.Controllers.Patients;

[Route("api/[controller]")]
[ApiController]
public class PatientQuoteController(IQuoteRepository quoteRepository) : ControllerBase
{
    [HttpPost("register")]
    public async Task<IActionResult> RegisterQuote([FromBody] Dtos.RegisterQuoteRequest request)
    {
        var quote = new Quote(request.PatientId, request.AppointmentDate, request.SpecialtyId);
        await quoteRepository.RegisterQuoteAsync(quote);
        return Ok(quote);
    }

    [HttpPost("{quoteId:guid}/cancel")]
    public async Task<IActionResult> CancelQuote(
        [FromRoute] Guid quoteId,
        [FromQuery] Guid patientId
    )
    {
        var quote = await quoteRepository.GetQuoteByIdAsync(quoteId);
        if (quote is null || quote.PatientId != patientId)
            return NotFound();
        quote.UpdateStatus(QuoteStatus.Cancelled, Guid.Empty);
        await quoteRepository.UpdateQuoteAsync(quote);
        return Ok(quote);
    }

    [HttpPost("{quoteId:guid}/reschedule")]
    public async Task<IActionResult> RescheduleQuote(
        [FromRoute] Guid quoteId,
        [FromQuery] Guid patientId,
        [FromQuery] DateTime newDate
    )
    {
        var quote = await quoteRepository.GetQuoteByIdAsync(quoteId);
        if (quote is null || quote.PatientId != patientId)
            return NotFound();
        quote.Reschedule(newDate);
        await quoteRepository.UpdateQuoteAsync(quote);
        return Ok(quote);
    }
}
