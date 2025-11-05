using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaMLG.Data;
using TiendaMLG.Entities;

namespace TiendaMLG.Bussiness
{
    public class ArticuloService
    {
        private readonly ArticuloRepository _repo;
        public ArticuloService(ArticuloRepository repo) { _repo = repo; }
        public List<Articulo> GetAll() => _repo.obtenerTodo();
        public List<Articulo> GetByTienda(int idTienda) => _repo.ObtenerByTienda(idTienda);
        public Articulo GetById(int id) => _repo.obtenerById(id);
        public int Create(Articulo a) => _repo.Agregar(a);
        public void Update(Articulo a) => _repo.Actualizar(a);
        public void Delete(int id) => _repo.Eliminar(id);
    }
}
