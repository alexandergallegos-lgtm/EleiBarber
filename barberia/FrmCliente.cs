using System;
using System.Windows.Forms;

namespace barberia
{
    public partial class FrmCliente : Form
    {
        private Usuario usuarioActual;

        private FrmLogin formularioLogin;

        public FrmCliente(Usuario usuario, FrmLogin login)
        {
            InitializeComponent();
            usuarioActual = usuario;
            formularioLogin = login;
        }

        private void btnReservar_Click(object sender, EventArgs e)
        {
            FrmReservar ventana = new FrmReservar(usuarioActual);
            ventana.ShowDialog();
        }

        private void btnMisReservas_Click(object sender, EventArgs e)
        {
            FrmMisReservas ventana = new FrmMisReservas(usuarioActual);
            ventana.ShowDialog();
        }

        private void btnCerrarSesion_Click(object sender, EventArgs e)
        {
            formularioLogin.Show();
            this.Close();
        }
    }
}