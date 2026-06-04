using WebApplication.Dtos;
using WebApplication.Exceptions;
using WebApplication.Repositories;

namespace WebApplication.Services;

public sealed class PatientsService(IPatientsRepository patientsRepository) : IPatientsService
{
    public Task<IReadOnlyCollection<PatientDto>> GetPatientsAsync(string? search, CancellationToken cancellationToken = default)
        => patientsRepository.GetPatientsAsync(search, cancellationToken);

    public async Task<BedAssignmentDto> AssignBedAsync(
        string pesel,
        CreateBedAssignmentRequestDto request,
        CancellationToken cancellationToken = default)
    {
        ValidateAssignBedRequest(request);

        if (!await patientsRepository.PatientExistsAsync(pesel, cancellationToken))
        {
            throw new PatientNotFoundException(pesel);
        }

        if (!await patientsRepository.WardExistsAsync(request.WardId, cancellationToken))
        {
            throw new WardNotFoundException(request.WardId);
        }

        if (!await patientsRepository.BedTypeExistsAsync(request.BedTypeId, cancellationToken))
        {
            throw new BedTypeNotFoundException(request.BedTypeId);
        }

        var bed = await patientsRepository.FindAvailableBedAsync(
            request.WardId,
            request.BedTypeId,
            request.From,
            request.To,
            cancellationToken);

        if (bed is null)
        {
            throw new NoAvailableBedException("Brak dostępnego łóżka dla podanych kryteriów i zakresu dat.");
        }

        var assignment = await patientsRepository.CreateBedAssignmentAsync(
            pesel,
            bed.BedId,
            request.From,
            request.To,
            cancellationToken);

        return new BedAssignmentDto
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
    }

    private static void ValidateAssignBedRequest(CreateBedAssignmentRequestDto request)
    {
        if (request.WardId <= 0)
        {
            throw new InvalidBedAssignmentRequestException("Pole wardId musi być dodatnią liczbą całkowitą.");
        }

        if (request.BedTypeId <= 0)
        {
            throw new InvalidBedAssignmentRequestException("Pole bedTypeId musi być dodatnią liczbą całkowitą.");
        }

        if (request.From == default)
        {
            throw new InvalidBedAssignmentRequestException("Pole from jest wymagane.");
        }

        if (request.To.HasValue && request.To.Value <= request.From)
        {
            throw new InvalidBedAssignmentRequestException("Pole to musi być późniejsze niż from.");
        }
    }
}

