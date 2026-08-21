using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;

namespace SistemaAlmacen.API.Repositories;

public class UbicacionRepository
{
    private readonly DbConnectionFactory _connectionFactory;

    public UbicacionRepository(DbConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    // LISTAR
    public List<Ubicacion> Listar()
    {
        var ubicaciones = new List<Ubicacion>();

        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "sp_ListarUbicaciones",
            connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        connection.Open();

        using var reader = command.ExecuteReader();

        while (reader.Read())
        {
            ubicaciones.Add(new Ubicacion
            {
                IdUbicacion = reader.GetInt32(
                    reader.GetOrdinal("IdUbicacion")),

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

        return ubicaciones;
    }

    // REGISTRAR
    public void Registrar(Ubicacion ubicacion)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "sp_RegistrarUbicacion",
            connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@Nombre",
            ubicacion.Nombre);

        command.Parameters.AddWithValue(
            "@Descripcion",
            ubicacion.Descripcion ?? "");

        connection.Open();

        command.ExecuteNonQuery();
    }

    // ACTUALIZAR
    public void Actualizar(Ubicacion ubicacion)
    {
        using var connection = _connectionFactory.CreateConnection();

        using var command = new SqlCommand(
            "sp_ActualizarUbicacion",
            connection);

        command.CommandType =
            System.Data.CommandType.StoredProcedure;

        command.Parameters.AddWithValue(
            "@IdUbicacion",
            ubicacion.IdUbicacion);

        command.Parameters.AddWithValue(
            "@Nombre",
            ubicacion.Nombre);

        command.Parameters.AddWithValue(
            "@Descripcion",
            ubicacion.Descripcion ?? "");

        connection.Open();

        command.ExecuteNonQuery();
    }
}