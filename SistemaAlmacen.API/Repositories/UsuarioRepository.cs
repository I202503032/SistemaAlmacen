using Microsoft.Data.SqlClient;
using SistemaAlmacen.API.Data;
using SistemaAlmacen.API.Models;

namespace SistemaAlmacen.API.Repositories
{
    public class UsuarioRepository
    {
        private readonly DbConnectionFactory _connectionFactory;

        public UsuarioRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // LISTAR
        public List<Usuario> Listar()
        {
            var usuarios = new List<Usuario>();

            using var connection = _connectionFactory.CreateConnection();
            using var command = new SqlCommand(
                "sp_ListarUsuarios",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            connection.Open();

            using var reader = command.ExecuteReader();

            while (reader.Read())
            {
                usuarios.Add(new Usuario
                {
                    IdUsuario = reader.GetInt32(
                        reader.GetOrdinal("IdUsuario")),

                    Nombre = reader.GetString(
                        reader.GetOrdinal("Nombre")),

                    Apellido = reader.GetString(
                        reader.GetOrdinal("Apellido")),

                    UsuarioNombre = reader.GetString(
                        reader.GetOrdinal("Usuario")),

                    Password = reader.GetString(
                        reader.GetOrdinal("Password")),

                    IdRol = reader.GetInt32(
                        reader.GetOrdinal("IdRol")),

                    FechaRegistro = reader.GetDateTime(
                        reader.GetOrdinal("FechaRegistro")),

                    Estado = reader.GetBoolean(
                        reader.GetOrdinal("Estado"))
                });
            }

            return usuarios;
        }

        // REGISTRAR
        public void Registrar(
            string nombre,
            string apellido,
            string usuario,
            string password,
            int idRol)
        {
            using var connection = _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_RegistrarUsuario",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@Nombre", nombre);
            command.Parameters.AddWithValue("@Apellido", apellido);
            command.Parameters.AddWithValue("@Usuario", usuario);
            command.Parameters.AddWithValue("@Password", password);
            command.Parameters.AddWithValue("@IdRol", idRol);

            connection.Open();

            command.ExecuteNonQuery();
        }

        // ACTUALIZAR
        public void Actualizar(
            int idUsuario,
            string nombre,
            string apellido,
            string usuario,
            string password,
            int idRol,
            bool estado)
        {
            using var connection = _connectionFactory.CreateConnection();

            using var command = new SqlCommand(
                "sp_ActualizarUsuario",
                connection);

            command.CommandType =
                System.Data.CommandType.StoredProcedure;

            command.Parameters.AddWithValue("@IdUsuario", idUsuario);
            command.Parameters.AddWithValue("@Nombre", nombre);
            command.Parameters.AddWithValue("@Apellido", apellido);
            command.Parameters.AddWithValue("@Usuario", usuario);
            command.Parameters.AddWithValue("@Password", password);
            command.Parameters.AddWithValue("@IdRol", idRol);
            command.Parameters.AddWithValue("@Estado", estado);

            connection.Open();

            command.ExecuteNonQuery();
        }
    }
}