using Microsoft.EntityFrameworkCore;
using PJATK_APBD_Cw8_s33143.DTOs;
using PJATK_APBD_Cw8_s33143.Context;
using PJATK_APBD_Cw8_s33143.Exceptions;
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

    public async Task AssignPatientToBed(string pesel, AssignBedRequestDTO request, CancellationToken ct)
    {
        if (request.To.HasValue && request.To.Value <= request.From)
            throw new BadRequestException("Invalid time range: 'To' must be later than 'From'.");

        var patientExists = await ctx.Patients
            .AsNoTracking()
            .AnyAsync(p => p.Pesel == pesel, ct);
        if (!patientExists)
            throw new NotFoundException($"Patient with PESEL '{pesel}' was not found.");

        var ward = await ctx.Wards
            .AsNoTracking()
            .FirstOrDefaultAsync(w => w.Name == request.Ward, ct);
        if (ward is null)
            throw new NotFoundException($"Ward '{request.Ward}' was not found.");

        var bedType = await ctx.BedTypes
            .AsNoTracking()
            .FirstOrDefaultAsync(bt => bt.Name == request.BedType, ct);
        if (bedType is null)
            throw new NotFoundException($"Bed type '{request.BedType}' was not found.");

        var bedsInScope = ctx.Beds
            .Where(b => b.BedTypeId == bedType.Id && b.Room.WardId == ward.Id);

        if (!await bedsInScope.AnyAsync(ct))
            throw new NotFoundException(
                $"No bed of type '{request.BedType}' exists in ward '{request.Ward}'.");

        var requestTo = request.To ?? DateTime.MaxValue;

        var availableBed = await bedsInScope
            .Where(b => !b.BedAssignments.Any(ba =>
                ba.From < requestTo && request.From < (ba.To ?? DateTime.MaxValue)))
            .FirstOrDefaultAsync(ct);

        if (availableBed is null)
            throw new NotFoundException(
                $"All beds of type '{request.BedType}' in ward '{request.Ward}' are occupied between {request.From:o} and {(request.To.HasValue ? request.To.Value.ToString("o") : "open-ended")}.");

        ctx.BedAssignments.Add(new BedAssignment
        {
            PatientPesel = pesel,
            BedId = availableBed.Id,
            From = request.From,
            To = request.To
        });

        await ctx.SaveChangesAsync(ct);
    }
}