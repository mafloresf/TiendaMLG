using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaMLG.Entities;
using Microsoft.Data.SqlClient;

namespace TiendaMLG.Data
{
    public class TiendaRepository
    {
        private readonly string _connectionString;
        public TiendaRepository(string connectionString) {
            _connectionString = connectionString;
        }

        public List<Tienda> obtenerTodo()
        {
            var list = new List<Tienda>();
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "SELECT IdTienda, Sucursal, Direccion FROM Tiendas";
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Tienda
                        {
                            IdTienda = dr.GetInt32(dr.GetOrdinal("IdTienda")),
                            Sucursal = dr.GetString(dr.GetOrdinal("Sucursal")),
                            Direccion = dr.IsDBNull(dr.GetOrdinal("Direccion")) ? null : dr.GetString(dr.GetOrdinal("Direccion"))
                        });
                    }
                }
            }
            return list;
        }
        public Tienda obtenerById(int id)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "SELECT IdTienda, Sucursal, Direccion FROM Tiendas WHERE IdTienda=@id";
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                        return new Tienda
                        {
                            IdTienda = dr.GetInt32(dr.GetOrdinal("IdTienda")),
                            Sucursal = dr.GetString(dr.GetOrdinal("Sucursal")),
                            Direccion = dr.IsDBNull(dr.GetOrdinal("Direccion")) ? null : dr.GetString(dr.GetOrdinal("Direccion"))
                        };
                }
            }
            return null;
        }
        public int agregar(Tienda t)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Tiendas (Sucursal, Direccion) OUTPUT INSERTED.IdTienda VALUES(@s,@d)";
                cmd.Parameters.AddWithValue("@s", t.Sucursal);
                cmd.Parameters.AddWithValue("@d", (object)t.Direccion ?? DBNull.Value);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }
        public void Actualizar(Tienda t)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "UPDATE Tiendas SET Sucursal=@s, Direccion=@d WHERE IdTienda=@id";
                cmd.Parameters.AddWithValue("@s", t.Sucursal);
                cmd.Parameters.AddWithValue("@d", (object)t.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", t.IdTienda);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Tiendas WHERE IdTienda=@id";
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
