namespace WebApplication.Exceptions;

public class InvalidBedAssignmentRequestException : Exception
{
	public InvalidBedAssignmentRequestException(string message) : base(message)
	{}
}

