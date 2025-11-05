using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using TiendaMLG.Entities;

namespace TiendaMLG.Data
{
    public class ArticuloRepository
    {
        private readonly string _connectionString;
        public ArticuloRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Articulo> obtenerTodo()
        {
            var list = new List<Articulo>();
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "SELECT IdArticulo, Codigo, Descripcion, Precio, Imagen, Stock, IdTienda FROM Articulos";
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Articulo
                        {
                            IdArticulo = dr.GetInt32(dr.GetOrdinal("IdArticulo")),
                            Codigo = dr.GetString(dr.GetOrdinal("Codigo")),
                            Descripcion = dr.GetString(dr.GetOrdinal("Descripcion")),
                            Precio = dr.GetDecimal(dr.GetOrdinal("Precio")),
                            Imagen = dr.IsDBNull(dr.GetOrdinal("Imagen")) ? null : dr.GetString(dr.GetOrdinal("Imagen")),
                            Stock = dr.GetInt32(dr.GetOrdinal("Stock")),
                            IdTienda = dr.IsDBNull(dr.GetOrdinal("IdTienda")) ? (int?)null : dr.GetInt32(dr.GetOrdinal("IdTienda"))
                        });
                    }
                }
            }
            return list;
        }

        public List<Articulo> ObtenerByTienda(int idTienda)
        {
            var list = new List<Articulo>();
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "SELECT a.IdArticulo,a.Codigo,a.Descripcion,a.Precio,a.Imagen,a.Stock,at.IdTienda FROM Articulos a INNER JOIN ArticuloTienda at ON a.IdArticulo = at.IdArticulo WHERE at.IdTienda = @id";
                cmd.Parameters.AddWithValue("@id", idTienda);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    while (dr.Read())
                    {
                        list.Add(new Articulo
                        {
                            IdArticulo = dr.GetInt32(dr.GetOrdinal("IdArticulo")),
                            Codigo = dr.GetString(dr.GetOrdinal("Codigo")),
                            Descripcion = dr.GetString(dr.GetOrdinal("Descripcion")),
                            Precio = dr.GetDecimal(dr.GetOrdinal("Precio")),
                            Imagen = dr.IsDBNull(dr.GetOrdinal("Imagen")) ? null : dr.GetString(dr.GetOrdinal("Imagen")),
                            Stock = dr.GetInt32(dr.GetOrdinal("Stock")),
                            IdTienda = dr.IsDBNull(dr.GetOrdinal("IdTienda")) ? (int?)null : dr.GetInt32(dr.GetOrdinal("IdTienda"))
                        });
                    }
                }
            }
            return list;
        }

        public Articulo obtenerById(int id)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "SELECT IdArticulo, Codigo, Descripcion, Precio, Imagen, Stock, IdTienda FROM Articulos WHERE IdArticulo=@id";
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                    {
                        return new Articulo
                        {
                            IdArticulo = dr.GetInt32(dr.GetOrdinal("IdArticulo")),
                            Codigo = dr.GetString(dr.GetOrdinal("Codigo")),
                            Descripcion = dr.GetString(dr.GetOrdinal("Descripcion")),
                            Precio = dr.GetDecimal(dr.GetOrdinal("Precio")),
                            Imagen = dr.IsDBNull(dr.GetOrdinal("Imagen")) ? null : dr.GetString(dr.GetOrdinal("Imagen")),
                            Stock = dr.GetInt32(dr.GetOrdinal("Stock")),
                            IdTienda = dr.IsDBNull(dr.GetOrdinal("IdTienda")) ? (int?)null : dr.GetInt32(dr.GetOrdinal("IdTienda"))
                        };
                    }
                }
            }
            return null;
        }

        public int Agregar(Articulo a)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Articulos (Codigo, Descripcion, Precio, Imagen, Stock, IdTienda) OUTPUT INSERTED.IdArticulo VALUES (@c,@d,@p,@i,@s,@t)";
                cmd.Parameters.AddWithValue("@c", a.Codigo);
                cmd.Parameters.AddWithValue("@d", a.Descripcion);
                cmd.Parameters.AddWithValue("@p", a.Precio);
                cmd.Parameters.AddWithValue("@i", (object)a.Imagen ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@s", a.Stock);
                cmd.Parameters.AddWithValue("@t", (object)a.IdTienda ?? DBNull.Value);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Actualizar(Articulo a)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "UPDATE Articulos SET Codigo=@c, Descripcion=@d, Precio=@p, Imagen=@i, Stock=@s, IdTienda=@t WHERE IdArticulo=@id";
                cmd.Parameters.AddWithValue("@c", a.Codigo);
                cmd.Parameters.AddWithValue("@d", a.Descripcion);
                cmd.Parameters.AddWithValue("@p", a.Precio);
                cmd.Parameters.AddWithValue("@i", (object)a.Imagen ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@s", a.Stock);
                cmd.Parameters.AddWithValue("@t", (object)a.IdTienda ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", a.IdArticulo);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Articulos WHERE IdArticulo=@id";
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
