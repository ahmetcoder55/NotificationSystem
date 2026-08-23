using NotificationSystem.Business.Abstract;
using NotificationSystem.DataAccess.Abstract;

namespace NotificationSystem.Business.Concrete
{
    public class ServiceManager : IServiceManager
    {
        private readonly Lazy<INotificationService> _service;

        public ServiceManager(IRepositoryManager repositoryManager)
        {
            _service= new Lazy<INotificationService>(() => new NotificationManager(repositoryManager));
        }
        public INotificationService NotificationService => _service.Value;
    }
}