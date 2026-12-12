using System.ComponentModel.DataAnnotations;

namespace Entities
{
    public class Category
    {
        [Required]
        public string CategoryName { get; set; } = string.Empty;
        [Key]
        public int Id { get; set; }
    }
}
