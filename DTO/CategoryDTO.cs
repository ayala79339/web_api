using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    public record CategoryDTORequest (
        [Required] string CategoryName
    );
    public record CategoryDTOResponse(
        int Id,
        string CategoryName
    );


}
