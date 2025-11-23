
namespace OrderProducts.Repository
{
    public class OrderRepository : GeneralRepository<Order>
    {
        private readonly Context _context;
        public OrderRepository(Context context) : base(context)
        {
            _context = context;
        }
    }
}
