using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Vidauniversitaria.Api.Services.Auth;

namespace Vidauniversitaria.Api.Controllers.Auth;

/// <summary>
/// Convierte AuthException en una respuesta ProblemDetails con el código HTTP correspondiente.
/// Se aplica solo al AuthController, por lo que no hace falta registrarlo en Program.cs.
/// </summary>
[AttributeUsage(AttributeTargets.Class)]
public sealed class AuthExceptionFilterAttribute : ExceptionFilterAttribute
{
    public override void OnException(ExceptionContext context)
    {
        if (context.Exception is not AuthException error)
        {
            return;
        }

        var problema = new ProblemDetails
        {
            Status = error.StatusCode,
            Title = error.Titulo,
            Detail = error.Message,
            Instance = context.HttpContext.Request.Path
        };

        context.Result = new ObjectResult(problema) { StatusCode = error.StatusCode };
        context.ExceptionHandled = true;
    }
}
