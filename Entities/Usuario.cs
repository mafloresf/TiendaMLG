using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TiendaMLG.Entities
{
    public class Usuario
    {
        public int IdUsuario { get; set; }
        public int? IdCliente { get; set; }
        public string NombreUsuario { get; set; }
        public string PasswordHash { get; set; }
        public string Rol { get; set; }
    }
}
