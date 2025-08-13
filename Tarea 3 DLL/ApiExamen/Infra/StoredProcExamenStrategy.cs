using ApiExamen.Abstracciones;
using ApiExamen.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading;
using System.Threading.Tasks;

namespace ApiExamen.Infra;

public sealed class StoredProcExamenStrategy : IExamenAccessStrategy
{
    private readonly string _cs;

    public StoredProcExamenStrategy(string connectionString)
        => _cs = connectionString ?? throw new ArgumentNullException(nameof(connectionString));

    public async Task<bool> AgregarExamen(Examen examen, CancellationToken ct = default)
    {
        await using var con = new SqlConnection(_cs);
        await con.OpenAsync(ct);
        await using var tx = await con.BeginTransactionAsync(ct);
        try
        {
            await using var cmd = new SqlCommand("dbo.spAgregar", con, (SqlTransaction)tx)
            { CommandType = CommandType.StoredProcedure };

            // Descubre los parámetros reales del SP para no pasar “de más”
            SqlCommandBuilder.DeriveParameters(cmd);

            // Helpers locales
            bool Has(string name) => cmd.Parameters.Contains(name);

            // SET de los que existan (ajusta tamaños si quieres)
            if (Has("@Id")) cmd.Parameters["@Id"].Value = examen.Id;
            if (Has("@Nombre"))
            {
                cmd.Parameters["@Nombre"].SqlDbType = SqlDbType.NVarChar;
                if (cmd.Parameters["@Nombre"].Size <= 0) cmd.Parameters["@Nombre"].Size = 200;
                cmd.Parameters["@Nombre"].Value = examen.Nombre ?? string.Empty;
            }
            if (Has("@Descripcion"))
            {
                cmd.Parameters["@Descripcion"].SqlDbType = SqlDbType.NVarChar;
                cmd.Parameters["@Descripcion"].Size = -1; // NVARCHAR(MAX)
                cmd.Parameters["@Descripcion"].Value = (object?)examen.Descripcion ?? DBNull.Value;
            }

            // Parám. de control (solo si el SP los define)
            if (Has("@CodigoRetorno"))
            {
                var p = cmd.Parameters["@CodigoRetorno"];
                if (p.Direction == ParameterDirection.Input) p.Direction = ParameterDirection.InputOutput;
                p.Value = 0;
            }
            if (Has("@DescripcionRetorno"))
            {
                var p = cmd.Parameters["@DescripcionRetorno"];
                p.Direction = ParameterDirection.Output;
                if (p.Size <= 0) p.Size = 4000;
            }
            if (Has("@NuevoId"))
            {
                var p = cmd.Parameters["@NuevoId"];
                p.Direction = ParameterDirection.Output;
            }

            var rows = await cmd.ExecuteNonQueryAsync(ct);
            await tx.CommitAsync(ct);

            // Regla de éxito: si el SP tiene @CodigoRetorno, úsalo; si no, usa rows>0
            if (Has("@CodigoRetorno") && cmd.Parameters["@CodigoRetorno"].Value != DBNull.Value)
            {
                var codigo = Convert.ToInt32(cmd.Parameters["@CodigoRetorno"].Value);
                // Cambia según tu convención: 0=OK (común) o 1=OK en tu sistema
                return codigo == 0;
            }
            return rows > 0;
        }
        catch
        {
            try { await tx.RollbackAsync(ct); } catch { /* ignore */ }
            throw;
        }
    }


    public async Task<bool> ActualizarExamen(Examen examen, CancellationToken ct = default)
    {
        await using var con = new SqlConnection(_cs);
        await con.OpenAsync(ct);
        await using var tx = await con.BeginTransactionAsync(ct);
        try
        {
            await using var cmd = new SqlCommand("dbo.spActualizar", con, (SqlTransaction)tx)
            { CommandType = CommandType.StoredProcedure };

            cmd.Parameters.Add("@Id", SqlDbType.Int).Value = examen.Id;
            cmd.Parameters.Add("@Nombre", SqlDbType.NVarChar, 200).Value = examen.Nombre ?? string.Empty;
            cmd.Parameters.Add("@Descripcion", SqlDbType.NVarChar, -1).Value = (object?)examen.Descripcion ?? DBNull.Value;

            var pCodigo = cmd.Parameters.Add("@CodigoRetorno", SqlDbType.Int);
            pCodigo.Direction = ParameterDirection.InputOutput;
            pCodigo.Value = 0;

            var pDesc = cmd.Parameters.Add("@DescripcionRetorno", SqlDbType.NVarChar, 4000);
            pDesc.Direction = ParameterDirection.Output;

            await cmd.ExecuteNonQueryAsync(ct);
            await tx.CommitAsync(ct);

            var codigo = Convert.ToInt32(pCodigo.Value ?? 0);
            return codigo == 0;
        }
        catch
        {
            try { await tx.RollbackAsync(ct); } catch { }
            throw;
        }
    }

    public async Task<bool> EliminarExamen(int id, CancellationToken ct = default)
    {
        await using var con = new SqlConnection(_cs);
        await con.OpenAsync(ct);

        await using var cmd = new SqlCommand("dbo.spEliminar", con)
        { CommandType = CommandType.StoredProcedure };

        // Descubre los parámetros reales del SP
        SqlCommandBuilder.DeriveParameters(cmd);
        bool Has(string name) => cmd.Parameters.Contains(name);

        // Id: puede ser @IdExamen o @Id
        if (Has("@IdExamen")) cmd.Parameters["@IdExamen"].Value = id;
        else if (Has("@Id")) cmd.Parameters["@Id"].Value = id;

        // Parámetros de control / salida si existen
        if (Has("@CodigoRetorno"))
        {
            var p = cmd.Parameters["@CodigoRetorno"];
            if (p.Direction == ParameterDirection.Input) p.Direction = ParameterDirection.InputOutput;
            p.Value = 0;
        }
        if (Has("@DescripcionRetorno"))
        {
            var p = cmd.Parameters["@DescripcionRetorno"];
            p.Direction = ParameterDirection.Output;
            if (p.Size <= 0) p.Size = 4000;
        }

        var rows = await cmd.ExecuteNonQueryAsync(ct);

        if (Has("@CodigoRetorno") && cmd.Parameters["@CodigoRetorno"].Value != DBNull.Value)
        {
            var codigo = Convert.ToInt32(cmd.Parameters["@CodigoRetorno"].Value);
            return codigo == 0; // ajusta si tu convención es otra
        }
        return rows > 0;
    }



    public async Task<IReadOnlyList<Examen>> ConsultarExamen(
        int? id = null, string? nombre = null, string? descripcion = null, CancellationToken ct = default)
    {
        var lista = new List<Examen>();
        await using var con = new SqlConnection(_cs);
        await con.OpenAsync(ct);

        await using var cmd = new SqlCommand("dbo.spConsultar", con)
        { CommandType = CommandType.StoredProcedure };

        // Descubre los parámetros reales del SP (evita “expects parameter …” y “too many arguments”)
        SqlCommandBuilder.DeriveParameters(cmd);
        bool Has(string name) => cmd.Parameters.Contains(name);

        // Filtros de entrada (solo si existen en el SP)
        if (Has("@Id"))
        {
            var p = cmd.Parameters["@Id"];
            p.SqlDbType = SqlDbType.Int;
            p.Value = (object?)id ?? DBNull.Value;
        }
        if (Has("@Nombre"))
        {
            var p = cmd.Parameters["@Nombre"];
            p.SqlDbType = SqlDbType.NVarChar;
            if (p.Size <= 0) p.Size = 200;
            p.Value = (object?)nombre ?? DBNull.Value;
        }
        if (Has("@Descripcion"))
        {
            var p = cmd.Parameters["@Descripcion"];
            p.SqlDbType = SqlDbType.NVarChar;
            p.Size = -1; // NVARCHAR(MAX)
            p.Value = (object?)descripcion ?? DBNull.Value;
        }

        // Parámetros de control / salida (si el SP los define)
        if (Has("@CodigoRetorno"))
        {
            var p = cmd.Parameters["@CodigoRetorno"];
            if (p.Direction == ParameterDirection.Input) p.Direction = ParameterDirection.InputOutput;
            p.Value = 0;
        }
        if (Has("@DescripcionRetorno"))
        {
            var p = cmd.Parameters["@DescripcionRetorno"];
            p.Direction = ParameterDirection.Output;
            if (p.Size <= 0) p.Size = 4000;
        }

        await using (var rd = await cmd.ExecuteReaderAsync(ct))
        {
            var idxId = -1; var idxNombre = -1; var idxDesc = -1;

            // Intenta resolver columnas por nombre (ajusta si tu SP devuelve alias distintos)
            try { idxId = rd.GetOrdinal("Id"); } catch { }
            try { idxNombre = rd.GetOrdinal("Nombre"); } catch { }
            try { idxDesc = rd.GetOrdinal("Descripcion"); } catch { }

            while (await rd.ReadAsync(ct))
            {
                // Si alguna columna no existe, evita excepción
                int idVal = (idxId >= 0 && !rd.IsDBNull(idxId)) ? rd.GetInt32(idxId) : 0;
                string nombreVal = (idxNombre >= 0 && !rd.IsDBNull(idxNombre)) ? rd.GetString(idxNombre) : string.Empty;
                string descVal = (idxDesc >= 0 && !rd.IsDBNull(idxDesc)) ? rd.GetString(idxDesc) : string.Empty;

                lista.Add(new Examen { Id = idVal, Nombre = nombreVal, Descripcion = descVal });
            }
        }

        // (Opcional) Si quieres interpretar el código de retorno después de cerrar el reader:
        if (Has("@CodigoRetorno") && cmd.Parameters["@CodigoRetorno"].Value != DBNull.Value)
        {
            var codigo = Convert.ToInt32(cmd.Parameters["@CodigoRetorno"].Value);
            // Convención común: 0 = OK. Si tu SP usa otra (p.ej. 1 = OK), ajusta aquí.
            // Si quieres fallar en códigos ≠ 0, podrías lanzar una excepción o devolver lista vacía.
        }

        return lista;
    }

}
