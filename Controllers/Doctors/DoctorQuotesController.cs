using medical_quote.Controllers.Doctors.Dtos;
using medical_quote.Entities;
using medical_quote.Interfaces.Repositories;
using medical_quote.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace medical_quote.Controllers.Doctors;

[Route("api/[controller]")]
[ApiController]
public class DoctorQuotesController(
    IQuoteRepository quoteRepository,
    IPatientRepository patientRepository,
    INotificationService notificationService
) : ControllerBase
{
    [HttpGet("quotes/doctor/{doctorId:guid}")]
    public async Task<IActionResult> GetQuotesByDoctorId([FromRoute] Guid doctorId)
    {
        var quotes = await quoteRepository.GetQuotesByDoctorIdAsync(doctorId);
        return Ok(quotes);
    }

    [HttpGet("quotes/specialty/{specialtyId:guid}")]
    public async Task<IActionResult> GetQuotesBySpecialtyId([FromRoute] Guid specialtyId)
    {
        var quotes = await quoteRepository.GetQuotesBySpecialtyIdAsync(specialtyId);
        return Ok(quotes);
    }

    [HttpPost("quotes/{quoteId:guid}/finish")]
    public async Task<IActionResult> FinishQuote(
        [FromRoute] Guid quoteId,
        [FromBody] FinishQuoteRequest request
    )
    {
        var quote = await quoteRepository.GetQuoteByIdAsync(quoteId);
        if (quote is null || quote.DoctorId != request.DoctorId)
            return NotFound();

        quote.UpdateStatus(QuoteStatus.Completed, request.DoctorId);
        quote.Notes = request.Notes;
        return Ok(quote);
    }

    [HttpPost("quotes/{quoteId:guid}/approve")]
    public async Task<IActionResult> ApproveQuote(
        [FromRoute] Guid quoteId,
        [FromQuery] Guid doctorId
    )
    {
        var quote = await quoteRepository.GetQuoteByIdAsync(quoteId);
        if (quote is null)
            return NotFound();

        var patient = await patientRepository.GetPatientByIdAsync(quote.PatientId);
        if (patient is null)
            return NotFound();

        notificationService.SendNotification(patient.Contact, "Your quote has been approved");
        quote.UpdateStatus(QuoteStatus.Confirmed, doctorId);
        await quoteRepository.UpdateQuoteAsync(quote);
        return Ok(quote);
    }

    [HttpPost("quotes/{quoteId:guid}/reject")]
    public async Task<IActionResult> RejectQuote(
        [FromRoute] Guid quoteId,
        [FromQuery] Guid doctorId
    )
    {
        var quote = await quoteRepository.GetQuoteByIdAsync(quoteId);
        if (quote is null)
            return NotFound();

        quote.UpdateStatus(QuoteStatus.Rejected, doctorId);
        await quoteRepository.UpdateQuoteAsync(quote);
        return Ok(quote);
    }
}
