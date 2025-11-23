namespace OrderProducts.Models
{
    public class Order :BaseModel
    {
        public int? CustomerId { get; set; }
        public DateTime? OrderDate { get; set; } = DateTime.Now;

        public int? TotalAmount { get; set; }

        public IEnumerable<Product>? ProductsList { get; set; } = new List<Product>();
    }
}
