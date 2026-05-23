namespace WebApplication.Dtos;

public sealed class BedAssignmentDto
{
    public int Id { get; init; }
    public string PatientPesel { get; init; } = string.Empty;
    public int BedId { get; init; }
    public string RoomId { get; init; } = string.Empty;
    public int WardId { get; init; }
    public int BedTypeId { get; init; }
    public DateTime From { get; init; }
    public DateTime? To { get; init; }
}

