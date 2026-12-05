
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace barberia
{
    public partial class FrmAdminServicios : Form
    {
        private GestorServicios gestorServicios = new GestorServicios();

        public FrmAdminServicios()
        {
            InitializeComponent();
            CargarServicios();
        }

        private void CargarServicios()
        {
            List<Servicio> servicios = gestorServicios.ObtenerServicios();

            dgvServicios.Rows.Clear();
            dgvServicios.Columns.Clear();

            dgvServicios.Columns.Add("Id", "ID");
            dgvServicios.Columns.Add("Nombre", "Nombre");
            dgvServicios.Columns.Add("Precio", "Precio");
            dgvServicios.Columns.Add("Duracion", "Duración (min)");

            foreach (Servicio servicio in servicios)
            {
                dgvServicios.Rows.Add(
                    servicio.Id,
                    servicio.Nombre,
                    servicio.Precio,
                    servicio.Duracion
                );
            }
        }

        private void btnAgregar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtPrecio.Text) ||
                string.IsNullOrWhiteSpace(txtDuracion.Text))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            if (!decimal.TryParse(txtPrecio.Text, out decimal precio) ||
                !int.TryParse(txtDuracion.Text, out int duracion) ||
                precio <= 0 || duracion <= 0)
            {
                MessageBox.Show("Ingresa un precio y una duración válidos.");
                return;
            }

            List<Servicio> servicios = gestorServicios.ObtenerServicios();

            Servicio nuevoServicio = new Servicio();

            nuevoServicio.Id = servicios.Count == 0
                ? 1
                :servicios.Max(s => s.Id) + 1;
            nuevoServicio.Nombre = txtNombre.Text;
            nuevoServicio.Precio = precio;
            nuevoServicio.Duracion = duracion;

            servicios.Add(nuevoServicio);

            gestorServicios.GuardarServicios(servicios);

            MessageBox.Show("Servicio agregado correctamente.");

            txtNombre.Clear();
            txtPrecio.Clear();
            txtDuracion.Clear();

            CargarServicios();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (dgvServicios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un servicio primero.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                !decimal.TryParse(txtPrecio.Text, out decimal precio) ||
                !int.TryParse(txtDuracion.Text, out int duracion) ||
                precio <= 0 || duracion <= 0)
            {
                MessageBox.Show("Ingresa datos válidos en todos los campos.");
                return;
            }

            int id = Convert.ToInt32(
                dgvServicios.SelectedRows[0].Cells["Id"].Value
            );

            List<Servicio> servicios = gestorServicios.ObtenerServicios();

            Servicio? servicio = servicios.Find(s => s.Id == id);

            if (servicio == null)
            {
                MessageBox.Show("No se encontró el servicio.");
                return;
            }

            servicio.Nombre = txtNombre.Text;
            servicio.Precio = precio;
            servicio.Duracion = duracion;

            gestorServicios.GuardarServicios(servicios);

            MessageBox.Show("Servicio modificado correctamente.");

            txtNombre.Clear();
            txtPrecio.Clear();
            txtDuracion.Clear();

            CargarServicios();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvServicios.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un servicio primero.");
                return;
            }

            int id = Convert.ToInt32(
                dgvServicios.SelectedRows[0].Cells["Id"].Value
            );

            List<Servicio> servicios = gestorServicios.ObtenerServicios();

            Servicio? servicio = servicios.Find(s => s.Id == id);

            if (servicio == null)
            {
                MessageBox.Show("No se encontró el servicio.");
                return;
            }

            GestorReservas gestorReservas = new GestorReservas();

            List<Reserva> reservas = gestorReservas.ObtenerReservas();

            bool tieneReservas = reservas.Any(r => r.IdServicio == id);

            if (tieneReservas)
            {
                MessageBox.Show("No puedes eliminar este servicio porque tiene reservas asociadas.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Estás seguro de eliminar este servicio?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.No)
            {
                return;
            }

            servicios.Remove(servicio);

            gestorServicios.GuardarServicios(servicios);

            MessageBox.Show("Servicio eliminado correctamente.");

            CargarServicios();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarServicios();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
