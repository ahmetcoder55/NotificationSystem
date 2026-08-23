using NotificationSystem.DataAccess.Abstract;
using NotificationSystem.DataAccess.Concrete.Contexts;
using NotificationSystem.Entities.Concrete;

namespace NotificationSystem.DataAccess.Concrete
{
    public class NotificationRepository : GenericRepository<Notification, NotificationAppDbContext>,INotificationRepository
    {
        public NotificationRepository(NotificationAppDbContext context) : base(context)
        {
        }
    }
}