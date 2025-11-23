
using OrderProducts.ViewModels;
using System.Collections.Generic;

namespace OrderProducts.Controllers
{
    [Route("[controller]/[Action]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly OrderService _orderService;
        private readonly IMapper _mapper;
        public OrderController(OrderService orderService, IMapper mapper)
        {
            _orderService = orderService;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task <ResponsiveViewModel<IEnumerable<GetAllOrdersVM>>> GetAllOrders()
        {
            IEnumerable<GetAllOrdersDTO>? OrdersDTOList = await _orderService.GetAll();
            IEnumerable<GetAllOrdersVM>? OrdersVMList = _mapper.Map<IEnumerable<GetAllOrdersVM>>(OrdersDTOList);
            return ResponsiveViewModel<IEnumerable<GetAllOrdersVM>>.Success(OrdersVMList);
          //  return OrdersVMList;
        }

        [HttpGet]
        public async Task <ResponsiveViewModel<GetOrderByIdVM>> GetOrderById(int id)
        {
           GetOrderByIdDTO? OrderDTO= await _orderService.GetById(id);
            GetOrderByIdVM? OrderVM = _mapper.Map<GetOrderByIdVM>(OrderDTO);
            return ResponsiveViewModel<GetOrderByIdVM>.Success(OrderVM);
            //return OrderVM;
        }

        [HttpPost]
        public async Task<ResponsiveViewModel<AddOrderVM>> CreateNewOrder(AddOrderVM newOrderVM)
        {
           AddOrderDTO? itemDTO = _mapper.Map<AddOrderDTO>(newOrderVM);
             await _orderService.AddItem(itemDTO);
            return ResponsiveViewModel<AddOrderVM>.Success(newOrderVM , "Added Successfully");
            //return true;
        }

        [HttpPut]
        public async Task<ResponsiveViewModel<UpdateOrderVM>> UpdateOrder(UpdateOrderVM OrderFromRequestVM)
        {
            UpdateOrderDTO? OrderDTO = _mapper.Map<UpdateOrderDTO>(OrderFromRequestVM);
            await _orderService.Update(OrderDTO);
            return ResponsiveViewModel<UpdateOrderVM>.Success(OrderFromRequestVM , "Order Updated Successfully");
            //return true;
        }

        [HttpDelete]
        public async Task<ResponsiveViewModel<bool>> CanceleOrder(DeleteOrderVM OrderFromRequestVM)
        {
            DeleteOrderDTO? OrderDTO = _mapper.Map<DeleteOrderDTO>(OrderFromRequestVM);

            await _orderService.SoftDelete(OrderDTO);
            return ResponsiveViewModel<bool>.Success(true,"Order Deleted Successflluy");
        }
    }
}
