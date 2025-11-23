

namespace OrderProducts.DTOS.OrderDTOS
{
    public class DeleteOrderDTO : IDeleteDTO<Order>
    {
        public int Id { get; set; }
       
    }
}
