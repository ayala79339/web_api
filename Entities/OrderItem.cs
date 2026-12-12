using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class OrderItem
    {
        [Required]
        public int ProductId { get; set; }
        [Required]
        public int OrderId { get; set; }
        [Required]
        public int Quantity { get; set; }
        [Key]
        public int Id { get; set; }

        public virtual Product? Product { get; set; }
    }
}
