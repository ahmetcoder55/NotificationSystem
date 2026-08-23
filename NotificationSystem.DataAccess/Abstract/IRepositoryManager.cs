namespace NotificationSystem.DataAccess.Abstract
{
    public interface IRepositoryManager
    {
        public INotificationRepository Notifications {get;}

        Task SaveChangesAsync();
    }
}