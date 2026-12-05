namespace barberia
{
    partial class FrmReservar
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
            lblServicio = new Label();
            cmbServicio = new ComboBox();
            lblBarbero = new Label();
            cmbBarbero = new ComboBox();
            lblFecha = new Label();
            dtpFecha = new DateTimePicker();
            lblHora = new Label();
            cmbHora = new ComboBox();
            btnConfirmar = new Button();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI Semibold", 26.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTitulo.ForeColor = SystemColors.ControlLightLight;
            lblTitulo.Location = new Point(243, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(306, 47);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Reservar una hora";
            // 
            // lblServicio
            // 
            lblServicio.AutoSize = true;
            lblServicio.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblServicio.ForeColor = SystemColors.ControlLightLight;
            lblServicio.Location = new Point(272, 118);
            lblServicio.Name = "lblServicio";
            lblServicio.Size = new Size(162, 21);
            lblServicio.TabIndex = 1;
            lblServicio.Text = "Selecciona un servicio";
            // 
            // cmbServicio
            // 
            cmbServicio.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbServicio.FormattingEnabled = true;
            cmbServicio.Location = new Point(272, 149);
            cmbServicio.Name = "cmbServicio";
            cmbServicio.Size = new Size(232, 23);
            cmbServicio.TabIndex = 2;
            // 
            // lblBarbero
            // 
            lblBarbero.AutoSize = true;
            lblBarbero.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblBarbero.ForeColor = SystemColors.ControlLightLight;
            lblBarbero.Location = new Point(272, 188);
            lblBarbero.Name = "lblBarbero";
            lblBarbero.Size = new Size(164, 21);
            lblBarbero.TabIndex = 3;
            lblBarbero.Text = "Selecciona un barbero";
            // 
            // cmbBarbero
            // 
            cmbBarbero.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBarbero.FormattingEnabled = true;
            cmbBarbero.Location = new Point(272, 215);
            cmbBarbero.Name = "cmbBarbero";
            cmbBarbero.Size = new Size(232, 23);
            cmbBarbero.TabIndex = 4;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblFecha.ForeColor = SystemColors.ControlLightLight;
            lblFecha.Location = new Point(272, 252);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(154, 21);
            lblFecha.TabIndex = 5;
            lblFecha.Text = "Selecciona una fecha";
            // 
            // dtpFecha
            // 
            dtpFecha.Format = DateTimePickerFormat.Short;
            dtpFecha.Location = new Point(272, 280);
            dtpFecha.Name = "dtpFecha";
            dtpFecha.Size = new Size(232, 23);
            dtpFecha.TabIndex = 6;
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblHora.ForeColor = SystemColors.ControlLightLight;
            lblHora.Location = new Point(272, 321);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(149, 21);
            lblHora.TabIndex = 7;
            lblHora.Text = "Selecciona una hora";
            // 
            // cmbHora
            // 
            cmbHora.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHora.FormattingEnabled = true;
            cmbHora.Location = new Point(272, 351);
            cmbHora.Name = "cmbHora";
            cmbHora.Size = new Size(232, 23);
            cmbHora.TabIndex = 8;
            // 
            // btnConfirmar
            // 
            btnConfirmar.Location = new Point(401, 440);
            btnConfirmar.Name = "btnConfirmar";
            btnConfirmar.Size = new Size(103, 38);
            btnConfirmar.TabIndex = 9;
            btnConfirmar.Text = "Confirmar reserva";
            btnConfirmar.UseVisualStyleBackColor = true;
            btnConfirmar.Click += btnConfirmar_Click;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(272, 440);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(103, 38);
            btnVolver.TabIndex = 10;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // FrmReservar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 35, 48);
            ClientSize = new Size(800, 516);
            Controls.Add(btnVolver);
            Controls.Add(btnConfirmar);
            Controls.Add(cmbHora);
            Controls.Add(lblHora);
            Controls.Add(dtpFecha);
            Controls.Add(lblFecha);
            Controls.Add(cmbBarbero);
            Controls.Add(lblBarbero);
            Controls.Add(cmbServicio);
            Controls.Add(lblServicio);
            Controls.Add(lblTitulo);
            Name = "FrmReservar";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EleiBarber - Reservar hora";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label lblServicio;
        private ComboBox cmbServicio;
        private Label lblBarbero;
        private ComboBox cmbBarbero;
        private Label lblFecha;
        private DateTimePicker dtpFecha;
        private Label lblHora;
        private ComboBox cmbHora;
        private Button btnConfirmar;
        private Button btnVolver;
    }
}