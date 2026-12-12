using System.ComponentModel.DataAnnotations;

namespace Entities
{
   public class UserLog
    {
            [Required]
            public string Email { get; set; } = string.Empty;
            [Required]
            public string Password { get; set; } = string.Empty;
    }
}
