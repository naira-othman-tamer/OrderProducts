using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OrderProducts.Models
{
    public class Product :BaseModel
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Description { get; set; }

        [Range(0,int.MaxValue , ErrorMessage ="Price must be positive ")]
        public double? Price { get; set; }

        [Range(0, int.MaxValue , ErrorMessage ="Stock cannot be Negative")]
        public int Stock { get; set; } = 0;


        
    }
}
