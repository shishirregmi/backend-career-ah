namespace JobPortal.Application.Common;

public class OperationResult<T>
{
    public bool IsSuccess { get; private set; }
    public string Message { get; private set; } = string.Empty;
    public T? Data { get; private set; }
    public IEnumerable<AppError>? Errors { get; private set; }

    public static OperationResult<T> Success(T data, string message)
    {
        return new OperationResult<T>
        {
            IsSuccess = true,
            Data = data,
            Message = message
        };
    }

    public static OperationResult<T> Failure(string message, IEnumerable<AppError>? errors = null)
    {
        return new OperationResult<T>
        {
            IsSuccess = false,
            Message = message,
            Errors = errors
        };
    }
}
