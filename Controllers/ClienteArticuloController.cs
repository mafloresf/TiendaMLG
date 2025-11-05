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
    public class ClienteArticuloController : ControllerBase
    {
        private readonly ClienteArticuloService _service;

        public ClienteArticuloController(ClienteArticuloService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult AddToCart([FromBody] ClienteArticulo item)
        {
            if (item == null)
                return BadRequest();

            int idCompra = _service.AddToCart(item);
            return Ok(new { IdCompra = idCompra });
        }

        [HttpGet("{idCliente}")]
        public IActionResult GetCartByCliente(int idCliente)
        {
            var cart = _service.GetCartByCliente(idCliente);
            return Ok(cart);
        }

        [HttpDelete("{idCompra}")]
        public IActionResult RemoveFromCart(int idCompra)
        {
            _service.RemoveFromCart(idCompra);
            return NoContent();
        }
    }
}
