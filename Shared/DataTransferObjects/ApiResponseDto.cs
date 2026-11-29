namespace Shared.DataTransferObjects
{
    public class ApiResponseDto<T>
    {
        public bool Error { get; set; }
        public int StatusCode { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
    }
}
