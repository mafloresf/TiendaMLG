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
    public class ClientesController : ControllerBase
    {
        private readonly ClienteService _service;
        public ClientesController(ClienteService service) { _service = service; }

        [HttpGet]
        public IActionResult GetAll() => Ok(_service.GetAll());

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var c = _service.GetById(id);
            if (c == null) return NotFound();
            return Ok(c);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Cliente c)
        {
            var id = _service.Create(c);
            return CreatedAtAction(nameof(Get), new { id }, c);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Cliente c)
        {
            c.IdCliente = id;
            _service.Update(c);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id) { _service.Delete(id); return NoContent(); }
    }
}
