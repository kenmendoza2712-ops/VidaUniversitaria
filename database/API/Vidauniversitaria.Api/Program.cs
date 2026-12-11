using Microsoft.EntityFrameworkCore;
using NSwag.AspNetCore;
using Vidauniversitaria.Api.Data;
using Vidauniversitaria.Api.Data.Scaffold;
using Vidauniversitaria.Api.Services.Carreras;
using Vidauniversitaria.Api.Services.Cursos;
using Vidauniversitaria.Api.Services.Planes;
using Vidauniversitaria.Api.Services.Profesores;
using Vidauniversitaria.Api.Services.Sedes;
using Vidauniversitaria.Api.Services.Universidades;
using Vidauniversitaria.Api.Services.Suscripciones;
using Vidauniversitaria.Api.Services.Lecciones;
using Vidauniversitaria.Api.Services.Estudiantes;
using Vidauniversitaria.Api.Services.Matriculas;
using Vidauniversitaria.Api.Services.Resennias;
using Vidauniversitaria.Api.Services.Evaluaciones;
using Vidauniversitaria.Api.Services.UniversidadProfesores;
using Vidauniversitaria.Api.Services.SedeCarreras;
using Vidauniversitaria.Api.Services.CarreraCursos;
using Vidauniversitaria.Api.Services.CarreraEstudiantes;
using Vidauniversitaria.Api.Services.Bitacoras;
using Vidauniversitaria.Api.Services.Roles;
using Vidauniversitaria.Api.Services.Usuarios;



var builder = WebApplication.CreateBuilder(args);

// Habilita los controladores HTTP.
builder.Services.AddControllers();

// Convierte el error SQL de registro inexistente (50002) en una respuesta HTTP 404.
builder.Services.AddExceptionHandler<SqlExceptionHandler>();
builder.Services.AddProblemDetails();

// Genera el documento OpenAPI; más adelante añadiremos la interfaz visual Swagger.
builder.Services.AddOpenApi();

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


var app = builder.Build();

// Centraliza el manejo de errores esperados de los procedimientos almacenados.
app.UseExceptionHandler();

// En desarrollo se publica el documento OpenAPI.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUi(options =>
    {
        options.DocumentPath = "/openapi/v1.json";
    });
}

app.UseHttpsRedirection();

// Los controladores que creemos se conectarán aquí.
app.MapControllers();

app.Run();
