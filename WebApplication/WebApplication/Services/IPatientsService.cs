using WebApplication.Dtos;

namespace WebApplication.Services;

public interface IPatientsService
{
    Task<IReadOnlyCollection<PatientDto>> GetPatientsAsync(string? search, CancellationToken cancellationToken = default);

    Task<BedAssignmentDto> AssignBedAsync(string pesel, CreateBedAssignmentRequestDto request, CancellationToken cancellationToken = default);
}

