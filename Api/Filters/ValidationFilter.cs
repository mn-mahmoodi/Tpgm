using Core.Exceptions;
using FluentValidation;
using Microsoft.AspNetCore.Mvc.Filters;
using ValidationException = Core.Exceptions.ValidationException;

namespace Api.Filters;

/// <summary>برای هر آرگومان اکشن که IValidator دارد، اعتبارسنجی می‌کند و در صورت خطا ValidationException (400) می‌اندازد.</summary>
public sealed class ValidationFilter : IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext ctx, ActionExecutionDelegate next)
    {
        foreach (var arg in ctx.ActionArguments.Values.Where(a => a != null))
        {
            var vt = typeof(IValidator<>).MakeGenericType(arg!.GetType());
            if (ctx.HttpContext.RequestServices.GetService(vt) is not IValidator validator) continue;
            var result = await validator.ValidateAsync(new ValidationContext<object>(arg));
            if (!result.IsValid) throw new ValidationException(result.ToDictionary());
        }
        await next();
    }
}
