using Microsoft.EntityFrameworkCore;
using WsApiexamen.Contracts;
using WsApiexamen.Data;
using WsApiexamen.Models;

namespace WsApiexamen.Services;

public class ExamenService : IExamenService
{
    private readonly BdiExamenContext _db;
    public ExamenService(BdiExamenContext db) => _db = db;

    public async Task<OperationResponse> AgregarExamenAsync(AgregarExamenRequest req, CancellationToken ct)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var entity = new Examen { Nombre = req.Nombre, Descripcion = req.Descripcion };
            _db.Examenes.Add(entity);
            await _db.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
            return new OperationResponse { Success = true, Message = "Registro insertado satisfactoriamente" };
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            return new OperationResponse { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<OperationResponse> ActualizarExamenAsync(ActualizarExamenRequest req, CancellationToken ct)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var entity = await _db.Examenes.FirstOrDefaultAsync(e => e.IdExamen == req.Id, ct);
            if (entity == null)
            {
                await tx.RollbackAsync(ct);
                return new OperationResponse { Success = false, Message = "No existe un registro con el Id especificado." };
            }

            entity.Nombre = req.Nombre;
            entity.Descripcion = req.Descripcion;

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
            return new OperationResponse { Success = true, Message = "Registro actualizado satisfactoriamente" };
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            return new OperationResponse { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<OperationResponse> EliminarExamenAsync(int id, CancellationToken ct)
    {
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            var entity = await _db.Examenes.FirstOrDefaultAsync(e => e.IdExamen == id, ct);
            if (entity == null)
            {
                await tx.RollbackAsync(ct);
                return new OperationResponse { Success = false, Message = "No existe un registro con el Id especificado." };
            }

            _db.Examenes.Remove(entity);
            await _db.SaveChangesAsync(ct);

            await tx.CommitAsync(ct);
            return new OperationResponse { Success = true, Message = "Registro eliminado satisfactoriamente" };
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            return new OperationResponse { Success = false, Message = $"Error: {ex.Message}" };
        }
    }

    public async Task<(bool Success, string Message, List<Examen> Data)> ConsultarExamenAsync(ConsultarExamenRequest req, CancellationToken ct)
    {
        // Requisito: “usar transaccionalidad al acceder a la BD”.
        await using var tx = await _db.Database.BeginTransactionAsync(ct);
        try
        {
            IQueryable<Examen> q = _db.Examenes.AsNoTracking();

            if (req.Id.HasValue) q = q.Where(x => x.IdExamen == req.Id.Value);

            if (!string.IsNullOrWhiteSpace(req.Nombre))
            {
                var n = req.Nombre.Trim();
                q = q.Where(x => x.Nombre != null && x.Nombre.Contains(n));
            }

            if (!string.IsNullOrWhiteSpace(req.Descripcion))
            {
                var d = req.Descripcion.Trim();
                q = q.Where(x => x.Descripcion != null && x.Descripcion.Contains(d));
            }

            var data = await q.OrderBy(x => x.IdExamen).ToListAsync(ct);

            await tx.CommitAsync(ct);
            return (true, "Consulta realizada satisfactoriamente", data);
        }
        catch (Exception ex)
        {
            await tx.RollbackAsync(ct);
            return (false, $"Error: {ex.Message}", new List<Examen>());
        }
    }
}
