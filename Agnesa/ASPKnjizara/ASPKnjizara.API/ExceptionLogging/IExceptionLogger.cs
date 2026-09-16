namespace ASPKnjizara.API.ExceptionLogging
{
    public interface IExceptionLogger
    {
        Guid Log(Exception ex);
    }
}
