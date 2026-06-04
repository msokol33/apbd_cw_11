using Microsoft.EntityFrameworkCore;
using WebApplication.Data;
using WebApplication.Dtos;
using WebApplication.Models;

namespace WebApplication.Repositories;

public sealed class PatientsRepository(HospitalContext context) : IPatientsRepository
{
    public async Task<IReadOnlyCollection<PatientDto>> GetPatientsAsync(string? search, CancellationToken cancellationToken = default)
    {
        var query = context.Patients.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var pattern = $"%{search.Trim()}%";
            query = query.Where(p =>
                EF.Functions.Like(p.FirstName, pattern) ||
                EF.Functions.Like(p.LastName, pattern));
        }

        var patients = await query
            .OrderBy(p => p.LastName)
            .ThenBy(p => p.FirstName)
            .Select(p => new PatientDto
            {
                Pesel = p.Pesel,
                FirstName = p.FirstName,
                LastName = p.LastName,
                Age = p.Age,
                Sex = p.Sex
            })
            .ToListAsync(cancellationToken);

        return patients;
    }

    public Task<bool> PatientExistsAsync(string pesel, CancellationToken cancellationToken = default)
        => context.Patients.AnyAsync(p => p.Pesel == pesel, cancellationToken);

    public Task<bool> WardExistsAsync(int wardId, CancellationToken cancellationToken = default)
        => context.Wards.AnyAsync(w => w.Id == wardId, cancellationToken);

    public Task<bool> BedTypeExistsAsync(int bedTypeId, CancellationToken cancellationToken = default)
        => context.BedTypes.AnyAsync(bt => bt.Id == bedTypeId, cancellationToken);

    public async Task<AvailableBedForAssignment?> FindAvailableBedAsync(
        int wardId,
        int bedTypeId,
        DateTime from,
        DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var requestedTo = to ?? DateTime.MaxValue;

        var bed = await context.Beds
            .Where(b => b.Room.WardId == wardId && b.BedTypeId == bedTypeId)
            .Where(b => !context.BedAssignments.Any(ba =>
                ba.BedId == b.Id &&
                ba.From < requestedTo &&
                from < (ba.To ?? DateTime.MaxValue)))
            .OrderBy(b => b.Id)
            .Select(b => new AvailableBedForAssignment(
                b.Id,
                b.RoomId,
                b.Room.WardId,
                b.BedTypeId))
            .FirstOrDefaultAsync(cancellationToken);

        return bed;
    }

    public async Task<CreatedBedAssignmentData> CreateBedAssignmentAsync(
        string patientPesel,
        int bedId,
        DateTime from,
        DateTime? to,
        CancellationToken cancellationToken = default)
    {
        var assignment = new BedAssignment
        {
            PatientPesel = patientPesel,
            BedId = bedId,
            From = from,
            To = to
        };

        context.BedAssignments.Add(assignment);
        await context.SaveChangesAsync(cancellationToken);

        return new CreatedBedAssignmentData(
            assignment.Id,
            assignment.PatientPesel,
            assignment.BedId,
            assignment.From,
            assignment.To);
    }
}

