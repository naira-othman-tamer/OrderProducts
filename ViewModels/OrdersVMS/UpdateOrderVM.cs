using OrderProducts.DTOS.OrderDTOS;

namespace OrderProducts.ViewModels.OrdersVMS
{
    public class UpdateOrderVM
    {
        public int ID { get; set; }

        public int? Amount { get; set; }

        public IEnumerable<ProductInOrderDTO>? Products { get; set; } = new List<ProductInOrderDTO>();
    }
}
