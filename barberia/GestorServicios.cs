
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace barberia
{
    public class GestorServicios
    {
        private string archivo = "servicios.json";

        public List<Servicio> ObtenerServicios()
        {
            if (!File.Exists(archivo))
            {
                return new List<Servicio>();
            }

            string json = File.ReadAllText(archivo);

            return JsonConvert.DeserializeObject<List<Servicio>>(json)
                   ?? new List<Servicio>();
        }

        public void GuardarServicios(List<Servicio> servicios)
        {
            string json = JsonConvert.SerializeObject(servicios, Formatting.Indented);

            File.WriteAllText(archivo, json);
        }
    }
}
