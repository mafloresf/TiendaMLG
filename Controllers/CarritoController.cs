using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaMLG.Bussiness;
using TiendaMLG.Entities;
using Microsoft.AspNetCore.Authorization;

namespace TiendaMLG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CarritoController : ControllerBase
    {
        private readonly ClienteArticuloService _service;
        public CarritoController(ClienteArticuloService service) { _service = service; }

        [Authorize]
        [HttpPost]
        public IActionResult Add([FromBody] ClienteArticulo item)
        {
            var id = _service.AddToCart(item);
            return Ok(new { id });
        }

        [Authorize]
        [HttpGet("cliente/{idCliente}")]
        public IActionResult GetByCliente(int idCliente) => Ok(_service.GetCartByCliente(idCliente));

        [Authorize]
        [HttpDelete("{idCompra}")]
        public IActionResult Remove(int idCompra) { _service.RemoveFromCart(idCompra); return NoContent(); }
    }
}
