using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using TiendaMLG.Entities;

namespace TiendaMLG.Data
{
    public class UsuarioRepository
    {
        private readonly string _connectionString;

        public UsuarioRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public Usuario obtenerByNombreUsuario(string username)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "SELECT IdUsuario, IdCliente, NombreUsuario, PasswordHash, Rol FROM Usuarios WHERE NombreUsuario=@u";
                cmd.Parameters.AddWithValue("@u", username);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Usuario
                        {
                            IdUsuario = dr.GetInt32(dr.GetOrdinal("IdUsuario")),
                            IdCliente = dr.IsDBNull(dr.GetOrdinal("IdCliente")) ? (int?)null : dr.GetInt32(dr.GetOrdinal("IdCliente")),
                            NombreUsuario = dr.GetString(dr.GetOrdinal("NombreUsuario")),
                            PasswordHash = dr.GetString(dr.GetOrdinal("PasswordHash")),
                            Rol = dr.GetString(dr.GetOrdinal("Rol"))
                        };
                    }
                }
            }
            return null;
        }

        public int Create(Usuario u)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Usuarios (IdCliente, NombreUsuario, PasswordHash, Rol) OUTPUT INSERTED.IdUsuario VALUES (@cid, @user, @hash, @rol)";
                cmd.Parameters.AddWithValue("@cid", (object)u.IdCliente ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@user", u.NombreUsuario);
                cmd.Parameters.AddWithValue("@hash", u.PasswordHash);
                cmd.Parameters.AddWithValue("@rol", u.Rol ?? "Cliente");
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

    }
}
