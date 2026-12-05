namespace barberia
{
    partial class FrmMisReservas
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
            dgvMisReservas = new DataGridView();
            btnCancelar = new Button();
            btnVolver = new Button();
            lblTitulo = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvMisReservas).BeginInit();
            SuspendLayout();
            // 
            // dgvMisReservas
            // 
            dgvMisReservas.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMisReservas.Location = new Point(112, 134);
            dgvMisReservas.Name = "dgvMisReservas";
            dgvMisReservas.Size = new Size(635, 200);
            dgvMisReservas.TabIndex = 0;
            // 
            // btnCancelar
            // 
            btnCancelar.Location = new Point(180, 408);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(144, 45);
            btnCancelar.TabIndex = 1;
            btnCancelar.Text = "Cancelar reserva";
            btnCancelar.UseVisualStyleBackColor = true;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(537, 408);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(142, 49);
            btnVolver.TabIndex = 2;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(358, 30);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(188, 40);
            lblTitulo.TabIndex = 3;
            lblTitulo.Text = "Mis Reservas";
            // 
            // FrmMisReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 35, 48);
            ClientSize = new Size(884, 561);
            Controls.Add(lblTitulo);
            Controls.Add(btnVolver);
            Controls.Add(btnCancelar);
            Controls.Add(dgvMisReservas);
            Name = "FrmMisReservas";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmMisReservas";
            ((System.ComponentModel.ISupportInitialize)dgvMisReservas).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvMisReservas;
        private Button btnCancelar;
        private Button btnVolver;
        private Label lblTitulo;
    }
}