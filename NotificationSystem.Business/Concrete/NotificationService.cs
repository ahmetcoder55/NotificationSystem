using NotificationSystem.Business.Abstract;
using NotificationSystem.DataAccess.Abstract;
using NotificationSystem.Entities;
using NotificationSystem.Entities.Concrete;
using NotificationSystem.Entities.Concrete.Exceptions;

namespace NotificationSystem.Business.Concrete;

public class NotificationManager : INotificationService
{
    private readonly IRepositoryManager _unitOfWork;

    public NotificationManager(IRepositoryManager unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task SendNotificationAsync(string title, string message)
    {
        var notification = new Notification
        {
            Title = title,
            Message = message,
            CreatedAt = DateTime.UtcNow, 
            IsRead = false
        };

        await _unitOfWork.Notifications.AddAsync(notification);
        
        await _unitOfWork.SaveChangesAsync(); 
    }

    public async Task<IEnumerable<Notification>> GetAllNotificationsAsync()
    {
        return await _unitOfWork.Notifications.GetAllAsync();
    }

    public async Task MarkAsReadAsync(int id)
    {
        var notification = await _unitOfWork.Notifications.GetByIdAsync(id);
        
        if (notification != null)
        {
            notification.IsRead = true;
            _unitOfWork.Notifications.Update(notification);
            
            await _unitOfWork.SaveChangesAsync();
        }
        else
        {
            throw new NotFoundException(new NormalException
            {
                Id=1,
                CreatedAt=DateTime.UtcNow,
                ExceptionName="Not Found",
                Description="Notification is not found",
                Message="Please you create a notification!"
            });
        }
    }
}