
namespace OrderProducts.Repository
{
    public class ProductRepository : GeneralRepository<Product>
    {
        private readonly Context _context;
        public ProductRepository(Context context) : base(context)
        {
            _context = context;
        }
    }
}
