using ApiExamen.Models;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace ApiExamen.Abstracciones;

public interface IExamenAccessStrategy
{
    Task<bool> AgregarExamen(Examen examen, CancellationToken ct = default);
    Task<bool> ActualizarExamen(Examen examen, CancellationToken ct = default);
    Task<bool> EliminarExamen(int id, CancellationToken ct = default);

    // Nuevo: lectura con filtros opcionales
    Task<IReadOnlyList<Examen>> ConsultarExamen(
        int? id = null, string? nombre = null, string? descripcion = null,
        CancellationToken ct = default);
}
