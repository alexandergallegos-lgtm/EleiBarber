using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace barberia
{
    public partial class FrmAdminReservas : Form
    {
        private GestorReservas gestorReservas = new GestorReservas();

        public FrmAdminReservas()
        {
            InitializeComponent();
            CargarReservas();
        }

        private void CargarReservas()
        {
            List<Reserva> reservas = gestorReservas.ObtenerReservas();

            dgvReservas.Rows.Clear();
            dgvReservas.Columns.Clear();

            dgvReservas.Columns.Add("Id", "N° Reserva");
            dgvReservas.Columns.Add("Cliente", "Cliente");
            dgvReservas.Columns.Add("Servicio", "Servicio");
            dgvReservas.Columns.Add("Barbero", "Barbero");
            dgvReservas.Columns.Add("Fecha", "Fecha");
            dgvReservas.Columns.Add("Hora", "Hora");
            dgvReservas.Columns.Add("Estado", "Estado");

            GestorUsuarios gestorUsuarios = new GestorUsuarios();
            GestorServicios gestorServicios = new GestorServicios();
            GestorBarberos gestorBarberos = new GestorBarberos();

            List<Usuario> usuarios = gestorUsuarios.ObtenerUsuarios();
            List<Servicio> servicios = gestorServicios.ObtenerServicios();
            List<Barbero> barberos = gestorBarberos.ObtenerBarberos();

            foreach (Reserva reserva in reservas)
            {
                Usuario? cliente = usuarios.Find(u => u.Id == reserva.IdCliente);
                Servicio? servicio = servicios.Find(s => s.Id == reserva.IdServicio);
                Barbero? barbero = barberos.Find(b => b.Id == reserva.IdBarbero);

                dgvReservas.Rows.Add(
                    reserva.Id,
                    cliente?.Nombre ?? "No encontrado",
                    servicio?.Nombre ?? "No encontrado",
                    barbero?.Nombre ?? "No encontrado",
                    reserva.Fecha.ToString("dd/MM/yyyy"),
                    reserva.Hora,
                    reserva.Estado
                );
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarReservas();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {

            if (dgvReservas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una reserva primero.");
                return;
            }

            int idReserva = Convert.ToInt32(
                dgvReservas.SelectedRows[0].Cells["Id"].Value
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

            CargarReservas();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCompletar_Click(object sender, EventArgs e)
        {
            if (dgvReservas.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona una reserva primero.");
                return;
            }

            int id = Convert.ToInt32(
                dgvReservas.SelectedRows[0].Cells["Id"].Value
            );

            List<Reserva> reservas = gestorReservas.ObtenerReservas();

            Reserva? reserva = reservas.Find(r => r.Id == id);

            if (reserva == null)
            {
                MessageBox.Show("No se encontró la reserva.");
                return;
            }

            if (reserva.Estado == "Cancelada")
            {
                MessageBox.Show("No puedes completar una reserva cancelada.");
                return;
            }

            if (reserva.Estado == "Completada")
            {
                MessageBox.Show("Esta reserva ya está completada.");
                return;
            }

            reserva.Estado = "Completada";

            gestorReservas.GuardarReservas(reservas);

            CargarReservas();

            MessageBox.Show("Reserva marcada como completada.");
        }
    }
}
        
    