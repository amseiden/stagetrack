using System;

namespace Stagetrack.SharedKernel.Exceptions;

public class StagetrackException : Exception
{
    public string Code { get; }

    public StagetrackException()
    {
    }

    public StagetrackException(string message) : base(message)
    {
    }

    public StagetrackException(string message, string code) : base(message)
    {
        Code = code;
    }

    public StagetrackException(string message, Exception innerException) : base(message, innerException)
    {
    }

    public StagetrackException(string message, string code, Exception innerException) : base(message, innerException)
    {
        Code = code;
    }
}

public class EntityNotFoundException : StagetrackException
{
    public EntityNotFoundException(string entityName, object id)
        : base($"Entity '{entityName}' with ID '{id}' was not found.", "ENTITY_NOT_FOUND")
    {
    }
}

public class ValidationException : StagetrackException
{
    public ValidationException(string message)
        : base(message, "VALIDATION_ERROR")
    {
    }
} 