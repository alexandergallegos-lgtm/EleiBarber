using System;
using System.Linq;
using System.Collections.Generic;

namespace barberia
{
    public partial class FrmAdminClientes : Form
    {
        private GestorUsuarios gestorUsuarios = new GestorUsuarios();

        public FrmAdminClientes()
        {
            InitializeComponent();
            CargarClientes();
        }

        private void CargarClientes()
        {
            List<Usuario> usuarios = gestorUsuarios.ObtenerUsuarios();

            dgvClientes.Rows.Clear();
            dgvClientes.Columns.Clear();

            dgvClientes.Columns.Add("Id", "ID");
            dgvClientes.Columns.Add("Nombre", "Nombre");
            dgvClientes.Columns.Add("Correo", "Correo");

            foreach (Usuario usuario in usuarios)
            {
                if (usuario.TipoUsuario == "Cliente")
                {
                    dgvClientes.Rows.Add(
                        usuario.Id,
                        usuario.Nombre,
                        usuario.Correo
                    );
                }
            }
        }

        private void txtBuscar_TextChanged(object sender, EventArgs e)
        {
            string busqueda = txtBuscar.Text.ToLower();

            List<Usuario> usuarios = gestorUsuarios.ObtenerUsuarios();

            dgvClientes.Rows.Clear();

            foreach (Usuario usuario in usuarios)
            {
                if (usuario.TipoUsuario == "Cliente" &&
                    (usuario.Nombre.ToLower().Contains(busqueda) ||
                     usuario.Correo.ToLower().Contains(busqueda)))
                {
                    dgvClientes.Rows.Add(
                        usuario.Id,
                        usuario.Nombre,
                        usuario.Correo
                    );
                }
            }
        }


        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvClientes.SelectedRows.Count == 0)
            {
                MessageBox.Show("Selecciona un cliente primero.");
                return;
            }

            int id = Convert.ToInt32(
                dgvClientes.SelectedRows[0].Cells["Id"].Value
            );

            List<Usuario> usuarios = gestorUsuarios.ObtenerUsuarios();

            Usuario? cliente = usuarios.Find(u => u.Id == id);

            if (cliente == null)
            {
                MessageBox.Show("No se encontró el cliente.");
                return;
            }

            GestorReservas gestorReservas = new GestorReservas();

            List<Reserva> reservas = gestorReservas.ObtenerReservas();

            bool tieneReservas = reservas.Any(r => r.IdCliente == id);

            if (tieneReservas)
            {
                MessageBox.Show("No puedes eliminar este cliente porque tiene reservas asociadas.");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Estás seguro de eliminar este cliente?",
                "Confirmar eliminación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                usuarios.Remove(cliente);

                gestorUsuarios.GuardarUsuarios(usuarios);

                CargarClientes();

                MessageBox.Show("Cliente eliminado correctamente.");
            }
        }


        private void btnActualizar_Click(object sender, EventArgs e)
        {
            CargarClientes();
            txtBuscar.Clear();
        }

        private void btnVolver_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}