using OrderProducts.DTOS.IDTOS;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderProducts.DTOS.productDTOS
{
    public class GetProductByIdDTO : IGetByIdDTO<Product>
    {
        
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
