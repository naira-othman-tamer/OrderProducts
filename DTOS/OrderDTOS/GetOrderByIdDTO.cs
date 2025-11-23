

namespace OrderProducts.DTOS.OrderDTOS
{
    public class GetOrderByIdDTO : IGetByIdDTO<Order>
    {
        public int OrderId { get; set; }
        public int? CustomerId { get; set; }
        public DateTime? OrderDate { get; set; }

        public int? Amount { get; set; }

        public IEnumerable<ProductInOrderDTO>? Products { get; set; } = new List<ProductInOrderDTO>();
    }
}
