using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Order
    {
        [Required]
        public int UserId { get; set; }
        [Required]
        public decimal TotalSum { get; set; }
        [Required]
        public DateTime OrderDate { get; set; } = DateTime.Now;
        [Key]
        public int Id { get; set; }

        public ICollection<OrderItem> OrderItems { get; set; } = [];

        public virtual User? User { get; set; }
    }
}
