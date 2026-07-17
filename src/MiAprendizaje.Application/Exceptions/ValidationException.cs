namespace MiAprendizaje.Application.Exceptions;

public class ValidationException : Exception
{
    public IReadOnlyCollection<string> Errors { get; }

    public ValidationException(IEnumerable<string> errors)
        : base("Se produjeron uno o más errores de validación.")
    {
        Errors = errors.ToList().AsReadOnly();
    }
}
