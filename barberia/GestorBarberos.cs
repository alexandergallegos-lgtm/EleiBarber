using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace barberia
{
    public class GestorBarberos
    {
        private string archivo = "barberos.json";

        public List<Barbero> ObtenerBarberos()
        {
            if (!File.Exists(archivo))
            {
                return new List<Barbero>();
            }

            string json = File.ReadAllText(archivo);

            return JsonConvert.DeserializeObject<List<Barbero>>(json)
                   ?? new List<Barbero>();
        }

        public void GuardarBarberos(List<Barbero> barberos)
        {
            string json = JsonConvert.SerializeObject(barberos, Formatting.Indented);

            File.WriteAllText(archivo, json);
        }
    }
}
