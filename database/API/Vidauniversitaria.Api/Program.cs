using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using NSwag.AspNetCore;
using System.Text;

using Vidauniversitaria.Api.Data;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.Security;
using Vidauniversitaria.Api.Services.Auth;
using Vidauniversitaria.Api.Services.Bitacoras;
using Vidauniversitaria.Api.Services.CarreraCursos;
using Vidauniversitaria.Api.Services.CarreraEstudiantes;
using Vidauniversitaria.Api.Services.Carreras;
using Vidauniversitaria.Api.Services.Cursos;
using Vidauniversitaria.Api.Services.Estudiantes;
using Vidauniversitaria.Api.Services.Evaluaciones;
using Vidauniversitaria.Api.Services.Lecciones;
using Vidauniversitaria.Api.Services.Matriculas;
using Vidauniversitaria.Api.Services.Planes;
using Vidauniversitaria.Api.Services.Profesores;
using Vidauniversitaria.Api.Services.Reportes;
using Vidauniversitaria.Api.Services.Resennias;
using Vidauniversitaria.Api.Services.Roles;
using Vidauniversitaria.Api.Services.SedeCarreras;
using Vidauniversitaria.Api.Services.Sedes;
using Vidauniversitaria.Api.Services.Suscripciones;
using Vidauniversitaria.Api.Services.Universidades;
using Vidauniversitaria.Api.Services.UniversidadProfesores;
using Vidauniversitaria.Api.Services.Usuarios;


var builder = WebApplication.CreateBuilder(args);

// Paso 4b: controladores con convención de roles y OpenAPI con botón Bearer.
builder.Services.AddControllers(o => o.Conventions.Add(new AutorizacionPorRolConvention()));


builder.Services.AddOpenApi(o => o.AddDocumentTransformer<BearerOpenApiTransformer>());

// Convierte errores SQL de negocio conocidos en respuestas HTTP coherentes.
builder.Services.AddExceptionHandler<SqlExceptionHandler>();
builder.Services.AddProblemDetails();


// Obtiene la conexión VidaU desde la configuración o los Secretos de usuario.
var connectionString = builder.Configuration.GetConnectionString("VidaU");

if (string.IsNullOrWhiteSpace(connectionString))
{
    throw new InvalidOperationException(
        "No se encontró ConnectionStrings:VidaU. Revisa los Secretos de usuario.");
}

// Registra el contexto para que EF Core pueda conectarse a SQL Server.
builder.Services.AddDbContext<VidaUniversitariaScaffoldContext>(options =>
    options.UseSqlServer(connectionString));

// Crea una instancia del servicio por cada solicitud HTTP.
builder.Services.AddScoped<IUniversidadService, UniversidadService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<ICarreraService, CarreraService>();
builder.Services.AddScoped<ICursoService, CursoService>();
builder.Services.AddScoped<IProfesorService, ProfesorService>();
builder.Services.AddScoped<IReporteService, ReporteService>();
builder.Services.AddScoped<ISedeService, SedeService>();
builder.Services.AddScoped<ISuscripcionService, SuscripcionService>();
builder.Services.AddScoped<ILeccionService, LeccionService>();
builder.Services.AddScoped<IEstudianteService, EstudianteService>();
builder.Services.AddScoped<IMatriculaService, MatriculaService>();
builder.Services.AddScoped<IResenniaService, ResenniaService>();
builder.Services.AddScoped<IEvaluacionService, EvaluacionService>();
builder.Services.AddScoped<IUniversidadProfesorService, UniversidadProfesorService>();
builder.Services.AddScoped<ISedeCarreraService, SedeCarreraService>();
builder.Services.AddScoped<ICarreraCursoService, CarreraCursoService>();
builder.Services.AddScoped<ICarreraEstudianteService, CarreraEstudianteService>();
builder.Services.AddScoped<IBitacoraService, BitacoraService>();
builder.Services.AddScoped<IRolService, RolService>();
builder.Services.AddScoped<IUsuarioService, UsuarioService>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Paso 4c: JWT y políticas de autorización antes de builder.Build().
builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection(JwtOptions.Seccion));
var jwt = builder.Configuration.GetSection(JwtOptions.Seccion).Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwt.Key) || jwt.Key.Length < 32)
    throw new InvalidOperationException("Jwt:Key no está configurada o tiene menos de 32 caracteres (user-secrets).");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(o =>
    {
        o.MapInboundClaims = false; // conserva los nombres cortos: sub, role, email...
        o.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key)),
            ValidateLifetime = true,        // rechaza tokens vencidos
            ClockSkew = TimeSpan.Zero,      // sin margen de gracia
            NameClaimType = "name",
            RoleClaimType = "role"          // de aquí sale el rol para [Authorize(Roles=...)]
        };
    });

builder.Services.AddAuthorizationBuilder()
    // Todo endpoint exige token salvo que tenga [AllowAnonymous] (login y registro).
    .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

builder.Services.AddScoped<ITokenService, TokenService>();
var app = builder.Build();

// Paso 4d: middleware en orden.

// Centraliza el manejo de errores esperados de los procedimientos almacenados.
app.UseExceptionHandler();

// En desarrollo se publica el documento OpenAPI.

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUi(o => o.DocumentPath = "/openapi/v1.json");
}

app.UseHttpsRedirection();
app.UseAuthentication();   // 1º: lee y valida el token
app.UseAuthorization();    // 2º: aplica roles
app.MapControllers();

app.Run();
