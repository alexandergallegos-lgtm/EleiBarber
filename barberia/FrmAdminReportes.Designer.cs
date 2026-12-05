namespace barberia
{
    partial class FrmAdminReportes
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
            lblTotalReservas = new Label();
            lblPendientes = new Label();
            lblCompletadas = new Label();
            lblCanceladas = new Label();
            lblIngresos = new Label();
            btnActualizar = new Button();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(276, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(314, 40);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Reportes de EleiBarber";
            // 
            // lblTotalReservas
            // 
            lblTotalReservas.AutoSize = true;
            lblTotalReservas.Font = new Font("Segoe UI", 14.25F);
            lblTotalReservas.ForeColor = SystemColors.ControlLightLight;
            lblTotalReservas.Location = new Point(253, 103);
            lblTotalReservas.Name = "lblTotalReservas";
            lblTotalReservas.Size = new Size(156, 25);
            lblTotalReservas.TabIndex = 1;
            lblTotalReservas.Text = "Total de reservas:";
            // 
            // lblPendientes
            // 
            lblPendientes.AutoSize = true;
            lblPendientes.Font = new Font("Segoe UI", 14.25F);
            lblPendientes.ForeColor = SystemColors.ControlLightLight;
            lblPendientes.Location = new Point(253, 134);
            lblPendientes.Name = "lblPendientes";
            lblPendientes.Size = new Size(108, 25);
            lblPendientes.TabIndex = 2;
            lblPendientes.Text = "Pendientes:";
            // 
            // lblCompletadas
            // 
            lblCompletadas.AutoSize = true;
            lblCompletadas.Font = new Font("Segoe UI", 14.25F);
            lblCompletadas.ForeColor = SystemColors.ControlLightLight;
            lblCompletadas.Location = new Point(253, 166);
            lblCompletadas.Name = "lblCompletadas";
            lblCompletadas.Size = new Size(126, 25);
            lblCompletadas.TabIndex = 3;
            lblCompletadas.Text = "Completadas:";
            // 
            // lblCanceladas
            // 
            lblCanceladas.AutoSize = true;
            lblCanceladas.Font = new Font("Segoe UI", 14.25F);
            lblCanceladas.ForeColor = SystemColors.ControlLightLight;
            lblCanceladas.Location = new Point(253, 206);
            lblCanceladas.Name = "lblCanceladas";
            lblCanceladas.Size = new Size(112, 25);
            lblCanceladas.TabIndex = 4;
            lblCanceladas.Text = "Canceladas:";
            // 
            // lblIngresos
            // 
            lblIngresos.AutoSize = true;
            lblIngresos.Font = new Font("Segoe UI", 14.25F);
            lblIngresos.ForeColor = SystemColors.ControlLightLight;
            lblIngresos.Location = new Point(253, 241);
            lblIngresos.Name = "lblIngresos";
            lblIngresos.Size = new Size(87, 25);
            lblIngresos.TabIndex = 5;
            lblIngresos.Text = "Ingresos:";
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(211, 380);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(119, 31);
            btnActualizar.TabIndex = 6;
            btnActualizar.Text = "Actualizar reportes";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(471, 380);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(119, 31);
            btnVolver.TabIndex = 7;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FrmAdminReportes
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 35, 48);
            ClientSize = new Size(884, 561);
            Controls.Add(btnVolver);
            Controls.Add(btnActualizar);
            Controls.Add(lblIngresos);
            Controls.Add(lblCanceladas);
            Controls.Add(lblCompletadas);
            Controls.Add(lblPendientes);
            Controls.Add(lblTotalReservas);
            Controls.Add(lblTitulo);
            Name = "FrmAdminReportes";
            Text = "FrmAdminReportes";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblTotalReservas;
        private Label lblPendientes;
        private Label lblCompletadas;
        private Label lblCanceladas;
        private Label lblIngresos;
        private Button btnActualizar;
        private Button btnVolver;
    }
}