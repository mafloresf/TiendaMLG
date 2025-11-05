using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TiendaMLG.Entities
{
    public class ClienteArticulo
    {
        public int IdCompra { get; set; }
        public int IdCliente { get; set; }
        public int IdArticulo { get; set; }
        public DateTime Fecha { get; set; }
    }
}
