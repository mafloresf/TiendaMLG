using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaMLG.Bussiness;
using TiendaMLG.Entities;

namespace TiendaMLG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ArticulosController : ControllerBase
    {
        private readonly ArticuloService _service;
        public ArticulosController(ArticuloService service) { _service = service; }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var a = _service.GetById(id);
            if (a == null) return NotFound();
            return Ok(a);
        }

        [HttpGet("tienda/{idTienda}")]
        public IActionResult GetByTienda(int idTienda) => Ok(_service.GetByTienda(idTienda));

        [HttpPost]
        public IActionResult Post([FromBody] Articulo a)
        {
            var id = _service.Create(a);
            return CreatedAtAction(nameof(Get), new { id }, a);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Articulo a)
        {
            a.IdArticulo = id;
            _service.Update(a);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) { _service.Delete(id); return NoContent(); }
    }
}
