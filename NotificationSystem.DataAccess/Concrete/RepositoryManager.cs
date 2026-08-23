using NotificationSystem.DataAccess.Abstract;
using NotificationSystem.DataAccess.Concrete.Contexts;

namespace NotificationSystem.DataAccess.Concrete
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly NotificationAppDbContext _context;
        private readonly Lazy<INotificationRepository> _repository;

        public RepositoryManager(NotificationAppDbContext context)
        {
            _context = context;
            _repository=new Lazy<INotificationRepository>(()=>new NotificationRepository(_context));
        }

        public INotificationRepository Notifications => _repository.Value;

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}