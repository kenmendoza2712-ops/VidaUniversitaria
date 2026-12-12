using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ActionConstraints;
using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace Vidauniversitaria.Api.Security;

/// <summary>
/// Asigna a cada endpoint los roles permitidos según el controlador y el método HTTP.
///
///   Roles, Usuarios, Bitacoras ........ solo Administrador (todo)
///   Estudiantes, CarreraEstudiantes ... GET: Administrador y Coordinador; resto: Administrador
///   Matriculas, Resennias ............. GET: autenticado; escribir: Administrador y Estudiante
///   Demás catálogos ................... GET: autenticado; escribir: Administrador
/// </summary>
public sealed class AutorizacionPorRolConvention : IApplicationModelConvention
{
    private static readonly HashSet<string> SoloAdministrador =
        new(StringComparer.OrdinalIgnoreCase) { "Roles", "Usuarios", "Bitacoras" };

    private static readonly HashSet<string> LecturaPersonal =
        new(StringComparer.OrdinalIgnoreCase) { "Estudiantes", "CarreraEstudiantes" };

    private static readonly HashSet<string> EscrituraEstudiante =
        new(StringComparer.OrdinalIgnoreCase) { "Matriculas", "Resennias" };

    public void Apply(ApplicationModel application)
    {
        foreach (var controller in application.Controllers)
        {
            // El AuthController declara sus propios atributos.
            if (controller.ControllerName.Equals("Auth", StringComparison.OrdinalIgnoreCase))
                continue;

            foreach (var action in controller.Actions)
            {
                var explicito = controller.Attributes.Concat(action.Attributes)
                    .Any(a => a is IAuthorizeData || a is IAllowAnonymous);
                if (explicito)
                    continue;

                foreach (var selector in action.Selectors)
                {
                    var metodos = selector.ActionConstraints
                        .OfType<HttpMethodActionConstraint>()
                        .SelectMany(c => c.HttpMethods)
                        .ToList();

                    var esLectura = metodos.Count > 0 && metodos.All(m => m is "GET" or "HEAD");
                    var roles = ObtenerRoles(controller.ControllerName, esLectura);

                    // roles == null => basta con estar autenticado
                    selector.EndpointMetadata.Add(new AuthorizeAttribute { Roles = roles });
                }
            }
        }
    }

    private static string? ObtenerRoles(string controlador, bool esLectura)
    {
        if (SoloAdministrador.Contains(controlador))
            return NombresRol.Administrador;

        if (esLectura)
            return LecturaPersonal.Contains(controlador)
                ? $"{NombresRol.Administrador},{NombresRol.Coordinador}"
                : null;

        return EscrituraEstudiante.Contains(controlador)
            ? $"{NombresRol.Administrador},{NombresRol.Estudiante}"
            : NombresRol.Administrador;
    }
}