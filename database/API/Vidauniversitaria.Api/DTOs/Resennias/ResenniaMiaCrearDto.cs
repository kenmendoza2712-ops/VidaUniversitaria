using System.ComponentModel.DataAnnotations;

namespace Vidauniversitaria.Api.DTOs.Resennias;

/// <summary>Contenido que un estudiante envía al crear una reseña propia.</summary>
public sealed class ResenniaMiaCrearDto
{
    [Range(1, int.MaxValue)]
    public int IdLeccion { get; set; }

    /// <summary>Si se omite, la reseña se publica de forma anónima.</summary>
    public bool? EsAnonima { get; set; }
}
