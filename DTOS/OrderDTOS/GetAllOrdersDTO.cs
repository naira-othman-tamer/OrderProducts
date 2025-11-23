

namespace OrderProducts.DTOS.OrderDTOS
{
    public class GetAllOrdersDTO : IGetAllDTO<Order>
    {
        public int? CustomerId { get; set; }
        public DateTime? OrderDate { get; set; }

        public int? Amount { get; set; }

        public IEnumerable<ProductInOrderDTO>? Products { get; set; } = new List<ProductInOrderDTO>();
    }
}
