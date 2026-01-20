namespace MainService.Application.Dtos
{
    public class GenericResponse<T>
    {
        public bool Success { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }
        public int StatusCode { get; set; }

        public static GenericResponse<T> Ok(T data, string? message = null)
            => new GenericResponse<T> { Success = true, Data = data, Message = message, StatusCode = 200 };

        public static GenericResponse<T> Created(T data, string? message = null)
            => new GenericResponse<T> { Success = true, Data = data, Message = message, StatusCode = 201 };

        public static GenericResponse<T> Fail(string message, int statusCode = 400)
            => new GenericResponse<T> { Success = false, Message = message, StatusCode = statusCode };
    }
}
