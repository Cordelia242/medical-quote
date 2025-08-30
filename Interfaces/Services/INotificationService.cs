using System;

namespace medical_quote.Interfaces.Services;

public interface INotificationService
{
    public void SendNotification(string to, string message);
}
