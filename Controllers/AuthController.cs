using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TiendaMLG.Bussiness;
using TiendaMLG.DTOs;

namespace TiendaMLG.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly AuthService _auth;
        public AuthController(AuthService auth) { _auth = auth; }

        [HttpPost("register")]
        public IActionResult Register([FromBody] RegisterDto dto)
        {
            try
            {
                var id = _auth.Register(dto.Username, dto.Password, dto.IdCliente);
                return Ok(new { id });
            }
            catch (System.Exception ex) { return BadRequest(new { error = ex.Message }); }
        }

        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var token = _auth.Authenticate(dto.Username, dto.Password);
            if (token == null) return Unauthorized();
            return Ok(new { token });
        }
    }
}
