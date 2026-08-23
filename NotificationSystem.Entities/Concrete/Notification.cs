using System.ComponentModel.DataAnnotations;
using NotificationSystem.Entities.Abstract;

namespace NotificationSystem.Entities.Concrete
{
    public class Notification:IEntity
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage ="Title is required.")]
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}