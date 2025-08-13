namespace WsApiexamen.Models
{
    public class Examen
    {
        public int IdExamen { get; set; }           // PK IDENTITY(1,1)
        public string? Nombre { get; set; }         // VARCHAR(255) NULL
        public string? Descripcion { get; set; }    // VARCHAR(255) NULL
    }
}
