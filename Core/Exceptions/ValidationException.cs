using Core.Specifications;

namespace Core.Exceptions;

public class ValidationException : AppException
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException(IDictionary<string, string[]> errors)
        : base(ApiResultStatusCode.BadRequest,
               string.Join(" | ", errors.SelectMany(e => e.Value)),
               System.Net.HttpStatusCode.BadRequest, errors)
        => Errors = errors;
}
