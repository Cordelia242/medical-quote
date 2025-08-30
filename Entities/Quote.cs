using System;

namespace medical_quote.Entities;

public class Quote(Guid patientId, DateTime appointmentDate, Guid specialtyId)
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid PatientId { get; set; } = patientId;
    public Guid? DoctorId { get; set; }
    public DateTime AppointmentDate { get; set; } = appointmentDate;
    public Guid SpecialtyId { get; set; } = specialtyId;
    public string Notes { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public QuoteStatus Status { get; set; } = QuoteStatus.Pending;

    public void Reschedule(DateTime newDate)
    {
        AppointmentDate = newDate;
        Status = QuoteStatus.Pending;
    }

    public void UpdateStatus(QuoteStatus newStatus, Guid doctorId)
    {
        DoctorId = doctorId;
        Status = newStatus;
    }
}

public enum QuoteStatus
{
    Pending,
    Confirmed,
    Rejected,
    Cancelled,
    Completed,
}
