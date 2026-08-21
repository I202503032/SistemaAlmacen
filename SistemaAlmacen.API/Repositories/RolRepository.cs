using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;
using System.Data;

namespace SistemaAlmacen.API.Repositories;

public class RolRepository(DbConnectionFactory connectionFactory)
{
    public async Task<List<Rol>> ListarAsync()
    {
        var resultado = new List<Rol>();
        using var conexion = connectionFactory.CreateConnection();
        using var comando = new SqlCommand("sp_ListarRoles", conexion) { CommandType = CommandType.StoredProcedure };
        await conexion.OpenAsync();
        using var lector = await comando.ExecuteReaderAsync();
        while (await lector.ReadAsync())
            resultado.Add(new Rol { IdRol = lector.GetInt32(0), Nombre = lector.GetString(1), Descripcion = lector.IsDBNull(2) ? null : lector.GetString(2), Estado = lector.GetBoolean(3) });
        return resultado;
    }

    public Task RegistrarAsync(Rol rol) => EjecutarAsync("sp_RegistrarRol", cmd => { cmd.Parameters.AddWithValue("@Nombre", rol.Nombre); cmd.Parameters.AddWithValue("@Descripcion", (object?)rol.Descripcion ?? DBNull.Value); });
    public Task ActualizarAsync(Rol rol) => EjecutarAsync("sp_ActualizarRol", cmd => { cmd.Parameters.AddWithValue("@IdRol", rol.IdRol); cmd.Parameters.AddWithValue("@Nombre", rol.Nombre); cmd.Parameters.AddWithValue("@Descripcion", (object?)rol.Descripcion ?? DBNull.Value); cmd.Parameters.AddWithValue("@Estado", rol.Estado); });

    private async Task EjecutarAsync(string procedimiento, Action<SqlCommand> parametros)
    {
        using var conexion = connectionFactory.CreateConnection();
        using var comando = new SqlCommand(procedimiento, conexion) { CommandType = CommandType.StoredProcedure };
        parametros(comando); await conexion.OpenAsync(); await comando.ExecuteNonQueryAsync();
    }
}
