namespace barberia
{
    partial class FrmRegistro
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
            pnlRegistro = new Panel();
            btnVolver = new Button();
            btnRegistrar = new Button();
            label1 = new Label();
            txtConfirmarContraseña = new TextBox();
            lblConfirmarContraseña = new Label();
            txtContrasena = new TextBox();
            lblContraseña = new Label();
            txtCorreo = new TextBox();
            lblCorreo = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            pnlRegistro.SuspendLayout();
            SuspendLayout();
            // 
            // pnlRegistro
            // 
            pnlRegistro.BackColor = Color.White;
            pnlRegistro.Controls.Add(btnVolver);
            pnlRegistro.Controls.Add(btnRegistrar);
            pnlRegistro.Controls.Add(label1);
            pnlRegistro.Controls.Add(txtConfirmarContraseña);
            pnlRegistro.Controls.Add(lblConfirmarContraseña);
            pnlRegistro.Controls.Add(txtContrasena);
            pnlRegistro.Controls.Add(lblContraseña);
            pnlRegistro.Controls.Add(txtCorreo);
            pnlRegistro.Controls.Add(lblCorreo);
            pnlRegistro.Controls.Add(txtNombre);
            pnlRegistro.Controls.Add(lblNombre);
            pnlRegistro.Location = new Point(54, 12);
            pnlRegistro.Name = "pnlRegistro";
            pnlRegistro.Size = new Size(380, 450);
            pnlRegistro.TabIndex = 0;
            // 
            // btnVolver
            // 
            btnVolver.Location = new Point(135, 377);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(84, 29);
            btnVolver.TabIndex = 10;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Location = new Point(112, 328);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(129, 43);
            btnRegistrar.TabIndex = 9;
            btnRegistrar.Text = "Registrarse";
            btnRegistrar.UseVisualStyleBackColor = true;
            btnRegistrar.Click += btnRegistrar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(100, 24);
            label1.Name = "label1";
            label1.Size = new Size(158, 32);
            label1.TabIndex = 8;
            label1.Text = "Crear Cuenta";
            // 
            // txtConfirmarContraseña
            // 
            txtConfirmarContraseña.Location = new Point(55, 280);
            txtConfirmarContraseña.Name = "txtConfirmarContraseña";
            txtConfirmarContraseña.Size = new Size(247, 23);
            txtConfirmarContraseña.TabIndex = 7;
            // 
            // lblConfirmarContraseña
            // 
            lblConfirmarContraseña.AutoSize = true;
            lblConfirmarContraseña.Location = new Point(55, 262);
            lblConfirmarContraseña.Name = "lblConfirmarContraseña";
            lblConfirmarContraseña.Size = new Size(122, 15);
            lblConfirmarContraseña.TabIndex = 6;
            lblConfirmarContraseña.Text = "Confirmar contraseña";
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(55, 224);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(247, 23);
            txtContrasena.TabIndex = 5;
            // 
            // lblContraseña
            // 
            lblContraseña.AutoSize = true;
            lblContraseña.Location = new Point(55, 206);
            lblContraseña.Name = "lblContraseña";
            lblContraseña.Size = new Size(67, 15);
            lblContraseña.TabIndex = 4;
            lblContraseña.Text = "Contraseña";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(55, 171);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(247, 23);
            txtCorreo.TabIndex = 3;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(55, 153);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(105, 15);
            lblCorreo.TabIndex = 2;
            lblCorreo.Text = "Correo electrónico";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(55, 112);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(247, 23);
            txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(55, 94);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(105, 15);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre completo";
            // 
            // FrmRegistro
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 35, 48);
            ClientSize = new Size(484, 474);
            Controls.Add(pnlRegistro);
            Name = "FrmRegistro";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EleiBarber - Crear cuenta";
            pnlRegistro.ResumeLayout(false);
            pnlRegistro.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlRegistro;
        private TextBox txtContrasena;
        private Label lblContraseña;
        private TextBox txtCorreo;
        private Label lblCorreo;
        private TextBox txtNombre;
        private Label lblNombre;
        private Button btnVolver;
        private Button btnRegistrar;
        private Label label1;
        private TextBox txtConfirmarContraseña;
        private Label lblConfirmarContraseña;
    }
}