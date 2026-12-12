using System.ComponentModel.DataAnnotations;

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
