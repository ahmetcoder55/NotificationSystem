namespace NotificationSystem.Entities.Concrete.Exceptions
{
    public abstract class BaseException:Exception
    {
        public BaseException(NormalException normalException):base(normalException.ExceptionName)
        {
            
        }
    }
}