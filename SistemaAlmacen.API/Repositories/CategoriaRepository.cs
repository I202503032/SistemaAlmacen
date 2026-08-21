using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;

namespace SistemaAlmacen.API.Repositories;
public class CategoriaRepository
{
    private readonly DbConnectionFactory _connectionFactory;
    public CategoriaRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }
    // LISTAR
    public async Task<List<Categoria>> ListarAsync()
    {
        var categorias = new List<Categoria>();
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "sp_ListarCategorias",
            connection);
        command.CommandType =
            System.Data.CommandType.StoredProcedure;
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            categorias.Add(new Categoria
            {
                IdCategoria = reader.GetInt32(
                    reader.GetOrdinal("IdCategoria")),
                Nombre = reader.GetString(
                    reader.GetOrdinal("Nombre")),
                Descripcion = reader.IsDBNull(
                    reader.GetOrdinal("Descripcion"))
                    ? null
                    : reader.GetString(
                        reader.GetOrdinal("Descripcion")),
                Estado = reader.GetBoolean(
                    reader.GetOrdinal("Estado"))
            });
        }
        return categorias;
    }
    // REGISTRAR
    public async Task RegistrarAsync(
        string nombre,
        string descripcion)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "sp_RegistrarCategoria",
            connection);
        command.CommandType =
            System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue(
            "@Nombre", nombre);
        command.Parameters.AddWithValue(
            "@Descripcion", descripcion);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }
    // ACTUALIZAR
    public async Task ActualizarAsync(
        int idCategoria,
        string nombre,
        string descripcion)
    {
        using var connection = _connectionFactory.CreateConnection();
        using var command = new SqlCommand(
            "sp_ActualizarCategoria",
            connection);
        command.CommandType =
            System.Data.CommandType.StoredProcedure;
        command.Parameters.AddWithValue(
            "@IdCategoria", idCategoria);
        command.Parameters.AddWithValue(
            "@Nombre", nombre);
        command.Parameters.AddWithValue(
            "@Descripcion", descripcion);
        await connection.OpenAsync();
        await command.ExecuteNonQueryAsync();
    }
}