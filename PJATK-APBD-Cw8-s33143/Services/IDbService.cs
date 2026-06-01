using PJATK_APBD_Cw8_s33143.DTOs;

namespace PJATK_APBD_Cw8_s33143.Services;

public interface IDbService
{
    Task <ICollection<PatientDTO>> GetPatientsAsync(string? search, CancellationToken ct);
    Task AssignPatientToBed (string pesel, AssignBedRequestDTO request, CancellationToken ct);
}