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
    public class TiendasController : ControllerBase
    {
        private readonly TiendaService _service;
        public TiendasController(TiendaService service) { _service = service; }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var t = _service.GetById(id);
            if (t == null) return NotFound();
            return Ok(t);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Tienda t)
        {
            var id = _service.Create(t);
            return CreatedAtAction(nameof(Get), new { id }, t);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Tienda t)
        {
            t.IdTienda = id;
            _service.Update(t);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) { _service.Delete(id); return NoContent(); }
    }
}
