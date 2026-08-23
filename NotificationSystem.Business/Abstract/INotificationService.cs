using NotificationSystem.Entities;
using NotificationSystem.Entities.Concrete;

namespace NotificationSystem.Business.Abstract;

public interface INotificationService
{
    Task SendNotificationAsync(string title, string message);
    Task<IEnumerable<Notification>> GetAllNotificationsAsync();
    Task MarkAsReadAsync(int id);
}