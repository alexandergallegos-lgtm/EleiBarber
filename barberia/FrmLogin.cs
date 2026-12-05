using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Numerics;
using System.Text;
using System.Windows.Forms;

namespace barberia
{
    public partial class FrmLogin : Form
    {
        GestorUsuarios gestor = new GestorUsuarios();

        public FrmLogin()
        {
            InitializeComponent();
        }


        private void btnIngresar_Click(object sender, EventArgs e)
        {
            if (txtCorreo.Text == "" || txtContrasena.Text == "")
            {
                MessageBox.Show("Completa todos los campos");
                return;
            }

            List<Usuario> usuarios = gestor.ObtenerUsuarios();

            foreach (Usuario usuario in usuarios)
            {
                if (usuario.Correo.ToLower() == txtCorreo.Text.Trim().ToLower()
                    && usuario.Contrasena == txtContrasena.Text)
                {
                    MessageBox.Show("Bienvenido " + usuario.Nombre);

                    if(usuario.TipoUsuario == "Cliente")
{
                        FrmCliente ventana = new FrmCliente(usuario, this);
                        ventana.Show();
                        this.Hide();
                        return;
                    }
                    else if (usuario.TipoUsuario == "Administrador")
                    {
                        FrmAdmin ventana = new FrmAdmin(this);
                        ventana.Show();
                        this.Hide();
                        return;
                    }
                }
            }

            MessageBox.Show("Correo o contraseña incorrectos");
        }

        private void btnRegistrarse_Click(object sender, EventArgs e)
        {
            FrmRegistro registro = new FrmRegistro();
            registro.ShowDialog();
        }
    }
}
