namespace PJATK_APBD_Cw8_s33143.DTOs;

public record AdmissionDTO(
    int Id,
    DateTime AdmissionDate,
    DateTime? DischargeDate,
    WardDTO Ward
);