using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Linq;

namespace barberia
{
    public partial class FrmAdminBarberos : Form
    {
        private GestorBarberos gestorBarberos = new GestorBarberos();

        public FrmAdminBarberos()
        {
            InitializeComponent();
            CargarBarberos();
        }
        private void CargarBarberos()
        {
            List<Barbero> barberos = gestorBarberos.ObtenerBarberos();

            dgvBarberos.Rows.Clear();
            dgvBarberos.Columns.Clear();

            dgvBarberos.Columns.Add("Id", "ID");
            dgvBarberos.Columns.Add("Nombre", "Nombre");
            dgvBarberos.Columns.Add("Especialidad", "Especialidad");

            foreach (Barbero barbero in barberos)
            {
                dgvBarberos.Rows.Add(
                    barbero.Id,
                    barbero.Nombre,
                    barbero.Especialidad
                );
            }
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
        string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            List<Barbero> barberos = gestorBarberos.ObtenerBarberos();

            Barbero nuevoBarbero = new Barbero();

            nuevoBarbero.Id = barberos.Count == 0
                ? 1
                : barberos.Max(b => b.Id) + 1;
            nuevoBarbero.Nombre = txtNombre.Text;
            nuevoBarbero.Especialidad = txtEspecialidad.Text;

            barberos.Add(nuevoBarbero);

            gestorBarberos.GuardarBarberos(barberos);

            MessageBox.Show("Barbero agregado correctamente.");

            txtNombre.Clear();
            txtEspecialidad.Clear();

            CargarBarberos();
        }

        private void btnModificar_Click(object sender, EventArgs e)
        {
            if (dgvBarberos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un barbero primero.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtEspecialidad.Text))
            {
                MessageBox.Show("Completa todos los campos.");
                return;
            }

            int id = Convert.ToInt32(
                dgvBarberos.SelectedRows[0].Cells["Id"].Value
            );

            List<Barbero> barberos = gestorBarberos.ObtenerBarberos();

            Barbero? barbero = barberos.Find(b => b.Id == id);

            if (barbero == null)
            {
                MessageBox.Show("No se encontró el barbero.");
                return;
            }

            barbero.Nombre = txtNombre.Text;
            barbero.Especialidad = txtEspecialidad.Text;

            gestorBarberos.GuardarBarberos(barberos);

            MessageBox.Show("Barbero modificado correctamente.");

            txtNombre.Clear();
            txtEspecialidad.Clear();

            CargarBarberos();
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvBarberos.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un barbero primero.");
                return;
            }

            int id = Convert.ToInt32(
                dgvBarberos.SelectedRows[0].Cells["Id"].Value
            );

            List<Barbero> barberos = gestorBarberos.ObtenerBarberos();

            Barbero? barbero = barberos.Find(b => b.Id == id);

            if (barbero == null)
            {
                MessageBox.Show("No se encontró el barbero.");
                return;
            }

            GestorReservas gestorReservas = new GestorReservas();

            List<Reserva> reservas = gestorReservas.ObtenerReservas();

            bool tieneReservas = reservas.Any(r => r.IdBarbero == id);

            if (tieneReservas)
            {
                MessageBox.Show("No puedes eliminar este barbero porque tiene reservas asociadas.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Estás seguro de eliminar este barbero?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.No)
            {
                return;
            }

            barberos.Remove(barbero);

            gestorBarberos.GuardarBarberos(barberos);

            MessageBox.Show("Barbero eliminado correctamente.");

            CargarBarberos();
        }


        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarBarberos();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}