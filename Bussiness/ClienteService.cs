using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaMLG.Data;
using TiendaMLG.Entities;

namespace TiendaMLG.Bussiness
{
    public class ClienteService
    {
        private readonly ClienteRepository _repo;
        public ClienteService(ClienteRepository repo) { _repo = repo; }
        public List<Cliente> GetAll() => _repo.obtenerTodo();
        public Cliente GetById(int id) => _repo.obtenerById(id);
        public int Create(Cliente c) => _repo.Agregar(c);
        public void Update(Cliente c) => _repo.Actualizar(c);
        public void Delete(int id) => _repo.Eliminar(id);
    }
}
