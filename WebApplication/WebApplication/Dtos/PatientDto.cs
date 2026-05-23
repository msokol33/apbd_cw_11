namespace WebApplication.Dtos;

public sealed class PatientDto
{
    public string Pesel { get; init; } = string.Empty;
    public string FirstName { get; init; } = string.Empty;
    public string LastName { get; init; } = string.Empty;
    public int Age { get; init; }
    public bool Sex { get; init; }
}

