using ApiExamen.Abstracciones;
using ApiExamen.Infra;
using ApiExamen.Models;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ApiExamen;

public sealed class clsExamen
{
    private IExamenAccessStrategy _strategy;

    public ModoAcceso Modo { get; private set; }


    public clsExamen(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString)) throw new ArgumentException("ConnectionString es requerido");
        _strategy = new StoredProcExamenStrategy(connectionString);
        Modo = ModoAcceso.StoredProcedure;
    }

 
    public clsExamen(HttpClient httpClient, string apiBaseUrl)
    {
        _strategy = new WebServiceExamenStrategy(httpClient, apiBaseUrl);
        Modo = ModoAcceso.WebService;
    }

 
    public void CambiarAModoStoredProcedure(string connectionString)
    {
        _strategy = new StoredProcExamenStrategy(connectionString);
        Modo = ModoAcceso.StoredProcedure;
    }

    public void CambiarAModoWebService(HttpClient httpClient, string apiBaseUrl)
    {
        _strategy = new WebServiceExamenStrategy(httpClient, apiBaseUrl);
        Modo = ModoAcceso.WebService;
    }

    private static void ValidarExamen(Examen e)
    {
        if (e is null) throw new ArgumentNullException(nameof(e));
        if (e.Id <= 0) throw new ArgumentOutOfRangeException(nameof(e.Id), "Id debe ser > 0");
        if (string.IsNullOrWhiteSpace(e.Nombre)) throw new ArgumentException("Nombre es requerido", nameof(e.Nombre));
        if (e.Nombre.Length > 200) throw new ArgumentException("Nombre demasiado largo (<=200)", nameof(e.Nombre));
        if (string.IsNullOrWhiteSpace(e.Descripcion)) throw new ArgumentException("Descripcion es requerida", nameof(e.Descripcion));
        if (e.Descripcion.Length > 1000) throw new ArgumentException("Descripcion demasiado larga (<=1000)", nameof(e.Descripcion));
    }

    private static void ValidarId(int id)
    {
        if (id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "Id debe ser > 0");
    }

    public Task<bool> AgregarExamen(int id, string nombre, string descripcion, CancellationToken ct = default)
    {
        var e = new Examen { Id = id, Nombre = nombre?.Trim() ?? "", Descripcion = descripcion?.Trim() ?? "" };
        ValidarExamen(e);
        return _strategy.AgregarExamen(e, ct);
    }

    public Task<bool> ActualizarExamen(int id, string nombre, string descripcion, CancellationToken ct = default)
    {
        var e = new Examen { Id = id, Nombre = nombre?.Trim() ?? "", Descripcion = descripcion?.Trim() ?? "" };
        ValidarExamen(e);
        return _strategy.ActualizarExamen(e, ct);
    }

    public Task<bool> EliminarExamen(int id, CancellationToken ct = default)
    {
        ValidarId(id);
        return _strategy.EliminarExamen(id, ct);
    }

    public Task<IReadOnlyList<Examen>> ConsultarExamen(int? id = null, string? nombre = null, string? descripcion = null, CancellationToken ct = default)
    {
        if (id is not null && id <= 0) throw new ArgumentOutOfRangeException(nameof(id), "Id debe ser > 0");
        if (nombre is { Length: > 200 }) throw new ArgumentException("Nombre demasiado largo (<=200)", nameof(nombre));
        if (descripcion is { Length: > 1000 }) throw new ArgumentException("Descripcion demasiado larga (<=1000)", nameof(descripcion));

        return _strategy.ConsultarExamen(id, nombre?.Trim(), descripcion?.Trim(), ct);
    }
}
