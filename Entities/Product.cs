using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Product
    {
        [Required]
        public string ProductName { get; set; } = string.Empty;
        [Required]
        public int CategoryId { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; } = string.Empty;
        [Required]
        public string ImageName { get; set; } = string.Empty;
        [Key]
        public int Id { get; set; }

        public virtual Category? Category { get; set; }
    }
}
