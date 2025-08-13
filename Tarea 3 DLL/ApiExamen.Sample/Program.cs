using ApiExamen;
using System;
using System.Net.Http;


var usarStoredProcedures = true;


clsExamen servicio;

if (usarStoredProcedures)
{
 
    var connStr = @"Server=localhost\SQLEXPRESS01;Database=BdiExamen;Trusted_Connection=True;TrustServerCertificate=True;";
    servicio = new clsExamen(connStr);
}
else
{
    var http = new HttpClient { Timeout = TimeSpan.FromSeconds(30) };
    var baseUrl = "https://localhost:7071"; 
    servicio = new clsExamen(http, baseUrl); 
}

try
{
    Console.WriteLine("== AGREGAR ==");
    var ok = await servicio.AgregarExamen(1, "Parcial 1", "Programación");
    Console.WriteLine($"Agregar => {ok}");

    Console.WriteLine("== CONSULTAR ==");
    var lista = await servicio.ConsultarExamen(nombre: "Parcial");
    foreach (var e in lista)
        Console.WriteLine($"{e.Id} | {e.Nombre} | {e.Descripcion}");

    Console.WriteLine("== ELIMINAR ==");
    ok = await servicio.EliminarExamen(1);
    Console.WriteLine($"Eliminar => {ok}");
}
catch (Exception ex)
{
    Console.WriteLine("ERROR:");
    Console.WriteLine(ex);
}

Console.WriteLine("Listo. Enter para salir.");
Console.ReadLine();
