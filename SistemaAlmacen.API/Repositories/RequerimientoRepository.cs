using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;
using System.Data;

namespace SistemaAlmacen.API.Repositories;

public class RequerimientoRepository(DbConnectionFactory connectionFactory)
{
    public async Task<List<Requerimiento>> ListarAsync()
    {
        var resultado = new List<Requerimiento>();
        using var conexion = connectionFactory.CreateConnection();
        using var comando = new SqlCommand("sp_ListarRequerimientos", conexion) { CommandType = CommandType.StoredProcedure };
        await conexion.OpenAsync(); using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync()) resultado.Add(new Requerimiento { IdRequerimiento = lector.GetInt32(0), Fecha = lector.GetDateTime(1), IdUsuario = lector.GetInt32(2), Estado = lector.GetString(3), Observacion = lector.IsDBNull(4) ? null : lector.GetString(4) });
        return resultado;
    }
    public Task RegistrarAsync(Requerimiento item) => EjecutarAsync("sp_RegistrarRequerimiento", c => { c.Parameters.AddWithValue("@IdUsuario", item.IdUsuario); c.Parameters.AddWithValue("@Observacion", (object?)item.Observacion ?? DBNull.Value); });
    public Task ActualizarAsync(Requerimiento item) => EjecutarAsync("sp_ActualizarRequerimiento", c => { c.Parameters.AddWithValue("@IdRequerimiento", item.IdRequerimiento); c.Parameters.AddWithValue("@Estado", item.Estado); c.Parameters.AddWithValue("@Observacion", (object?)item.Observacion ?? DBNull.Value); });
    private async Task EjecutarAsync(string procedimiento, Action<SqlCommand> parametros) { using var c = connectionFactory.CreateConnection(); using var cmd = new SqlCommand(procedimiento, c) { CommandType = CommandType.StoredProcedure }; parametros(cmd); await c.OpenAsync(); await cmd.ExecuteNonQueryAsync(); }
}
