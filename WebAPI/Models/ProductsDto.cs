using System.ComponentModel.DataAnnotations;

namespace webapi.Models
{
    public class ProductsDto
    {
        [Required]
        public string Name {get; set;} = "";

        [Required]
        public string Brand {get; set;} = "";

        [Required]
        public string Category {get; set;} = "";

        [Required]
        public decimal Price {get; set;} = 0;

        [Required]
        public string Description {get; set;} = "";
    }
}