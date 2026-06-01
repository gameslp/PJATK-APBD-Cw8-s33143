namespace PJATK_APBD_Cw8_s33143.DTOs;

public record BedAssignmentDTO(
    int Id,
    DateTime From,
    DateTime? To,
    BedDTO Bed
);