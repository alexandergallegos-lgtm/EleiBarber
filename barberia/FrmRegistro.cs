using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace barberia
{
    public partial class FrmRegistro : Form
    {
        GestorUsuarios gestor = new GestorUsuarios();

        public FrmRegistro()
        {
            InitializeComponent();
        }

        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            if (txtNombre.Text == "" || txtCorreo.Text == "" ||
                txtContrasena.Text == "" || txtConfirmarContraseña.Text == "")
            {
                MessageBox.Show("Debes completar todos los campos");
                return;
            }

            if (txtContrasena.Text != txtConfirmarContraseña.Text)
            {
                MessageBox.Show("Las contraseñas no coinciden");
                return;
            }

            List<Usuario> usuarios = gestor.ObtenerUsuarios();

            foreach (Usuario usuario in usuarios)
            {
                if (usuario.Correo.ToLower() == txtCorreo.Text.Trim().ToLower())
                {
                    MessageBox.Show("Este correo ya está registrado");
                    return;
                }
            }

            Usuario nuevoUsuario = new Usuario()
            {
                Id = usuarios.Count == 0 ? 1 : usuarios.Max(u => u.Id) + 1,
                Nombre = txtNombre.Text.Trim(),
                Correo = txtCorreo.Text.Trim(),
                Contrasena = txtContrasena.Text,
                TipoUsuario = "Cliente"
            };

            usuarios.Add(nuevoUsuario);

            gestor.GuardarUsuarios(usuarios);

            MessageBox.Show("Cuenta creada correctamente");

            this.Close();
        }

    }
}

