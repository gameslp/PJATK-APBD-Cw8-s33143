using System.ComponentModel.DataAnnotations;

namespace PJATK_APBD_Cw8_s33143.DTOs;

public record AssignBedRequestDTO
(
    [Required] DateTime From,
    DateTime? To,
    [Required] string BedType,
    [Required] string Ward
);