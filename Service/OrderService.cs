
namespace OrderProducts.Service
{
    public class OrderService : GeneralService<Order ,AddOrderDTO , DeleteOrderDTO, GetAllOrdersDTO, GetOrderByIdDTO, UpdateOrderDTO>
    {
        private readonly OrderRepository _orderRepository;
        private readonly IMapper _mapper;


        public OrderService(OrderRepository orderRepository, IMapper mapper) : base (orderRepository , mapper)
        {
           _orderRepository = orderRepository;
            _mapper = mapper;
        }
    }
}
