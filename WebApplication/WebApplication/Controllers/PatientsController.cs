using Microsoft.AspNetCore.Mvc;
using WebApplication.Dtos;
using WebApplication.Exceptions;
using WebApplication.Services;

namespace WebApplication.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PatientsController(IPatientsService patientsService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IEnumerable<PatientDto>>> GetPatients([FromQuery] string? search, CancellationToken cancellationToken)
    {
        var patients = await patientsService.GetPatientsAsync(search, cancellationToken);

        return Ok(patients);
    }

    [HttpPost("{pesel}/bedassignments")]
    public async Task<ActionResult<BedAssignmentDto>> AssignBed(string pesel, [FromBody] CreateBedAssignmentRequestDto request, CancellationToken cancellationToken)
    {
        try
        {
            var assignment = await patientsService.AssignBedAsync(pesel, request, cancellationToken);

            return Created($"/api/patients/{pesel}/bedassignments/{assignment.Id}", assignment);
        }
        catch (InvalidBedAssignmentRequestException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (PatientNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (WardNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (BedTypeNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (NoAvailableBedException ex)
        {
            return NotFound(new
            {
                message = ex.Message
            });
        }
    }
}
