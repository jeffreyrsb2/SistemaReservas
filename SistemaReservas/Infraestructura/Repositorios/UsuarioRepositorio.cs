using Microsoft.Data.SqlClient;
using SistemaReservas.Core.Entidades;
using SistemaReservas.Core.Interfaces;
using System.Data;

namespace SistemaReservas.Infraestructura.Repositorios
{
    public class UsuarioRepositorio : IUsuarioRepositorio
    {
        private readonly string? _cadenaConexion;

        public UsuarioRepositorio(IConfiguration configuration)
        {
            _cadenaConexion = configuration.GetConnectionString("CadenaSQL");
        }

        public Usuario? ValidarUsuario(string email, string clave)
        {
            Usuario? usuario = null;

            try
            {
                using (var conexion = new SqlConnection(_cadenaConexion))
                {
                    conexion.Open();
                    var comando = new SqlCommand("usp_Usuario_Validar", conexion)
                    {
                        CommandType = CommandType.StoredProcedure
                    };

                    comando.Parameters.AddWithValue("@Email", email);
                    comando.Parameters.AddWithValue("@Clave", clave);

                    using (var reader = comando.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            usuario = new Usuario
                            {
                                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                                NombreUsuario = reader["NombreUsuario"].ToString(),
                                Email = reader["Email"].ToString()
                            };
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                usuario = null;
            }

            return usuario;
        }
    }
}
