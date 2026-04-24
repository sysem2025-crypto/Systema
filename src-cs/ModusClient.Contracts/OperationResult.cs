namespace ModusClient.Contracts;

public sealed class OperationResult
{
    public bool IsSuccess { get; init; }
    public string Message { get; init; } = string.Empty;
    public int NativeCode { get; init; }

    public static OperationResult Success(string message) => new()
    {
        IsSuccess = true,
        Message = message
    };

    public static OperationResult Failure(string message, int nativeCode = 0) => new()
    {
        IsSuccess = false,
        Message = message,
        NativeCode = nativeCode
    };
}
