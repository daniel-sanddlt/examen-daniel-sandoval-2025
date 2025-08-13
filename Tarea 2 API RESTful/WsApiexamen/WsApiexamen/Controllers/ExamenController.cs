using Microsoft.AspNetCore.Mvc;
using WsApiexamen.Contracts;
using WsApiexamen.Services;

namespace WsApiexamen.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ExamenController : ControllerBase
{
    private readonly IExamenService _svc;
    public ExamenController(IExamenService svc) => _svc = svc;

    [HttpPost("AgregarExamen")]
    public async Task<ActionResult<OperationResponse>> Agregar([FromBody] AgregarExamenRequest req, CancellationToken ct)
        => Ok(await _svc.AgregarExamenAsync(req, ct));

    [HttpPut("ActualizarExamen")]
    public async Task<ActionResult<OperationResponse>> Actualizar([FromBody] ActualizarExamenRequest req, CancellationToken ct)
        => Ok(await _svc.ActualizarExamenAsync(req, ct));

    [HttpDelete("EliminarExamen/{id:int}")]
    public async Task<ActionResult<OperationResponse>> Eliminar([FromRoute] int id, CancellationToken ct)
        => Ok(await _svc.EliminarExamenAsync(id, ct));

    [HttpPost("ConsultarExamen")]
    public async Task<ActionResult<object>> Consultar([FromBody] ConsultarExamenRequest req, CancellationToken ct)
    {
        var (success, message, data) = await _svc.ConsultarExamenAsync(req, ct);
        return Ok(new { success, message, data });
    }
}
