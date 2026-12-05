using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace barberia
{
    public partial class FrmMisReservas : Form
    {
        private Usuario usuarioActual;
        private GestorReservas gestorReservas = new GestorReservas();

        public FrmMisReservas(Usuario usuario)
        {
            InitializeComponent();

            usuarioActual = usuario;

            CargarMisReservas();
        }

        private void CargarMisReservas()
        {
            List<Reserva> reservas = gestorReservas.ObtenerReservas();

            dgvMisReservas.Rows.Clear();
            dgvMisReservas.Columns.Clear();

            dgvMisReservas.Columns.Add("Id", "N° Reserva");
            dgvMisReservas.Columns.Add("Servicio", "Servicio");
            dgvMisReservas.Columns.Add("Barbero", "Barbero");
            dgvMisReservas.Columns.Add("Fecha", "Fecha");
            dgvMisReservas.Columns.Add("Hora", "Hora");
            dgvMisReservas.Columns.Add("Estado", "Estado");

            GestorServicios gestorServicios = new GestorServicios();
            GestorBarberos gestorBarberos = new GestorBarberos();

            List<Servicio> servicios = gestorServicios.ObtenerServicios();
            List<Barbero> barberos = gestorBarberos.ObtenerBarberos();

            foreach (Reserva reserva in reservas)
            {
                if (reserva.IdCliente == usuarioActual.Id)
                {
                    Servicio? servicio = servicios.Find(s => s.Id == reserva.IdServicio);
                    Barbero? barbero = barberos.Find(b => b.Id == reserva.IdBarbero);

                    dgvMisReservas.Rows.Add(
                        reserva.Id,
                        servicio?.Nombre ?? "No encontrado",
                        barbero?.Nombre ?? "No encontrado",
                        reserva.Fecha.ToString("dd/MM/yyyy"),
                        reserva.Hora,
                        reserva.Estado
                    );
                }
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

            if (dgvMisReservas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una reserva primero.");
                return;
            }

            int idReserva = Convert.ToInt32(
                dgvMisReservas.SelectedRows[0].Cells["Id"].Value
            );

            List<Reserva> reservas = gestorReservas.ObtenerReservas();

            Reserva? reserva = reservas.Find(r => r.Id == idReserva);

            if (reserva == null)
            {
                MessageBox.Show("No se encontró la reserva.");
                return;
            }

            if (reserva.Estado == "Cancelada")
            {
                MessageBox.Show("Esta reserva ya está cancelada.");
                return;
            }
            if (reserva.Estado == "Completada")
            {
                MessageBox.Show("No puedes cancelar una reserva que ya está completada.");
                return;
            }

            reserva.Estado = "Cancelada";

            gestorReservas.GuardarReservas(reservas);

            MessageBox.Show("Reserva cancelada correctamente.");

            CargarMisReservas();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}