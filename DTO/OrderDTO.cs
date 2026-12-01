using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
 

namespace DTO
{
    public record OrderDTORequest(
        [Required] decimal TotalSum,
        [Required] DateTime OrderDate,
        [Required] int UserId,
        [Required] ICollection<OrderItemDTORequest> OrderItems
        );
    public record OrderDTOResponse(
      int Id,
      decimal TotalSum,
      DateTime OrderDate,
      int UserId,
      string UserName,
      ICollection<OrderItemDTOResponse> OrderItems

      );


}
