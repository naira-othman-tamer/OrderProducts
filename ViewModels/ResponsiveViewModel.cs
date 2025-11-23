
namespace OrderProducts.ViewModels
{
    public class ResponsiveViewModel<T>
    {
        public bool IsSuccess { get; set; }
        public ErrorCode Code { get; set; }
        public string Message { get; set; }

        public T Data { get; set; }

        public static ResponsiveViewModel<T> Success(T data , string message = "Operation Completed Successfully")
        {
            return new ResponsiveViewModel<T>()
            {
                IsSuccess = true,
                Message = message,
                Data = data
            };
        } 

    }
}
