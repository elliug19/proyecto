namespace RutaCircular.Views
{
    partial class HomeForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblTitulo = new Label();
            divPerfil = new Panel();
            panelPerfil = new Panel();
            lblUserSession = new Label();
            picAvatar = new PictureBox();
            divLogo = new Panel();
            panelLogo = new Panel();
            picLogo = new PictureBox();
            lblMarca1 = new Label();
            lblMarca2 = new Label();
            divHeader = new Panel();
            panelSidebar = new Panel();
            BtMapaRutas = new Button();
            BtDashboard = new Button();
            BtPuntos = new Button();
            BtLogout = new Button();
            divSidebar = new Panel();
            panelContenedor = new Panel();
            panelHeader.SuspendLayout();
            panelPerfil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picAvatar).BeginInit();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            panelSidebar.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader  (logo | título | rol + avatar)
            // 
            panelHeader.BackColor = Color.FromArgb(26, 22, 25);
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Controls.Add(divPerfil);
            panelHeader.Controls.Add(panelPerfil);
            panelHeader.Controls.Add(divLogo);
            panelHeader.Controls.Add(panelLogo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1280, 92);
            panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            lblTitulo.Dock = DockStyle.Fill;
            lblTitulo.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Name = "lblTitulo";
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Plataforma Inteligente de Recolección de Residuos";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // divPerfil
            // 
            divPerfil.BackColor = Color.FromArgb(55, 48, 53);
            divPerfil.Dock = DockStyle.Right;
            divPerfil.Name = "divPerfil";
            divPerfil.Size = new Size(1, 92);
            divPerfil.TabIndex = 1;
            // 
            // panelPerfil
            // 
            panelPerfil.Controls.Add(lblUserSession);
            panelPerfil.Controls.Add(picAvatar);
            panelPerfil.Dock = DockStyle.Right;
            panelPerfil.Name = "panelPerfil";
            panelPerfil.Size = new Size(270, 92);
            panelPerfil.TabIndex = 2;
            // 
            // lblUserSession
            // 
            lblUserSession.Dock = DockStyle.Fill;
            lblUserSession.Font = new Font("Segoe UI", 9.5F);
            lblUserSession.ForeColor = Color.FromArgb(215, 215, 220);
            lblUserSession.Name = "lblUserSession";
            lblUserSession.TabIndex = 0;
            lblUserSession.Text = "admin\r\nAdministrador";
            lblUserSession.TextAlign = ContentAlignment.MiddleRight;
            // 
            // picAvatar
            // 
            picAvatar.BackColor = Color.FromArgb(26, 22, 25);
            picAvatar.Dock = DockStyle.Right;
            picAvatar.Name = "picAvatar";
            picAvatar.Size = new Size(84, 92);
            picAvatar.SizeMode = PictureBoxSizeMode.CenterImage;
            picAvatar.TabIndex = 1;
            picAvatar.TabStop = false;
            // 
            // divLogo
            // 
            divLogo.BackColor = Color.FromArgb(55, 48, 53);
            divLogo.Dock = DockStyle.Left;
            divLogo.Name = "divLogo";
            divLogo.Size = new Size(1, 92);
            divLogo.TabIndex = 3;
            // 
            // panelLogo
            // 
            panelLogo.Controls.Add(lblMarca2);
            panelLogo.Controls.Add(lblMarca1);
            panelLogo.Controls.Add(picLogo);
            panelLogo.Dock = DockStyle.Left;
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(270, 92);
            panelLogo.TabIndex = 4;
            // 
            // picLogo
            // 
            picLogo.Location = new Point(14, 16);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(60, 60);
            picLogo.SizeMode = PictureBoxSizeMode.CenterImage;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            // 
            // lblMarca1
            // 
            lblMarca1.AutoSize = true;
            lblMarca1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblMarca1.ForeColor = Color.White;
            lblMarca1.Location = new Point(78, 28);
            lblMarca1.Name = "lblMarca1";
            lblMarca1.TabIndex = 1;
            lblMarca1.Text = "RUTA";
            // 
            // lblMarca2
            // 
            lblMarca2.AutoSize = true;
            lblMarca2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblMarca2.ForeColor = Color.FromArgb(52, 211, 153);
            lblMarca2.Location = new Point(135, 28);
            lblMarca2.Name = "lblMarca2";
            lblMarca2.TabIndex = 2;
            lblMarca2.Text = "CIRCULAR";
            // 
            // divHeader
            // 
            divHeader.BackColor = Color.FromArgb(55, 48, 53);
            divHeader.Dock = DockStyle.Top;
            divHeader.Name = "divHeader";
            divHeader.Size = new Size(1280, 1);
            divHeader.TabIndex = 1;
            // 
            // panelSidebar
            // 
            panelSidebar.BackColor = Color.FromArgb(26, 22, 25);
            panelSidebar.Controls.Add(BtMapaRutas);
            panelSidebar.Controls.Add(BtDashboard);
            panelSidebar.Controls.Add(BtPuntos);
            panelSidebar.Controls.Add(BtLogout);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Size = new Size(271, 627);
            panelSidebar.TabIndex = 2;
            // 
            // BtMapaRutas
            // 
            BtMapaRutas.BackColor = Color.FromArgb(26, 22, 25);
            BtMapaRutas.Cursor = Cursors.Hand;
            BtMapaRutas.FlatAppearance.BorderSize = 0;
            BtMapaRutas.FlatAppearance.MouseDownBackColor = Color.FromArgb(48, 41, 46);
            BtMapaRutas.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 32, 36);
            BtMapaRutas.FlatStyle = FlatStyle.Flat;
            BtMapaRutas.Font = new Font("Segoe UI", 10F);
            BtMapaRutas.ForeColor = Color.FromArgb(235, 235, 235);
            BtMapaRutas.ImageAlign = ContentAlignment.MiddleLeft;
            BtMapaRutas.Location = new Point(0, 24);
            BtMapaRutas.Name = "BtMapaRutas";
            BtMapaRutas.Padding = new Padding(18, 0, 0, 0);
            BtMapaRutas.Size = new Size(271, 74);
            BtMapaRutas.TabIndex = 0;
            BtMapaRutas.Text = "Mapa y Rutas";
            BtMapaRutas.TextAlign = ContentAlignment.MiddleLeft;
            BtMapaRutas.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtMapaRutas.UseVisualStyleBackColor = false;
            BtMapaRutas.Click += BtMapaRutas_Click;
            BtMapaRutas.Paint += Menu_Paint;
            // 
            // BtDashboard
            // 
            BtDashboard.BackColor = Color.FromArgb(26, 22, 25);
            BtDashboard.Cursor = Cursors.Hand;
            BtDashboard.FlatAppearance.BorderSize = 0;
            BtDashboard.FlatAppearance.MouseDownBackColor = Color.FromArgb(48, 41, 46);
            BtDashboard.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 32, 36);
            BtDashboard.FlatStyle = FlatStyle.Flat;
            BtDashboard.Font = new Font("Segoe UI", 10F);
            BtDashboard.ForeColor = Color.FromArgb(235, 235, 235);
            BtDashboard.ImageAlign = ContentAlignment.MiddleLeft;
            BtDashboard.Location = new Point(0, 98);
            BtDashboard.Name = "BtDashboard";
            BtDashboard.Padding = new Padding(18, 0, 0, 0);
            BtDashboard.Size = new Size(271, 74);
            BtDashboard.TabIndex = 1;
            BtDashboard.Text = "Dashboard";
            BtDashboard.TextAlign = ContentAlignment.MiddleLeft;
            BtDashboard.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtDashboard.UseVisualStyleBackColor = false;
            BtDashboard.Click += BtDashboard_Click;
            BtDashboard.Paint += Menu_Paint;
            // 
            // BtPuntos
            // 
            BtPuntos.BackColor = Color.FromArgb(26, 22, 25);
            BtPuntos.Cursor = Cursors.Hand;
            BtPuntos.FlatAppearance.BorderSize = 0;
            BtPuntos.FlatAppearance.MouseDownBackColor = Color.FromArgb(48, 41, 46);
            BtPuntos.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 32, 36);
            BtPuntos.FlatStyle = FlatStyle.Flat;
            BtPuntos.Font = new Font("Segoe UI", 10F);
            BtPuntos.ForeColor = Color.FromArgb(235, 235, 235);
            BtPuntos.ImageAlign = ContentAlignment.MiddleLeft;
            BtPuntos.Location = new Point(0, 172);
            BtPuntos.Name = "BtPuntos";
            BtPuntos.Padding = new Padding(18, 0, 0, 0);
            BtPuntos.Size = new Size(271, 74);
            BtPuntos.TabIndex = 2;
            BtPuntos.Text = "Puntos de Recolección";
            BtPuntos.TextAlign = ContentAlignment.MiddleLeft;
            BtPuntos.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtPuntos.UseVisualStyleBackColor = false;
            BtPuntos.Click += BtPuntos_Click;
            BtPuntos.Paint += Menu_Paint;
            // 
            // BtLogout
            // 
            BtLogout.BackColor = Color.FromArgb(26, 22, 25);
            BtLogout.Cursor = Cursors.Hand;
            BtLogout.Dock = DockStyle.Bottom;
            BtLogout.FlatAppearance.BorderSize = 0;
            BtLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(48, 41, 46);
            BtLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(38, 32, 36);
            BtLogout.FlatStyle = FlatStyle.Flat;
            BtLogout.Font = new Font("Segoe UI", 10F);
            BtLogout.ForeColor = Color.FromArgb(235, 235, 235);
            BtLogout.ImageAlign = ContentAlignment.MiddleLeft;
            BtLogout.Location = new Point(0, 0);
            BtLogout.Name = "BtLogout";
            BtLogout.Padding = new Padding(18, 0, 0, 0);
            BtLogout.Size = new Size(271, 74);
            BtLogout.TabIndex = 3;
            BtLogout.Text = "Cerrar Sesión";
            BtLogout.TextAlign = ContentAlignment.MiddleLeft;
            BtLogout.TextImageRelation = TextImageRelation.ImageBeforeText;
            BtLogout.UseVisualStyleBackColor = false;
            BtLogout.Click += BtLogout_Click;
            BtLogout.Paint += Menu_Paint;
            // 
            // divSidebar
            // 
            divSidebar.BackColor = Color.FromArgb(55, 48, 53);
            divSidebar.Dock = DockStyle.Left;
            divSidebar.Name = "divSidebar";
            divSidebar.Size = new Size(1, 627);
            divSidebar.TabIndex = 3;
            // 
            // panelContenedor
            // 
            panelContenedor.BackColor = Color.FromArgb(26, 22, 25);
            panelContenedor.Dock = DockStyle.Fill;
            panelContenedor.Name = "panelContenedor";
            panelContenedor.TabIndex = 4;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(26, 22, 25);
            ClientSize = new Size(1280, 720);
            Controls.Add(panelContenedor);
            Controls.Add(divSidebar);
            Controls.Add(panelSidebar);
            Controls.Add(divHeader);
            Controls.Add(panelHeader);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(1000, 620);
            Name = "HomeForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RUTA CIRCULAR · Centro Comercial (UPC - Ingeniería de Sistemas)";
            Load += HomeForm_Load;
            panelHeader.ResumeLayout(false);
            panelPerfil.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picAvatar).EndInit();
            panelLogo.ResumeLayout(false);
            panelLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            panelSidebar.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitulo;
        private Panel divPerfil;
        private Panel panelPerfil;
        private Label lblUserSession;
        private PictureBox picAvatar;
        private Panel divLogo;
        private Panel panelLogo;
        private PictureBox picLogo;
        private Label lblMarca1;
        private Label lblMarca2;
        private Panel divHeader;
        private Panel panelSidebar;
        private Button BtMapaRutas;
        private Button BtDashboard;
        private Button BtPuntos;
        private Button BtLogout;
        private Panel divSidebar;
        private Panel panelContenedor;
    }
}
