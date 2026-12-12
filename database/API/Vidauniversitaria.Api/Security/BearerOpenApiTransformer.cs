using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace Vidauniversitaria.Api.Security;

/// <summary>
/// Agrega el esquema "Bearer" al documento OpenAPI para poder pegar el token en Swagger.
/// </summary>
public sealed class BearerOpenApiTransformer : IOpenApiDocumentTransformer
{
    public Task TransformAsync(
        OpenApiDocument document,
        OpenApiDocumentTransformerContext context,
        CancellationToken cancellationToken)
    {
        document.Components ??= new OpenApiComponents();
        document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme>
        {
            ["Bearer"] = new OpenApiSecurityScheme
            {
                Type = SecuritySchemeType.Http,
                Scheme = "bearer",
                BearerFormat = "JWT",
                Description = "Pegue SOLO el token (sin la palabra Bearer)."
            }
        };

        document.Security = new List<OpenApiSecurityRequirement>
        {
            new() { [new OpenApiSecuritySchemeReference("Bearer", document)] = new List<string>() }
        };

        return Task.CompletedTask;
    }
}