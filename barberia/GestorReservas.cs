using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace barberia
{
    public class GestorReservas
    {
        private string archivo = "reservas.json";

        public List<Reserva> ObtenerReservas()
        {
            if (!File.Exists(archivo))
            {
                return new List<Reserva>();
            }

            string json = File.ReadAllText(archivo);

            return JsonConvert.DeserializeObject<List<Reserva>>(json)
                   ?? new List<Reserva>();
        }

        public void GuardarReservas(List<Reserva> reservas)
        {
            string json = JsonConvert.SerializeObject(reservas, Formatting.Indented);

            File.WriteAllText(archivo, json);
        }
    }
}
