namespace barberia
{
    partial class FrmLogin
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
            pnlLogin = new Panel();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnIngresar = new Button();
            btnRegistrarse = new Button();
            txtContrasena = new TextBox();
            txtCorreo = new TextBox();
            cmbTipoUsuario = new ComboBox();
            lblIniciar = new Label();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            pnlLogin.SuspendLayout();
            SuspendLayout();
            // 
            // pnlLogin
            // 
            pnlLogin.BackColor = Color.White;
            pnlLogin.Controls.Add(label3);
            pnlLogin.Controls.Add(label2);
            pnlLogin.Controls.Add(label1);
            pnlLogin.Controls.Add(btnIngresar);
            pnlLogin.Controls.Add(btnRegistrarse);
            pnlLogin.Controls.Add(txtContrasena);
            pnlLogin.Controls.Add(txtCorreo);
            pnlLogin.Controls.Add(cmbTipoUsuario);
            pnlLogin.Controls.Add(lblIniciar);
            pnlLogin.Controls.Add(lblSubtitulo);
            pnlLogin.Controls.Add(lblTitulo);
            pnlLogin.Location = new Point(237, 83);
            pnlLogin.Name = "pnlLogin";
            pnlLogin.Size = new Size(400, 400);
            pnlLogin.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(78, 122);
            label3.Name = "label3";
            label3.Size = new Size(88, 15);
            label3.TabIndex = 10;
            label3.Text = "Tipo de usuario";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(78, 226);
            label2.Name = "label2";
            label2.Size = new Size(67, 15);
            label2.TabIndex = 9;
            label2.Text = "Contraseña";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(78, 173);
            label1.Name = "label1";
            label1.Size = new Size(105, 15);
            label1.TabIndex = 8;
            label1.Text = "Correo electrónico";
            // 
            // btnIngresar
            // 
            btnIngresar.Location = new Point(78, 288);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(243, 35);
            btnIngresar.TabIndex = 7;
            btnIngresar.Text = "Iniciar sesión";
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // btnRegistrarse
            // 
            btnRegistrarse.Location = new Point(111, 329);
            btnRegistrarse.Name = "btnRegistrarse";
            btnRegistrarse.Size = new Size(173, 36);
            btnRegistrarse.TabIndex = 6;
            btnRegistrarse.Text = "Registrarse como cliente";
            btnRegistrarse.UseVisualStyleBackColor = true;
            btnRegistrarse.Click += btnRegistrarse_Click;
            // 
            // txtContrasena
            // 
            txtContrasena.Location = new Point(78, 244);
            txtContrasena.Name = "txtContrasena";
            txtContrasena.Size = new Size(243, 23);
            txtContrasena.TabIndex = 5;
            txtContrasena.UseSystemPasswordChar = true;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(78, 191);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(243, 23);
            txtCorreo.TabIndex = 4;
            // 
            // cmbTipoUsuario
            // 
            cmbTipoUsuario.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTipoUsuario.FormattingEnabled = true;
            cmbTipoUsuario.Items.AddRange(new object[] { "Cliente", "Administrador" });
            cmbTipoUsuario.Location = new Point(78, 140);
            cmbTipoUsuario.Name = "cmbTipoUsuario";
            cmbTipoUsuario.Size = new Size(243, 23);
            cmbTipoUsuario.TabIndex = 3;
            // 
            // lblIniciar
            // 
            lblIniciar.AutoSize = true;
            lblIniciar.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblIniciar.Location = new Point(143, 80);
            lblIniciar.Name = "lblIniciar";
            lblIniciar.Size = new Size(100, 21);
            lblIniciar.TabIndex = 2;
            lblIniciar.Text = "Iniciar sesión";
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Location = new Point(111, 43);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(169, 15);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Sistema de Gestión de Barbería";
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitulo.Location = new Point(134, 11);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(120, 32);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "EleiBarber";
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 35, 48);
            ClientSize = new Size(884, 561);
            Controls.Add(pnlLogin);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EleiBarber - Inicio de sesión";
            pnlLogin.ResumeLayout(false);
            pnlLogin.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlLogin;
        private Label lblSubtitulo;
        private Label lblTitulo;
        private Label label1;
        private Button btnIngresar;
        private Button btnRegistrarse;
        private TextBox txtContrasena;
        private TextBox txtCorreo;
        private ComboBox cmbTipoUsuario;
        private Label lblIniciar;
        private Label label3;
        private Label label2;
    }
}