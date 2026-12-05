namespace barberia
{
    partial class FrmAdminReservas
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
            dgvReservas = new DataGridView();
            btnActualizar = new Button();
            btnCancelar = new Button();
            btnVolver = new Button();
            btnCompletar = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservas).BeginInit();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(296, 23);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(256, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Gestión de reservas";
            // 
            // dgvReservas
            // 
            dgvReservas.BackgroundColor = SystemColors.ControlLight;
            dgvReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservas.Location = new Point(50, 97);
            dgvReservas.Name = "dgvReservas";
            dgvReservas.Size = new Size(772, 337);
            dgvReservas.TabIndex = 1;
            // 
            // btnActualizar
            // 
            btnActualizar.Location = new Point(452, 468);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(126, 49);
            btnActualizar.TabIndex = 2;
            btnActualizar.Text = "Actualizar";
            btnActualizar.UseVisualStyleBackColor = true;
            btnActualizar.Click += btnActualizar_Click;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(275, 468);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(126, 49);
            btnCancelar.TabIndex = 3;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(94, 468);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(126, 49);
            btnVolver.TabIndex = 4;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // btnCompletar
            // 
            btnCompletar.Location = new Point(626, 468);
            btnCompletar.Name = "btnCompletar";
            btnCompletar.Size = new Size(126, 49);
            btnCompletar.TabIndex = 5;
            btnCompletar.Text = "Marcar como completada";
            btnCompletar.UseVisualStyleBackColor = true;
            btnCompletar.Click += btnCompletar_Click;
            // 
            // FrmAdminReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 35, 48);
            ClientSize = new Size(884, 561);
            Controls.Add(btnCompletar);
            Controls.Add(btnVolver);
            Controls.Add(btnCancelar);
            Controls.Add(btnActualizar);
            Controls.Add(dgvReservas);
            Controls.Add(lblTitulo);
            Name = "FrmAdminReservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmAdminReservas";
            ((System.ComponentModel.ISupportInitialize)dgvReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private DataGridView dgvReservas;
        private Button btnActualizar;
        private Button btnCancelar;
        private Button btnVolver;
        private Button btnCompletar;
    }
}