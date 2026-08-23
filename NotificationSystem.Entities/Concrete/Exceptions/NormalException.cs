namespace NotificationSystem.Entities.Concrete.Exceptions
{
    public class NormalException
    {
        public int Id { get; set; }
        public string? Message { get; set; }

        public string? ExceptionName { get; set; }

        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}