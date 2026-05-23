using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication.Data;
using WebApplication.Dtos;
using WebApplication.Models;

namespace WebApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(HospitalContext context) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetPatients([FromQuery] string? search)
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
            .ToListAsync();

        return Ok(patients);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<ActionResult<BedAssignmentDto>> AssignBed(string pesel, [FromBody] CreateBedAssignmentRequestDto request)
    {
        if (request.WardId <= 0)
        {
            return BadRequest(new { message = "Pole wardId musi być dodatnią liczbą całkowitą." });
        }

        if (request.BedTypeId <= 0)
        {
            return BadRequest(new { message = "Pole bedTypeId musi być dodatnią liczbą całkowitą." });
        }

        if (request.From == default)
        {
            return BadRequest(new { message = "Pole from jest wymagane." });
        }

        if (request.To.HasValue && request.To.Value <= request.From)
        {
            return BadRequest(new { message = "Pole to musi być późniejsze niż from." });
        }

        var patientExists = await context.Patients.AnyAsync(p => p.Pesel == pesel);
        if (!patientExists)
        {
            return NotFound(new { message = $"Nie znaleziono pacjenta o PESEL {pesel}." });
        }

        var wardExists = await context.Wards.AnyAsync(w => w.Id == request.WardId);
        if (!wardExists)
        {
            return NotFound(new { message = $"Nie znaleziono oddziału o ID {request.WardId}." });
        }

        var bedTypeExists = await context.BedTypes.AnyAsync(bt => bt.Id == request.BedTypeId);
        if (!bedTypeExists)
        {
            return NotFound(new { message = $"Nie znaleziono typu łóżka o ID {request.BedTypeId}." });
        }

        var requestedTo = request.To ?? DateTime.MaxValue;

        var bed = await context.Beds
            .Where(b => b.Room.WardId == request.WardId && b.BedTypeId == request.BedTypeId)
            .Where(b => !context.BedAssignments.Any(ba =>
                ba.BedId == b.Id &&
                ba.From < requestedTo &&
                request.From < (ba.To ?? DateTime.MaxValue)))
            .OrderBy(b => b.Id)
            .Select(b => new
            {
                b.Id,
                b.RoomId,
                b.BedTypeId,
                b.Room.WardId
            })
            .FirstOrDefaultAsync();

        if (bed is null)
        {
            return NotFound(new
            {
                message = "Brak wolnego łóżka o wskazanym typie na podanym oddziale w zadanym okresie."
            });
        }

        var assignment = new BedAssignment
        {
            PatientPesel = pesel,
            BedId = bed.Id,
            From = request.From,
            To = request.To
        };

        context.BedAssignments.Add(assignment);
        await context.SaveChangesAsync();

        var response = new BedAssignmentDto
        {
            Id = assignment.Id,
            PatientPesel = assignment.PatientPesel,
            BedId = assignment.BedId,
            RoomId = bed.RoomId,
            WardId = bed.WardId,
            BedTypeId = bed.BedTypeId,
            From = assignment.From,
            To = assignment.To
        };

        return Created($"/api/patients/{pesel}/bedassignments/{assignment.Id}", response);
    }
}

