namespace WsApiexamen.Contracts;

public class AgregarExamenRequest
{
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
}

public class ActualizarExamenRequest
{
    public int Id { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
}

public class ConsultarExamenRequest
{
    public int? Id { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
}
