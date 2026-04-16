namespace examensarbete_km.application.Helpers;
public enum ServiceError
{
    None,
    NotFound,   
    Forbidden,
    Unauthorized,
    Conflict
}

public class ServiceResult<T>
{
    public T? Data { get; set; }
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public ServiceError Error { get; set; } = ServiceError.None;

    //private ServiceResult(T? data, bool success, string errorMessage, ServiceError error)
    //{
    //    Data = data;
    //    Success = success;
    //    ErrorMessage = errorMessage;
    //    Error = error;
    //}

    protected ServiceResult() { }

    public static ServiceResult<T> Ok(T data)
    {
        return new ServiceResult<T>
        {
            Data = data,
            Success = true,
            ErrorMessage = string.Empty,
            Error = ServiceError.None
        };
    }

    public static ServiceResult<T> Fail(ServiceError error, string errorMessage)
    {
        return new ServiceResult<T>
        {
            Data = default,
            Success = false,
            ErrorMessage = errorMessage,
            Error = error
        };
    }   
}
