
namespace OrderProducts.Data
{
    public class Context :DbContext
    {
        public Context(DbContextOptions<Context> options) : base(options) 
        {

        }

      public DbSet<Order> Orders { get; set; }

        public DbSet<Product> Products { get; set; }

    }
}
