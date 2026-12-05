using System.Collections.Generic;
using System.Linq;

namespace barberia
{
    public partial class FrmAdmin : Form
    {
        private FrmLogin formularioLogin;

        public FrmAdmin(FrmLogin login)
        {
            InitializeComponent();
            formularioLogin = login;
            CargarDashboard();
            CargarUltimasReservas();
        }
        private void CargarUltimasReservas()
        {
            List<Reserva> reservas = new GestorReservas().ObtenerReservas();
            List<Usuario> usuarios = new GestorUsuarios().ObtenerUsuarios();
            List<Servicio> servicios = new GestorServicios().ObtenerServicios();
            List<Barbero> barberos = new GestorBarberos().ObtenerBarberos();

            dgvUltimasReservas.Rows.Clear();
            dgvUltimasReservas.Columns.Clear();

            dgvUltimasReservas.Columns.Add("Cliente", "Cliente");
            dgvUltimasReservas.Columns.Add("Servicio", "Servicio");
            dgvUltimasReservas.Columns.Add("Barbero", "Barbero");
            dgvUltimasReservas.Columns.Add("Fecha", "Fecha");
            dgvUltimasReservas.Columns.Add("Estado", "Estado");

            var ultimas = reservas
                .OrderByDescending(r => r.Id)
                .Take(5);

            foreach (Reserva reserva in ultimas)
            {
                Usuario? cliente = usuarios.Find(u => u.Id == reserva.IdCliente);
                Servicio? servicio = servicios.Find(s => s.Id == reserva.IdServicio);
                Barbero? barbero = barberos.Find(b => b.Id == reserva.IdBarbero);

                dgvUltimasReservas.Rows.Add(
                    cliente?.Nombre ?? "No encontrado",
                    servicio?.Nombre ?? "No encontrado",
                    barbero?.Nombre ?? "No encontrado",
                    reserva.Fecha.ToString("dd/MM/yyyy"),
                    reserva.Estado
                );
            }
        }

        private void btnReservas_Click(object sender, EventArgs e)
        {
            FrmAdminReservas ventana = new FrmAdminReservas();
            ventana.ShowDialog();
        }
        private void btnBarberos_Click(object sender, EventArgs e)
        {
            FrmAdminBarberos ventana = new FrmAdminBarberos();
            ventana.ShowDialog();
        }
        private void btnServicios_Click(object sender, EventArgs e)
        {
            FrmAdminServicios ventana = new FrmAdminServicios();
            ventana.ShowDialog();
        }
        private void btnClientes_Click(object sender, EventArgs e)
        {
            FrmAdminClientes ventana = new FrmAdminClientes();
            ventana.ShowDialog();
        }
        private void btnReportes_Click(object sender, EventArgs e)
        {
            FrmAdminReportes ventana = new FrmAdminReportes();
            ventana.ShowDialog();
        }
        private void btnCerrarsesion_Click_1(object sender, EventArgs e)
        {
            formularioLogin.Show();
            this.Close();
        }
        private void CargarDashboard()
        {
            List<Usuario> usuarios = new GestorUsuarios().ObtenerUsuarios();
            List<Reserva> reservas = new GestorReservas().ObtenerReservas();
            List<Servicio> servicios = new GestorServicios().ObtenerServicios();

            lblTotalClientes.Text = usuarios
                .Count(u => u.TipoUsuario == "Cliente").ToString();

            lblTotalReservas.Text = reservas.Count.ToString();

            lblTotalServicios.Text = servicios.Count.ToString();
        }
        private void btnInicio_Click(object sender, EventArgs e)
        {
            CargarDashboard();
            CargarUltimasReservas();
        }
    }
}