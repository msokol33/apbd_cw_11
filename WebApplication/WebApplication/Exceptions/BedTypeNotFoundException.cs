namespace WebApplication.Exceptions;

public class BedTypeNotFoundException : Exception
{
    public BedTypeNotFoundException(int bedTypeId) : base($"Nie znaleziono typu łóżka o ID {bedTypeId}.")
    {}
}

