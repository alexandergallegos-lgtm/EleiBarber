using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace barberia
{
    public partial class FrmReservar : Form
    {
        GestorReservas gestorReservas = new GestorReservas();
        private Usuario usuarioActual;

        public FrmReservar(Usuario usuario)
        {
            InitializeComponent();

            usuarioActual = usuario;

            dtpFecha.MinDate = DateTime.Today;
            CargarServicios();
            CargarBarberos();
            CargarHorarios();
        }


        private void CargarServicios()
        {
            GestorServicios gestor = new GestorServicios();

            List<Servicio> servicios = gestor.ObtenerServicios();

            cmbServicio.DataSource = servicios;
            cmbServicio.DisplayMember = "Nombre";
            cmbServicio.ValueMember = "Id";
        }
        private void CargarBarberos()
        {
            GestorBarberos gestor = new GestorBarberos();

            List<Barbero> barberos = gestor.ObtenerBarberos();

            cmbBarbero.DataSource = barberos;
            cmbBarbero.DisplayMember = "Nombre";
            cmbBarbero.ValueMember = "Id";
        }
        private void CargarHorarios()
        {
            cmbHora.Items.Clear();

            cmbHora.Items.Add("10:00");
            cmbHora.Items.Add("11:00");
            cmbHora.Items.Add("12:00");
            cmbHora.Items.Add("13:00");
            cmbHora.Items.Add("14:00");
            cmbHora.Items.Add("15:00");
            cmbHora.Items.Add("16:00");
            cmbHora.Items.Add("17:00");
            cmbHora.Items.Add("18:00");
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (cmbServicio.SelectedItem == null ||
                cmbBarbero.SelectedItem == null ||
                cmbHora.SelectedItem == null)
            {
                MessageBox.Show("Debes seleccionar un servicio, barbero y horario");
                return;
            }

            List<Reserva> reservas = gestorReservas.ObtenerReservas();

            Servicio servicio = (Servicio)cmbServicio.SelectedItem;
            Barbero barbero = (Barbero)cmbBarbero.SelectedItem;

            TimeSpan horaNueva = TimeSpan.Parse(cmbHora.Text);

            TimeSpan finNuevo = horaNueva.Add(
                TimeSpan.FromMinutes(servicio.Duracion)
            );

            foreach (Reserva reserva in reservas)
            {
                if (reserva.IdBarbero == barbero.Id &&
                    reserva.Fecha.Date == dtpFecha.Value.Date &&
                    reserva.Estado != "Cancelada")
                {
                    TimeSpan horaExistente = TimeSpan.Parse(reserva.Hora);

                    Servicio? servicioExistente = new GestorServicios()
                        .ObtenerServicios()
                        .Find(s => s.Id == reserva.IdServicio);

                    if (servicioExistente == null)
                    {
                        continue;
                    }

                    TimeSpan finExistente = horaExistente.Add(
                        TimeSpan.FromMinutes(servicioExistente.Duracion)
                    );

                    if (horaNueva < finExistente && finNuevo > horaExistente)
                    {
                        MessageBox.Show("Este horario se cruza con otra reserva del barbero.");
                        return;
                    }
                }
            }

            Reserva nuevaReserva = new Reserva();

            nuevaReserva.Id = reservas.Count == 0
                ? 1
                : reservas.Max(r => r.Id) + 1;
            nuevaReserva.IdCliente = usuarioActual.Id;
            nuevaReserva.IdServicio = servicio.Id;
            nuevaReserva.IdBarbero = barbero.Id;
            nuevaReserva.Fecha = dtpFecha.Value.Date;
            nuevaReserva.Hora = cmbHora.Text;
            nuevaReserva.Estado = "Pendiente";
            nuevaReserva.PrecioServicio = servicio.Precio;

            reservas.Add(nuevaReserva);

            gestorReservas.GuardarReservas(reservas);

            MessageBox.Show("¡Tu hora ha sido reservada correctamente!");
        }
    }
}
