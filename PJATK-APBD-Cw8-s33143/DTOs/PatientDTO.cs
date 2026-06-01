namespace PJATK_APBD_Cw8_s33143.DTOs;

public record PatientDTO
(
    string Pesel,
    string FirstName,
    string LastName,
    int Age,
    string Sex,
    ICollection<AdmissionDTO> Admissions,
    ICollection<BedAssignmentDTO> BedAssignments
);