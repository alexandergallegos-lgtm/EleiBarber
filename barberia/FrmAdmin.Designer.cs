namespace barberia
{
    partial class FrmAdmin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnInicio = new Button();
            btnClientes = new Button();
            btnBarberos = new Button();
            btnReservas = new Button();
            btnReportes = new Button();
            dgvUltimasReservas = new DataGridView();
            colCliente = new DataGridViewTextBoxColumn();
            colServicio = new DataGridViewTextBoxColumn();
            colBarbero = new DataGridViewTextBoxColumn();
            colFecha = new DataGridViewTextBoxColumn();
            colEstado = new DataGridViewTextBoxColumn();
            pnlClientes = new Panel();
            lblClientes = new Label();
            lblTotalClientes = new Label();
            panel1 = new Panel();
            lblReserva = new Label();
            lblTotalReservas = new Label();
            panel2 = new Panel();
            lblServicios = new Label();
            lblTotalServicios = new Label();
            lblTitulo = new Label();
            label2 = new Label();
            label4 = new Label();
            btnServicios = new Button();
            btnCerrarsesion = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvUltimasReservas).BeginInit();
            pnlClientes.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // btnInicio
            // 
            btnInicio.BackColor = Color.FromArgb(40, 130, 230);
            btnInicio.FlatStyle = FlatStyle.Flat;
            btnInicio.ForeColor = SystemColors.ControlLightLight;
            btnInicio.Location = new Point(12, 103);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(135, 56);
            btnInicio.TabIndex = 0;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = false;
            btnInicio.Click += btnInicio_Click;
            // 
            // btnClientes
            // 
            btnClientes.BackColor = Color.FromArgb(40, 130, 230);
            btnClientes.FlatStyle = FlatStyle.Flat;
            btnClientes.ForeColor = SystemColors.ControlLightLight;
            btnClientes.Location = new Point(12, 351);
            btnClientes.Name = "btnClientes";
            btnClientes.Size = new Size(135, 56);
            btnClientes.TabIndex = 1;
            btnClientes.Text = "Clientes";
            btnClientes.UseVisualStyleBackColor = false;
            btnClientes.Click += btnClientes_Click;
            // 
            // btnBarberos
            // 
            btnBarberos.BackColor = Color.FromArgb(40, 130, 230);
            btnBarberos.FlatStyle = FlatStyle.Flat;
            btnBarberos.ForeColor = SystemColors.ControlLightLight;
            btnBarberos.Location = new Point(12, 227);
            btnBarberos.Name = "btnBarberos";
            btnBarberos.Size = new Size(135, 56);
            btnBarberos.TabIndex = 2;
            btnBarberos.Text = "Barberos";
            btnBarberos.UseVisualStyleBackColor = false;
            btnBarberos.Click += btnBarberos_Click;
            // 
            // btnReservas
            // 
            btnReservas.BackColor = Color.FromArgb(40, 130, 230);
            btnReservas.FlatStyle = FlatStyle.Flat;
            btnReservas.ForeColor = SystemColors.ControlLightLight;
            btnReservas.Location = new Point(12, 165);
            btnReservas.Name = "btnReservas";
            btnReservas.Size = new Size(135, 56);
            btnReservas.TabIndex = 3;
            btnReservas.Text = "Reservas";
            btnReservas.UseVisualStyleBackColor = false;
            btnReservas.Click += btnReservas_Click;
            // 
            // btnReportes
            // 
            btnReportes.BackColor = Color.FromArgb(40, 130, 230);
            btnReportes.FlatStyle = FlatStyle.Flat;
            btnReportes.ForeColor = SystemColors.ControlLightLight;
            btnReportes.Location = new Point(12, 413);
            btnReportes.Name = "btnReportes";
            btnReportes.Size = new Size(135, 56);
            btnReportes.TabIndex = 4;
            btnReportes.Text = "Reportes";
            btnReportes.UseVisualStyleBackColor = false;
            btnReportes.Click += btnReportes_Click;
            // 
            // dgvUltimasReservas
            // 
            dgvUltimasReservas.AllowUserToAddRows = false;
            dgvUltimasReservas.AllowUserToDeleteRows = false;
            dgvUltimasReservas.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvUltimasReservas.BackgroundColor = SystemColors.Window;
            dgvUltimasReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUltimasReservas.Columns.AddRange(new DataGridViewColumn[] { colCliente, colServicio, colBarbero, colFecha, colEstado });
            dgvUltimasReservas.Location = new Point(226, 280);
            dgvUltimasReservas.Name = "dgvUltimasReservas";
            dgvUltimasReservas.ReadOnly = true;
            dgvUltimasReservas.RowHeadersVisible = false;
            dgvUltimasReservas.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvUltimasReservas.Size = new Size(471, 209);
            dgvUltimasReservas.TabIndex = 6;
            // 
            // colCliente
            // 
            colCliente.HeaderText = "Cliente";
            colCliente.Name = "colCliente";
            colCliente.ReadOnly = true;
            // 
            // colServicio
            // 
            colServicio.HeaderText = "Servicio";
            colServicio.Name = "colServicio";
            colServicio.ReadOnly = true;
            // 
            // colBarbero
            // 
            colBarbero.HeaderText = "Barbero";
            colBarbero.Name = "colBarbero";
            colBarbero.ReadOnly = true;
            // 
            // colFecha
            // 
            colFecha.HeaderText = "Fecha";
            colFecha.Name = "colFecha";
            colFecha.ReadOnly = true;
            // 
            // colEstado
            // 
            colEstado.HeaderText = "Estado";
            colEstado.Name = "colEstado";
            colEstado.ReadOnly = true;
            // 
            // pnlClientes
            // 
            pnlClientes.BackColor = Color.FromArgb(40, 52, 68);
            pnlClientes.BorderStyle = BorderStyle.FixedSingle;
            pnlClientes.Controls.Add(lblClientes);
            pnlClientes.Controls.Add(lblTotalClientes);
            pnlClientes.ForeColor = SystemColors.ControlLightLight;
            pnlClientes.Location = new Point(226, 115);
            pnlClientes.Name = "pnlClientes";
            pnlClientes.Size = new Size(144, 100);
            pnlClientes.TabIndex = 7;
            // 
            // lblClientes
            // 
            lblClientes.AutoSize = true;
            lblClientes.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblClientes.Location = new Point(-1, 4);
            lblClientes.Name = "lblClientes";
            lblClientes.Size = new Size(147, 20);
            lblClientes.TabIndex = 1;
            lblClientes.Text = "Clientes registrados";
            // 
            // lblTotalClientes
            // 
            lblTotalClientes.AutoSize = true;
            lblTotalClientes.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalClientes.Location = new Point(56, 38);
            lblTotalClientes.Name = "lblTotalClientes";
            lblTotalClientes.Size = new Size(39, 47);
            lblTotalClientes.TabIndex = 0;
            lblTotalClientes.Text = "0";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(40, 52, 68);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(lblReserva);
            panel1.Controls.Add(lblTotalReservas);
            panel1.ForeColor = SystemColors.ControlLightLight;
            panel1.Location = new Point(376, 115);
            panel1.Name = "panel1";
            panel1.Size = new Size(161, 100);
            panel1.TabIndex = 8;
            // 
            // lblReserva
            // 
            lblReserva.AutoSize = true;
            lblReserva.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblReserva.Location = new Point(2, 4);
            lblReserva.Name = "lblReserva";
            lblReserva.Size = new Size(154, 20);
            lblReserva.TabIndex = 1;
            lblReserva.Text = "Reservas registradas";
            // 
            // lblTotalReservas
            // 
            lblTotalReservas.AutoSize = true;
            lblTotalReservas.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalReservas.Location = new Point(61, 38);
            lblTotalReservas.Name = "lblTotalReservas";
            lblTotalReservas.Size = new Size(39, 47);
            lblTotalReservas.TabIndex = 0;
            lblTotalReservas.Text = "0";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(40, 52, 68);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(lblServicios);
            panel2.Controls.Add(lblTotalServicios);
            panel2.ForeColor = SystemColors.ControlLightLight;
            panel2.Location = new Point(543, 115);
            panel2.Name = "panel2";
            panel2.Size = new Size(153, 100);
            panel2.TabIndex = 8;
            // 
            // lblServicios
            // 
            lblServicios.AutoSize = true;
            lblServicios.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblServicios.Location = new Point(-1, 4);
            lblServicios.Name = "lblServicios";
            lblServicios.Size = new Size(154, 20);
            lblServicios.TabIndex = 1;
            lblServicios.Text = "Servicios disponibles";
            // 
            // lblTotalServicios
            // 
            lblTotalServicios.AutoSize = true;
            lblTotalServicios.Font = new Font("Segoe UI", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTotalServicios.Location = new Point(55, 38);
            lblTotalServicios.Name = "lblTotalServicios";
            lblTotalServicios.Size = new Size(39, 47);
            lblTotalServicios.TabIndex = 0;
            lblTotalServicios.Text = "0";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(269, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(369, 37);
            lblTitulo.TabIndex = 9;
            lblTitulo.Text = "EleiBarber - Administración";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(350, 46);
            label2.Name = "label2";
            label2.Size = new Size(196, 17);
            label2.TabIndex = 10;
            label2.Text = "Sistema de gestión de barbería";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ControlLightLight;
            label4.Location = new Point(226, 247);
            label4.Name = "label4";
            label4.Size = new Size(170, 30);
            label4.TabIndex = 11;
            label4.Text = "Últimas reservas";
            // 
            // btnServicios
            // 
            btnServicios.BackColor = Color.FromArgb(40, 130, 230);
            btnServicios.FlatStyle = FlatStyle.Flat;
            btnServicios.ForeColor = SystemColors.ControlLightLight;
            btnServicios.Location = new Point(12, 289);
            btnServicios.Name = "btnServicios";
            btnServicios.Size = new Size(135, 56);
            btnServicios.TabIndex = 12;
            btnServicios.Text = "Servicios";
            btnServicios.UseVisualStyleBackColor = false;
            btnServicios.Click += btnServicios_Click;
            // 
            // btnCerrarsesion
            // 
            btnCerrarsesion.BackColor = Color.FromArgb(255, 128, 128);
            btnCerrarsesion.FlatStyle = FlatStyle.Flat;
            btnCerrarsesion.ForeColor = SystemColors.ControlLightLight;
            btnCerrarsesion.Location = new Point(12, 523);
            btnCerrarsesion.Name = "btnCerrarsesion";
            btnCerrarsesion.Size = new Size(135, 26);
            btnCerrarsesion.TabIndex = 14;
            btnCerrarsesion.Text = "Cerrar Sesión";
            btnCerrarsesion.UseVisualStyleBackColor = false;
            btnCerrarsesion.Click += btnCerrarsesion_Click_1;
            // 
            // FrmAdmin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 35, 48);
            ClientSize = new Size(884, 561);
            Controls.Add(btnCerrarsesion);
            Controls.Add(btnServicios);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(lblTitulo);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Controls.Add(pnlClientes);
            Controls.Add(dgvUltimasReservas);
            Controls.Add(btnReportes);
            Controls.Add(btnReservas);
            Controls.Add(btnBarberos);
            Controls.Add(btnClientes);
            Controls.Add(btnInicio);
            Name = "FrmAdmin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Barbería EleiBarber";
            ((System.ComponentModel.ISupportInitialize)dgvUltimasReservas).EndInit();
            pnlClientes.ResumeLayout(false);
            pnlClientes.PerformLayout();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnInicio;
        private Button btnClientes;
        private Button btnBarberos;
        private Button btnReservas;
        private Button btnReportes;
        private DataGridView dgvUltimasReservas;
        private Panel pnlClientes;
        private Label lblTotalClientes;
        private Label lblClientes;
        private Panel panel1;
        private Label lblReserva;
        private Label lblTotalReservas;
        private Panel panel2;
        private Label lblServicios;
        private Label lblTotalServicios;
        private DataGridViewTextBoxColumn colCliente;
        private DataGridViewTextBoxColumn colServicio;
        private DataGridViewTextBoxColumn colBarbero;
        private DataGridViewTextBoxColumn colFecha;
        private DataGridViewTextBoxColumn colEstado;
        private Label lblTitulo;
        private Label label2;
        private Label label4;
        private Button btnServicios;
        private Button btnCerrarsesion;
    }
}
