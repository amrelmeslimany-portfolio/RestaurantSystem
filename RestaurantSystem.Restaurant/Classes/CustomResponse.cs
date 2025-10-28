namespace RestaurantSystem.Restaurant.API.Classes
{
    public class CustomResponse<T>
    {
        public T? Data { get; set; }
        public bool IsSuccess { get; set; } = true;
        public string? ErrorMsg { get; set; }

        public static CustomResponse<T> Success(T data)
        {
            return new CustomResponse<T>() { Data = data };
        }

        public static CustomResponse<T> Fail(string errorMsg)
        {
            return new CustomResponse<T> { ErrorMsg = errorMsg, IsSuccess = false };
        }
    }
}