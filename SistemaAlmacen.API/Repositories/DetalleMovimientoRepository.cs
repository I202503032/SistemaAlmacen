using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;

namespace SistemaAlmacen.API.Repositories
{
    public class DetalleMovimientoRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public DetalleMovimientoRepository(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // LISTAR
        public List<DetalleMovimiento> Listar()
        {
            var lista = new List<DetalleMovimiento>();

            using var connection =
                _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_ListarDetalleMovimientos",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new DetalleMovimiento
                {
                    IdDetalle = reader.GetInt32(
                        reader.GetOrdinal("IdDetalle")),

                    IdMovimiento = reader.GetInt32(
                        reader.GetOrdinal("IdMovimiento")),

                    IdBien = reader.GetInt32(
                        reader.GetOrdinal("IdBien")),

                    Cantidad = reader.GetInt32(
                        reader.GetOrdinal("Cantidad"))
                });
            }

            return lista;
        }

        // REGISTRAR
        public void Registrar(
            int idMovimiento,
            int idBien,
            int cantidad)
        {
            using var connection =
                _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_RegistrarDetalleMovimiento",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@IdMovimiento",
                idMovimiento);

            command.Parameters.AddWithValue(
                "@IdBien",
                idBien);

            command.Parameters.AddWithValue(
                "@Cantidad",
                cantidad);

            connection.Open();

            command.ExecuteNonQuery();
        }

        // ACTUALIZAR
        public void Actualizar(
            int idDetalle,
            int idMovimiento,
            int idBien,
            int cantidad)
        {
            using var connection =
                _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_ActualizarDetalleMovimiento",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@IdDetalle",
                idDetalle);

            command.Parameters.AddWithValue(
                "@IdMovimiento",
                idMovimiento);

            command.Parameters.AddWithValue(
                "@IdBien",
                idBien);

            command.Parameters.AddWithValue(
                "@Cantidad",
                cantidad);

            connection.Open();

            command.ExecuteNonQuery();
        }
    }
}