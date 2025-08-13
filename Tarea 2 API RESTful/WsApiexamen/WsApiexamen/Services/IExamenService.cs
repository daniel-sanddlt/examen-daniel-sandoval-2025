using WsApiexamen.Contracts;
using WsApiexamen.Models;

namespace WsApiexamen.Services;

public interface IExamenService
{
    Task<OperationResponse> AgregarExamenAsync(AgregarExamenRequest req, CancellationToken ct);
    Task<OperationResponse> ActualizarExamenAsync(ActualizarExamenRequest req, CancellationToken ct);
    Task<OperationResponse> EliminarExamenAsync(int id, CancellationToken ct);
    Task<(bool Success, string Message, List<Examen> Data)> ConsultarExamenAsync(ConsultarExamenRequest req, CancellationToken ct);
}
