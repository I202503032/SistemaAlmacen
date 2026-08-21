using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;

namespace SistemaAlmacen.API.Repositories
{
    public class DetalleRequerimientoRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public DetalleRequerimientoRepository(
            DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // LISTAR
        public List<DetalleRequerimiento> Listar()
        {
            var lista = new List<DetalleRequerimiento>();

            using var connection =
                _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_ListarDetalleRequerimientos",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                lista.Add(new DetalleRequerimiento
                {
                    IdDetalleReq = reader.GetInt32(
                        reader.GetOrdinal("IdDetalleReq")),

                    IdRequerimiento = reader.GetInt32(
                        reader.GetOrdinal("IdRequerimiento")),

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
            int idRequerimiento,
            int idBien,
            int cantidad)
        {
            using var connection =
                _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_RegistrarDetalleRequerimiento",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@IdRequerimiento",
                idRequerimiento);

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
            int idDetalleReq,
            int idRequerimiento,
            int idBien,
            int cantidad)
        {
            using var connection =
                _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_ActualizarDetalleRequerimiento",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue(
                "@IdDetalleReq",
                idDetalleReq);

            command.Parameters.AddWithValue(
                "@IdRequerimiento",
                idRequerimiento);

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