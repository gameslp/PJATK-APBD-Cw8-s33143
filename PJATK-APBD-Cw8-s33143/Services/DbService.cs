using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s33143.DTOs;
using PJATK_APBD_Cw8_s33143.Context;
using PJATK_APBD_Cw8_s33143.Models;

namespace PJATK_APBD_Cw8_s33143.Services;

public class DbService (MyDbContext ctx) : IDbService
{
    public async Task<ICollection<PatientDTO>> GetPatientsAsync(string? search, CancellationToken ct)
    {
        var searchPattern = $"%{search.Trim()}%";
        
        var query = ctx.Patients.AsNoTracking()
            .Where(p => search == null ||
                        EF.Functions.Like(p.FirstName, searchPattern) ||
                        EF.Functions.Like(p.LastName, searchPattern));

        return await query
            .Select(p => new PatientDTO(
                p.Pesel,
                p.FirstName,
                p.LastName,
                p.Age,
                p.Sex ? "Male" : "Female",
                p.Admissions.Select(a => new AdmissionDTO(
                    a.Id,
                    a.AdmissionDate,
                    a.DischargeDate,
                    new WardDTO(
                        a.Ward.Id,
                        a.Ward.Name,
                        a.Ward.Description
                    )
                )).ToList(),
                p.BedAssignments.Select(b => new BedAssignmentDTO(
                    b.Id,
                    b.From,
                    b.To,
                    new BedDTO(
                        b.Bed.Id,
                        new BedTypeDTO(
                            b.Bed.BedType.Id,
                            b.Bed.BedType.Name,
                            b.Bed.BedType.Description
                        ),
                        new RoomDTO(
                            b.Bed.Room.Id,
                            b.Bed.Room.HasTv,
                            new WardDTO(
                                b.Bed.Room.Ward.Id,
                                b.Bed.Room.Ward.Name,
                                b.Bed.Room.Ward.Description
                            )
                        )
                    )
                )).ToList()
            )).ToListAsync();
    }
}