namespace barberia
{
    partial class FrmCliente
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
            pnlMenu = new Panel();
            pnlContenido = new Panel();
            pnlReserva = new Panel();
            label3 = new Label();
            label2 = new Label();
            btnReservar = new Button();
            lblSubtitulo = new Label();
            lblBienvenida = new Label();
            btnInicio = new Button();
            label1 = new Label();
            btnMisReservas = new Button();
            btnCerrarSesion = new Button();
            pnlMenu.SuspendLayout();
            pnlContenido.SuspendLayout();
            pnlReserva.SuspendLayout();
            SuspendLayout();
            // 
            // pnlMenu
            // 
            pnlMenu.BackColor = Color.FromArgb(22, 27, 37);
            pnlMenu.Controls.Add(pnlContenido);
            pnlMenu.Location = new Point(190, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(794, 613);
            pnlMenu.TabIndex = 0;
            // 
            // pnlContenido
            // 
            pnlContenido.BackColor = Color.FromArgb(30, 35, 48);
            pnlContenido.Controls.Add(pnlReserva);
            pnlContenido.Controls.Add(lblSubtitulo);
            pnlContenido.Controls.Add(lblBienvenida);
            pnlContenido.Dock = DockStyle.Right;
            pnlContenido.Location = new Point(529, 0);
            pnlContenido.Name = "pnlContenido";
            pnlContenido.Size = new Size(265, 613);
            pnlContenido.TabIndex = 5;
            // 
            // pnlReserva
            // 
            pnlReserva.BackColor = Color.FromArgb(45, 52, 68);
            pnlReserva.Controls.Add(label3);
            pnlReserva.Controls.Add(label2);
            pnlReserva.Controls.Add(btnReservar);
            pnlReserva.Location = new Point(33, 162);
            pnlReserva.Name = "pnlReserva";
            pnlReserva.Size = new Size(200, 323);
            pnlReserva.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlLightLight;
            label3.Location = new Point(19, 13);
            label3.Name = "label3";
            label3.Size = new Size(166, 30);
            label3.TabIndex = 4;
            label3.Text = "Reserva tu hora";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ControlLightLight;
            label2.Location = new Point(29, 53);
            label2.Name = "label2";
            label2.Size = new Size(146, 30);
            label2.TabIndex = 3;
            label2.Text = "        Elige tu servicio \r\ny agenda tu próxima visita";
            // 
            // btnReservar
            // 
            btnReservar.Location = new Point(46, 174);
            btnReservar.Name = "btnReservar";
            btnReservar.Size = new Size(102, 47);
            btnReservar.TabIndex = 2;
            btnReservar.Text = "Reservar hora";
            btnReservar.UseVisualStyleBackColor = true;
            btnReservar.Click += btnReservar_Click;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubtitulo.ForeColor = SystemColors.ControlLightLight;
            lblSubtitulo.Location = new Point(47, 67);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(174, 40);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Reserva tu próxima visita\r\n   y luce tu mejor estilo \r\n";
            // 
            // lblBienvenida
            // 
            lblBienvenida.AutoSize = true;
            lblBienvenida.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBienvenida.ForeColor = SystemColors.ControlLightLight;
            lblBienvenida.Location = new Point(19, 31);
            lblBienvenida.Name = "lblBienvenida";
            lblBienvenida.Size = new Size(234, 25);
            lblBienvenida.TabIndex = 0;
            lblBienvenida.Text = "¡Bienvenido a EleiBarber!";
            // 
            // btnInicio
            // 
            btnInicio.Location = new Point(35, 143);
            btnInicio.Name = "btnInicio";
            btnInicio.Size = new Size(102, 47);
            btnInicio.TabIndex = 0;
            btnInicio.Text = "Inicio";
            btnInicio.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = SystemColors.ControlLightLight;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(154, 37);
            label1.TabIndex = 1;
            label1.Text = "ELeiBarber";
            // 
            // btnMisReservas
            // 
            btnMisReservas.Location = new Point(35, 215);
            btnMisReservas.Name = "btnMisReservas";
            btnMisReservas.Size = new Size(102, 47);
            btnMisReservas.TabIndex = 3;
            btnMisReservas.Text = "Mis Reservas";
            btnMisReservas.UseVisualStyleBackColor = true;
            btnMisReservas.Click += btnMisReservas_Click;
            // 
            // btnCerrarSesion
            // 
            btnCerrarSesion.Location = new Point(35, 564);
            btnCerrarSesion.Name = "btnCerrarSesion";
            btnCerrarSesion.Size = new Size(102, 22);
            btnCerrarSesion.TabIndex = 4;
            btnCerrarSesion.Text = "Cerrar sesión";
            btnCerrarSesion.UseVisualStyleBackColor = true;
            btnCerrarSesion.Click += btnCerrarSesion_Click;
            // 
            // FrmCliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(30, 35, 48);
            ClientSize = new Size(984, 611);
            Controls.Add(pnlMenu);
            Controls.Add(btnCerrarSesion);
            Controls.Add(btnInicio);
            Controls.Add(btnMisReservas);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FrmCliente";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EleiBarber - Portal del cliente";
            pnlMenu.ResumeLayout(false);
            pnlContenido.ResumeLayout(false);
            pnlContenido.PerformLayout();
            pnlReserva.ResumeLayout(false);
            pnlReserva.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel pnlMenu;
        private Label label1;
        private Button btnInicio;
        private Button btnReservar;
        private Button btnMisReservas;
        private Button btnCerrarSesion;
        private Panel pnlContenido;
        private Label lblSubtitulo;
        private Label lblBienvenida;
        private Panel pnlReserva;
        private Label label3;
        private Label label2;
    }
}