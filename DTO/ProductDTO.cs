using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    public record ProductDTORequest
    (
        [Required] string ProductName, [Required] int CategoryId,
        [Required] decimal Price, [Required] string Description,
        [Required] string ImageName
    );
    public record ProductDTOResponse(
        int Id,
        string ProductName,
        int CategoryId,
        decimal Price,
        string Description,
        string ImageName,
        string CategoryName        
    );
}
