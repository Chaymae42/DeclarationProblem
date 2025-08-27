namespace Declaration.Application.Common
{
    public class ServiceResult<T>
    {
        public bool IsSuccess { get; init; }
        public string? Error { get; init; }
        public T? Value { get; init; }
        public static ServiceResult<T> Success(T v) => new() { IsSuccess = true, Value = v };
        public static ServiceResult<T> Failure(string e) => new() { IsSuccess = false, Error = e };
    }
}
