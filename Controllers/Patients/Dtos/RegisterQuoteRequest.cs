namespace medical_quote.Controllers.Patients.Dtos;

public class RegisterQuoteRequest
{
    public Guid PatientId { get; set; }
    public DateTime AppointmentDate { get; set; }
    public Guid SpecialtyId { get; set; }
}
