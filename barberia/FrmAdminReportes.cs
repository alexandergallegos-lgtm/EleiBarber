using System;
using System.Collections.Generic;
using System.Linq;

namespace barberia
{
    public partial class FrmAdminReportes : Form
    {
        private GestorReservas gestorReservas = new GestorReservas();

        public FrmAdminReportes()
        {
            InitializeComponent();
            CargarReportes();
        }

        private void CargarReportes()
        {
            List<Reserva> reservas = gestorReservas.ObtenerReservas();

            int total = reservas.Count;
            int pendientes = reservas.Count(r => r.Estado == "Pendiente");
            int completadas = reservas.Count(r => r.Estado == "Completada");
            int canceladas = reservas.Count(r => r.Estado == "Cancelada");

            lblTotalReservas.Text = "Total de reservas: " + total;
            lblPendientes.Text = "Pendientes: " + pendientes;
            lblCompletadas.Text = "Completadas: " + completadas;
            lblCanceladas.Text = "Canceladas: " + canceladas;
            decimal ingresos = reservas
            .Where(r => r.Estado == "Completada")
            .Sum(r => r.PrecioServicio);

            lblIngresos.Text = "Ingresos: " + ingresos.ToString("C0");
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarReportes();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}