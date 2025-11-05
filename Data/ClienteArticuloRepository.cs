using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using TiendaMLG.Entities;

namespace TiendaMLG.Data
{
    public class ClienteArticuloRepository
    {
        private readonly string _connectionString;

        public ClienteArticuloRepository(string connectionString)
        {
            _connectionString = connectionString;
        }
        public int Agregar(ClienteArticulo item)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO ClienteArticulo (IdCliente, IdArticulo, Fecha) OUTPUT INSERTED.IdCompra VALUES(@c,@a,GETDATE())";
                cmd.Parameters.AddWithValue("@c", item.IdCliente);
                cmd.Parameters.AddWithValue("@a", item.IdArticulo);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public List<ClienteArticulo> obtenerByCliente(int idCliente)
        {
            var list = new List<ClienteArticulo>();
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "SELECT IdCompra, IdCliente, IdArticulo, Fecha FROM ClienteArticulo WHERE IdCliente = @c";
                cmd.Parameters.AddWithValue("@c", idCliente);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new ClienteArticulo
                        {
                            IdCompra = dr.GetInt32(dr.GetOrdinal("IdCompra")),
                            IdCliente = dr.GetInt32(dr.GetOrdinal("IdCliente")),
                            IdArticulo = dr.GetInt32(dr.GetOrdinal("IdArticulo")),
                            Fecha = dr.GetDateTime(dr.GetOrdinal("Fecha"))
                        });
                    }
                }
            }
            return list;
        }

        public void Eliminar(int idCompra)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM ClienteArticulo WHERE IdCompra=@id";
                cmd.Parameters.AddWithValue("@id", idCompra);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
