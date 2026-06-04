namespace WebApplication.Exceptions;

public class PatientNotFoundException : Exception
{
    public PatientNotFoundException(string pesel) : base($"Nie znaleziono pacjenta o PESEL {pesel}.")
    {}
}

