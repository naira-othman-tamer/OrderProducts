
namespace OrderProducts.ViewModels
{
    public class SuccessResponsiveViewModel<T> : ResponsiveViewModel<T>
    {
        public SuccessResponsiveViewModel(T Data , string Message) 
        {
            this.Data = Data;
            this.Message = Message;
            IsSuccess = true;
        }
    }
}
