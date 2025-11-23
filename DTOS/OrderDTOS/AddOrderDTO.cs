

namespace OrderProducts.DTOS.OrderDTOS
{
    public class AddOrderDTO : IAddDTO<Order>
    {
        public int? CustomerId { get; set; }
     

        public int? Amount { get; set; }

        public IEnumerable<ProductInOrderDTO>? Products { get; set; } = new List<ProductInOrderDTO>();
    }
}
