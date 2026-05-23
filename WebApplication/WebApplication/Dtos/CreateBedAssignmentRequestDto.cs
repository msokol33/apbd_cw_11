namespace WebApplication.Dtos;

public sealed class CreateBedAssignmentRequestDto
{
    public int WardId { get; init; }
    public int BedTypeId { get; init; }
    public DateTime From { get; init; }
    public DateTime? To { get; init; }
}

