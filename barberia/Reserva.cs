using System;
using System.Collections.Generic;
using System.Text;

namespace barberia
{
    public class Reserva
    {
        public int Id { get; set; }
        public int IdCliente { get; set; }
        public int IdServicio { get; set; }
        public int IdBarbero { get; set; }
        public DateTime Fecha { get; set; }
        public string Hora { get; set; } = "";
        public string Estado { get; set; } = "Pendiente";
        public decimal PrecioServicio { get; set; }
    }
}