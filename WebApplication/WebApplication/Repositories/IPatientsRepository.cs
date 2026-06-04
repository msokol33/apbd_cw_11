using WebApplication.Dtos;

namespace WebApplication.Repositories;

public interface IPatientsRepository
{
    Task<IReadOnlyCollection<PatientDto>> GetPatientsAsync(string? search, CancellationToken cancellationToken = default);
    Task<bool> PatientExistsAsync(string pesel, CancellationToken cancellationToken = default);
    Task<bool> WardExistsAsync(int wardId, CancellationToken cancellationToken = default);
    Task<bool> BedTypeExistsAsync(int bedTypeId, CancellationToken cancellationToken = default);
    Task<AvailableBedForAssignment?> FindAvailableBedAsync(int wardId, int bedTypeId, DateTime from, DateTime? to, CancellationToken cancellationToken = default);
    Task<CreatedBedAssignmentData> CreateBedAssignmentAsync(string patientPesel, int bedId, DateTime from, DateTime? to, CancellationToken cancellationToken = default);
}

public record AvailableBedForAssignment(int BedId, string RoomId, int WardId, int BedTypeId);
public record CreatedBedAssignmentData(int Id, string PatientPesel, int BedId, DateTime From, DateTime? To);

