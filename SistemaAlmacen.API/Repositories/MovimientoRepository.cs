using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;

namespace SistemaAlmacen.API.Repositories
{
    public class MovimientoRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public MovimientoRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // LISTAR
        public List<Movimiento> Listar()
        {
            var lista = new List<Movimiento>();

            using var connection = _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_ListarMovimientos",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new Movimiento
                {
                    IdMovimiento = reader.GetInt32(
                        reader.GetOrdinal("IdMovimiento")),

                    TipoMovimiento = reader.GetString(
                        reader.GetOrdinal("TipoMovimiento")),

                    Fecha = reader.GetDateTime(
                        reader.GetOrdinal("Fecha")),

                    IdUsuario = reader.GetInt32(
                        reader.GetOrdinal("IdUsuario")),

                    Observacion = reader.IsDBNull(
                        reader.GetOrdinal("Observacion"))
                        ? null
                        : reader.GetString(
                            reader.GetOrdinal("Observacion"))
                });
            }

            return lista;
        }

        // REGISTRAR
        public void Registrar(
            string tipoMovimiento,
            int idUsuario,
            string? observacion)
        {
            using var connection =
                _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_RegistrarMovimiento",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@TipoMovimiento",
                tipoMovimiento);

            command.Parameters.AddWithValue(
                "@IdUsuario",
                idUsuario);

            command.Parameters.AddWithValue(
                "@Observacion",
                (object?)observacion ?? DBNull.Value);

            connection.Open();

            command.ExecuteNonQuery();
        }

        // ACTUALIZAR
        public void Actualizar(
            int idMovimiento,
            string tipoMovimiento,
            int idUsuario,
            string? observacion)
        {
            using var connection =
                _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_ActualizarMovimiento",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@IdMovimiento",
                idMovimiento);

            command.Parameters.AddWithValue(
                "@TipoMovimiento",
                tipoMovimiento);

            command.Parameters.AddWithValue(
                "@IdUsuario",
                idUsuario);

            command.Parameters.AddWithValue(
                "@Observacion",
                (object?)observacion ?? DBNull.Value);

            connection.Open();

            command.ExecuteNonQuery();
        }
    }
}