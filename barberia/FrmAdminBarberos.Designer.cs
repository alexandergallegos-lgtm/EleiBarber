namespace barberia
{
    partial class FrmAdminBarberos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblTitulo = new Label();
            dgvBarberos = new DataGridView();
            lblNombre = new Label();
            txtNombre = new TextBox();
            lblEspecialidad = new Label();
            txtEspecialidad = new TextBox();
            btnAgregar = new Button();
            btnModificar = new Button();
            btnEliminar = new Button();
            btnActualizar = new Button();
            btnVolver = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvBarberos).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(294, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(245, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de barberos";
            // 
            // dgvBarberos
            // 
            dgvBarberos.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvBarberos.Location = new Point(116, 166);
            dgvBarberos.Name = "dgvBarberos";
            dgvBarberos.Size = new Size(665, 250);
            dgvBarberos.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblNombre.ForeColor = SystemColors.ControlLightLight;
            lblNombre.Location = new Point(243, 94);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(71, 21);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(243, 118);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(140, 23);
            txtNombre.TabIndex = 3;
            // 
            // lblEspecialidad
            // 
            lblEspecialidad.AutoSize = true;
            lblEspecialidad.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold);
            lblEspecialidad.ForeColor = SystemColors.ControlLightLight;
            lblEspecialidad.Location = new Point(456, 94);
            lblEspecialidad.Name = "lblEspecialidad";
            lblEspecialidad.Size = new Size(100, 21);
            lblEspecialidad.TabIndex = 4;
            lblEspecialidad.Text = "Especialidad";
            // 
            // txtEspecialidad
            // 
            txtEspecialidad.Location = new Point(456, 118);
            txtEspecialidad.Name = "txtEspecialidad";
            txtEspecialidad.Size = new Size(140, 23);
            txtEspecialidad.TabIndex = 5;
            // 
            // btnAgregar
            // 
            btnAgregar.Location = new Point(139, 464);
            btnAgregar.Name = "btnAgregar";
            btnAgregar.Size = new Size(100, 45);
            btnAgregar.TabIndex = 6;
            btnAgregar.Text = "Agregar";
            btnAgregar.UseVisualStyleBackColor = true;
            btnAgregar.Click += btnAgregar_Click;
            // 
            // btnModificar
            // 
            btnModificar.Location = new Point(263, 464);
            btnModificar.Name = "btnModificar";
            btnModificar.Size = new Size(100, 45);
            btnModificar.TabIndex = 7;
            btnModificar.Text = "Modificar";
            btnModificar.UseVisualStyleBackColor = true;
            btnModificar.Click += btnModificar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.Location = new Point(400, 464);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(100, 45);
            btnEliminar.TabIndex = 8;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(529, 464);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(100, 45);
            btnActualizar.TabIndex = 9;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(649, 464);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(100, 45);
            btnVolver.TabIndex = 10;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FrmAdminBarberos
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 35, 48);
            ClientSize = new Size(884, 561);
            Controls.Add(btnVolver);
            Controls.Add(btnActualizar);
            Controls.Add(btnEliminar);
            Controls.Add(btnModificar);
            Controls.Add(btnAgregar);
            Controls.Add(txtEspecialidad);
            Controls.Add(lblEspecialidad);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(dgvBarberos);
            Controls.Add(lblTitulo);
            Name = "FrmAdminBarberos";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmAdminBarberos";
            ((System.ComponentModel.ISupportInitialize)dgvBarberos).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvBarberos;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label lblEspecialidad;
        private TextBox txtEspecialidad;
        private Button btnAgregar;
        private Button btnModificar;
        private Button btnEliminar;
        private Button btnActualizar;
        private Button btnVolver;
    }
}