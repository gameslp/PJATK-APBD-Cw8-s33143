using Microsoft.AspNetCore.Mvc;
using PJATK_APBD_Cw8_s33143.DTOs;
using PJATK_APBD_Cw8_s33143.Services;

namespace PJATK_APBD_Cw8_s33143.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IDbService service) : ControllerBase
{
    [HttpGet]
    public Task<ICollection<PatientDTO>> GetPatients([FromQuery] string? search, CancellationToken ct) =>
        service.GetPatientsAsync(search, ct);
}