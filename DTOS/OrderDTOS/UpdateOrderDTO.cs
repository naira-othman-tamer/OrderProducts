

namespace OrderProducts.DTOS.OrderDTOS
{
    public class UpdateOrderDTO : IUpdateDTO<Order>
    {
        public int ID { get; set; }

        public int? Amount { get; set; }

        public IEnumerable<ProductInOrderDTO>? Products { get; set; } = new List<ProductInOrderDTO>();
    }
}
