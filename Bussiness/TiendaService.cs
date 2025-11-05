using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaMLG.Data;
using TiendaMLG.Entities;

namespace TiendaMLG.Bussiness
{
    public class TiendaService
    {
        private readonly TiendaRepository _repo;
        public TiendaService(TiendaRepository repo) { _repo = repo; }
        public List<Tienda> GetAll() => _repo.obtenerTodo();
        public Tienda GetById(int id) => _repo.obtenerById(id);
        public int Create(Tienda t) => _repo.agregar(t);
        public void Update(Tienda t) => _repo.Actualizar(t);
        public void Delete(int id) => _repo.Eliminar(id);
    }
}
