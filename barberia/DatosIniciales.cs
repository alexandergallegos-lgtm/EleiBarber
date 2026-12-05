using System;
using System.Collections.Generic;
using System.Text;

namespace barberia
{
    public class DatosIniciales
    {
        public static void Cargar()
        {
            GestorServicios gestorServicios = new GestorServicios();

            List<Servicio> servicios = gestorServicios.ObtenerServicios();

            if (servicios.Count == 0)
            {
                servicios.Add(new Servicio { Id = 1, Nombre = "Corte clásico", Precio = 8000, Duracion = 30 });
                servicios.Add(new Servicio { Id = 2, Nombre = "Degradado", Precio = 10000, Duracion = 40 });
                servicios.Add(new Servicio { Id = 3, Nombre = "Arreglo de barba", Precio = 6000, Duracion = 20 });
                servicios.Add(new Servicio { Id = 4, Nombre = "Corte + Barba", Precio = 14000, Duracion = 60 });

                gestorServicios.GuardarServicios(servicios);
            }

            GestorBarberos gestorBarberos = new GestorBarberos();

            List<Barbero> barberos = gestorBarberos.ObtenerBarberos();

            if (barberos.Count == 0)
            {
                barberos.Add(new Barbero { Id = 1, Nombre = "Carlos", Especialidad = "Cortes clásicos" });
                barberos.Add(new Barbero { Id = 2, Nombre = "Matías", Especialidad = "Degradados" });
                barberos.Add(new Barbero { Id = 3, Nombre = "Sebastián", Especialidad = "Barba y cortes" });

                gestorBarberos.GuardarBarberos(barberos);
            }
            GestorUsuarios gestorUsuarios = new GestorUsuarios();

            List<Usuario> usuarios = gestorUsuarios.ObtenerUsuarios();

            if (!usuarios.Exists(u => u.TipoUsuario == "Administrador"))
            {
                usuarios.Add(new Usuario
                {
                    Id = usuarios.Count + 1,
                    Nombre = "Administrador",
                    Correo = "admin@eleibarber.cl",
                    Contrasena = "Admin123",
                    TipoUsuario = "Administrador"
                });

                gestorUsuarios.GuardarUsuarios(usuarios);
            }
        }
    }
}
