using System;
using medical_quote.Interfaces.Services;

namespace medical_quote.Services.NotificationsServices;

public class WhatsappNotificationService(ILogger<WhatsappNotificationService> logger)
    : INotificationService
{
    public void SendNotification(string to, string message)
    {
        logger.LogInformation("Sending WhatsApp message to {to}: {message}", to, message);
    }
}
