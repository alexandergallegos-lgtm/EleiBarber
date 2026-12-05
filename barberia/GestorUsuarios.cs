using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace barberia
{
    public class GestorUsuarios
    {
        private string archivo = "usuarios.json";

        public List<Usuario> ObtenerUsuarios()
        {
            if (!File.Exists(archivo))
            {
                return new List<Usuario>();
            }

            string json = File.ReadAllText(archivo);

            return JsonConvert.DeserializeObject<List<Usuario>>(json)
                   ?? new List<Usuario>();
        }

        public void GuardarUsuarios(List<Usuario> usuarios)
        {
            string json = JsonConvert.SerializeObject(usuarios, Formatting.Indented);

            File.WriteAllText(archivo, json);
        }
    }
}
