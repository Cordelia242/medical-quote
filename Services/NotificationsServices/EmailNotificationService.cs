using System;
using medical_quote.Interfaces.Services;

namespace medical_quote.Services.NotificationsServices;

public class EmailNotificationService(ILogger<EmailNotificationService> logger)
    : INotificationService
{
    public void SendNotification(string to, string message)
    {
        logger.LogInformation("Sending email to {to} with message: {message}", to, message);
    }
}
