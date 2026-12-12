using System.ComponentModel.DataAnnotations;

namespace DTO
{
    public record OrderItemDTOResponse(
      int ProductId,int Quantity,string ProductName);
    public record OrderItemDTORequest(
       [Required] int ProductId, [Required] int Quantity);
}
