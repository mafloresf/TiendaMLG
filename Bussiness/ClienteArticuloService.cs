using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaMLG.Data;
using TiendaMLG.Entities;

namespace TiendaMLG.Bussiness
{
    public class ClienteArticuloService
    {
        private readonly ClienteArticuloRepository _repo;
        public ClienteArticuloService(ClienteArticuloRepository repo) { _repo = repo; }
        public int AddToCart(ClienteArticulo item) => _repo.Agregar(item);
        public List<ClienteArticulo> GetCartByCliente(int idCliente) => _repo.obtenerByCliente(idCliente);
        public void RemoveFromCart(int idCompra) => _repo.Eliminar(idCompra);
    }
}
