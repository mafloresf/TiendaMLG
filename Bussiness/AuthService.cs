using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using BCrypt.Net;
using TiendaMLG.Data;
using TiendaMLG.Entities;

namespace TiendaMLG.Bussiness
{
    public class AuthService
    {
        private readonly UsuarioRepository _repo;
        private readonly IConfiguration _config;
        public AuthService(UsuarioRepository repo, IConfiguration config)
        {
            _repo = repo;
            _config = config;
        }

        public string Authenticate(string username, string password)
        {
            var user = _repo.obtenerByNombreUsuario(username);
            if (user == null) return null;
            if (!BCrypt.Net.BCrypt.Verify(password, user.PasswordHash)) return null;

            var jwt = _config.GetSection("Jwt");
            var key = Encoding.ASCII.GetBytes(jwt["Key"]);
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.IdUsuario.ToString()),
                    new Claim(ClaimTypes.Name, user.NombreUsuario),
                    new Claim(ClaimTypes.Role, user.Rol),
                    new Claim("IdCliente", user.IdCliente?.ToString() ?? "")
                }),
                Expires = DateTime.UtcNow.AddMinutes(Convert.ToDouble(jwt["ExpireMinutes"])),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwt["Issuer"],
                Audience = jwt["Audience"]
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public int Register(string username, string password, int? idCliente = null, string rol = "Cliente")
        {
            var existing = _repo.obtenerByNombreUsuario(username);
            if (existing != null) throw new Exception("Usuario ya existe");
            var hash = BCrypt.Net.BCrypt.HashPassword(password);
            var u = new Usuario { IdCliente = idCliente, NombreUsuario = username, PasswordHash = hash, Rol = rol };
            return _repo.Create(u);
        }
    }
}
