namespace WebApplication.Exceptions;

public class WardNotFoundException : Exception
{
    public WardNotFoundException(int wardId) : base($"Nie znaleziono oddziału o ID {wardId}.")
    {}
}

