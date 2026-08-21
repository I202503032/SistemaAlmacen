using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;

namespace SistemaAlmacen.API.Repositories;

public class BienRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public BienRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // LISTAR
    public async Task<List<Bien>> ListarAsync()
    {
        var bienes = new List<Bien>();

        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "sp_ListarBienes",
            connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        await connection.OpenAsync();

        using var reader = await command.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            bienes.Add(new Bien
            {
                IdBien = reader.GetInt32(
                    reader.GetOrdinal("IdBien")),

                Codigo = reader.GetString(
                    reader.GetOrdinal("Codigo")),

                Nombre = reader.GetString(
                    reader.GetOrdinal("Nombre")),

                Descripcion = reader.IsDBNull(
                    reader.GetOrdinal("Descripcion"))
                    ? null
                    : reader.GetString(
                        reader.GetOrdinal("Descripcion")),

                Marca = reader.IsDBNull(
                    reader.GetOrdinal("Marca"))
                    ? null
                    : reader.GetString(
                        reader.GetOrdinal("Marca")),

                Modelo = reader.IsDBNull(
                    reader.GetOrdinal("Modelo"))
                    ? null
                    : reader.GetString(
                        reader.GetOrdinal("Modelo")),

                IdCategoria = reader.GetInt32(
                    reader.GetOrdinal("IdCategoria")),

                IdUbicacion = reader.GetInt32(
                    reader.GetOrdinal("IdUbicacion")),

                Stock = reader.GetInt32(
                    reader.GetOrdinal("Stock")),

                Estado = reader.GetString(
                    reader.GetOrdinal("Estado"))
            });
        }

        return bienes;
    }

    // REGISTRAR
    public async Task RegistrarAsync(
        string codigo,
        string nombre,
        string? descripcion,
        string? marca,
        string? modelo,
        int idCategoria,
        int idUbicacion,
        int stock,
        string estado)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "sp_RegistrarBien",
            connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Codigo", codigo);

        command.Parameters.AddWithValue(
            "@Nombre", nombre);

        command.Parameters.AddWithValue(
            "@Descripcion",
            (object?)descripcion ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "@Marca",
            (object?)marca ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "@Modelo",
            (object?)modelo ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "@IdCategoria", idCategoria);

        command.Parameters.AddWithValue(
            "@IdUbicacion", idUbicacion);

        command.Parameters.AddWithValue(
            "@Stock", stock);

        command.Parameters.AddWithValue(
            "@Estado", estado);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();
    }

    // ACTUALIZAR
    public async Task ActualizarAsync(
        int idBien,
        string codigo,
        string nombre,
        string? descripcion,
        string? marca,
        string? modelo,
        int idCategoria,
        int idUbicacion,
        int stock,
        string estado)
    {
        using var connection =
            _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "sp_ActualizarBien",
            connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@IdBien", idBien);

        command.Parameters.AddWithValue(
            "@Codigo", codigo);

        command.Parameters.AddWithValue(
            "@Nombre", nombre);

        command.Parameters.AddWithValue(
            "@Descripcion",
            (object?)descripcion ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "@Marca",
            (object?)marca ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "@Modelo",
            (object?)modelo ?? DBNull.Value);

        command.Parameters.AddWithValue(
            "@IdCategoria", idCategoria);

        command.Parameters.AddWithValue(
            "@IdUbicacion", idUbicacion);

        command.Parameters.AddWithValue(
            "@Stock", stock);

        command.Parameters.AddWithValue(
            "@Estado", estado);

        await connection.OpenAsync();

        await command.ExecuteNonQueryAsync();
    }
}