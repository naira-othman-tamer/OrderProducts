using OrderProducts.DTOS.OrderDTOS;

namespace OrderProducts.ViewModels.OrdersVMS
{
    public class OrderVMProfile :Profile
    {
        public OrderVMProfile()
        {
            CreateMap<AddOrderVM,AddOrderDTO>().ReverseMap();

            CreateMap<DeleteOrderVM,DeleteOrderDTO>().ReverseMap();

            CreateMap<GetAllOrdersVM,GetAllOrdersDTO>().ReverseMap();

            CreateMap<GetOrderByIdVM,GetOrderByIdDTO>().ReverseMap();

            CreateMap<UpdateOrderVM,UpdateOrderDTO>().ReverseMap();
        }
    }
}
