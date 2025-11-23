
namespace OrderProducts.ViewModels.ProductVMS
{
    public class GetAllProductsVM
    {
        public int Productid { get; set; }
        [Required]
        public string ProductName { get; set; }

        [Required]
        public string Description { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Price must be positive ")]
        public double? Price { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Stock cannot be Negative")]
        public int Stock { get; set; } = 0;

    }
}
