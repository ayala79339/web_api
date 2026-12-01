using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DTO
{
    public record OrderItemDTOResponse(
      int ProductId,int Quantity,string ProductName);
    public record OrderItemDTORequest(
       [Required] int productId, [Required] int Quantity);

}
