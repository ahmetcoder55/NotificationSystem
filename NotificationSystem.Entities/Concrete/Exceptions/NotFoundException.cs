namespace NotificationSystem.Entities.Concrete.Exceptions
{
    public class NotFoundException:BaseException
    {
        public NotFoundException(NormalException exception):base(exception)
        {
           
        }
       

    }
}