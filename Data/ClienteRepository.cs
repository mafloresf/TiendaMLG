using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaMLG.Entities;
using Microsoft.Data.SqlClient;


namespace TiendaMLG.Data
{
    public class ClienteRepository
    {
        private readonly string _connectionString;

        public ClienteRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public List<Cliente> obtenerTodo()
        {
            var clientes = new List<Cliente>();
            using (var con = new SqlConnection(_connectionString))
            {
                con.Open();
                string query = "SELECT IdCliente, Nombre, Apellidos, Direccion FROM Clientes";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    clientes.Add(new Cliente
                    {
                        IdCliente = dr.GetInt32(dr.GetOrdinal("IdCliente")),
                        Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                        Apellidos = dr.GetString(dr.GetOrdinal("Apellidos")),
                        Direccion = dr.IsDBNull(dr.GetOrdinal("Direccion")) ? null : dr.GetString(dr.GetOrdinal("Direccion"))
                    });
                }
            }
            return clientes;
        }

        public Cliente obtenerById(int id)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "SELECT IdCliente, Nombre, Apellidos, Direccion FROM Clientes WHERE IdCliente=@id";
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                using (var dr = cmd.ExecuteReader())
                {
                    if (dr.Read())
                        return new Cliente
                        {
                            IdCliente = dr.GetInt32(dr.GetOrdinal("IdCliente")),
                            Nombre = dr.GetString(dr.GetOrdinal("Nombre")),
                            Apellidos = dr.GetString(dr.GetOrdinal("Apellidos")),
                            Direccion = dr.IsDBNull(dr.GetOrdinal("Direccion")) ? null : dr.GetString(dr.GetOrdinal("Direccion"))
                        };
                }
            }
            return null;
        }
        public int Agregar(Cliente c)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "INSERT INTO Clientes (Nombre, Apellidos, Direccion) OUTPUT INSERTED.IdCliente VALUES(@n,@a,@d)";
                cmd.Parameters.AddWithValue("@n", c.Nombre);
                cmd.Parameters.AddWithValue("@a", c.Apellidos);
                cmd.Parameters.AddWithValue("@d", (object)c.Direccion ?? DBNull.Value);
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Actualizar(Cliente c)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "UPDATE Clientes SET Nombre=@n, Apellidos=@a, Direccion=@d WHERE IdCliente=@id";
                cmd.Parameters.AddWithValue("@n", c.Nombre);
                cmd.Parameters.AddWithValue("@a", c.Apellidos);
                cmd.Parameters.AddWithValue("@d", (object)c.Direccion ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@id", c.IdCliente);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Eliminar(int id)
        {
            using (var con = new SqlConnection(_connectionString))
            using (var cmd = con.CreateCommand())
            {
                cmd.CommandText = "DELETE FROM Clientes WHERE IdCliente=@id";
                cmd.Parameters.AddWithValue("@id", id);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
