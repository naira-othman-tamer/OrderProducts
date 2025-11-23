using OrderProducts.DTOS.OrderDTOS;

namespace OrderProducts.ViewModels.OrdersVMS
{
    public class GetAllOrdersVM
    {
        public int? CustomerId { get; set; }
        public DateTime? OrderDate { get; set; }

        public int? Amount { get; set; }

        public IEnumerable<ProductInOrderDTO>? Products { get; set; } = new List<ProductInOrderDTO>();
    }
}
