using System;
using System.Collections.Generic;
using System.Text;

namespace barberia
{
    public class Servicio
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = "";
        public decimal Precio { get; set; }
        public int Duracion { get; set; }
    }
}