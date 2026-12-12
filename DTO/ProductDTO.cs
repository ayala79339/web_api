using System.ComponentModel.DataAnnotations;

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
    public record ProductsPageDTOResponse
    (List<ProductDTOResponse> Items,
     int TotalCount);
}
