using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    public record UserDTOResponse(
        int Id,
        string Email,
        string FirstName,
        string LastName
    );
    public record UserDTORequest(
         [EmailAddress, Required] string Email,
         [Required] string Password,
         [Required] string FirstName,
         [Required] string LastName
    );

 
   
}
