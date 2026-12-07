namespace RutaCircular.Views
{
    partial class LoginForm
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
            panelFondo = new Panel();
            panelTarjeta = new Panel();
            lblLogo = new Label();
            lblTitulo = new Label();
            lblSubtitulo = new Label();
            lblUser = new Label();
            UserName = new TextBox();
            lblPass = new Label();
            PassWord = new TextBox();
            ShowPassword = new CheckBox();
            lblRol = new Label();
            cmbRol = new ComboBox();
            SingIn = new Button();
            panelFondo.SuspendLayout();
            panelTarjeta.SuspendLayout();
            SuspendLayout();
            // 
            // panelFondo
            // 
            panelFondo.BackColor = Color.FromArgb(15, 23, 42);
            panelFondo.Controls.Add(panelTarjeta);
            panelFondo.Dock = DockStyle.Fill;
            panelFondo.Location = new Point(0, 0);
            panelFondo.Margin = new Padding(3, 4, 3, 4);
            panelFondo.Name = "panelFondo";
            panelFondo.Size = new Size(571, 747);
            panelFondo.TabIndex = 0;
            // 
            // panelTarjeta
            // 
            panelTarjeta.BackColor = Color.White;
            panelTarjeta.BorderStyle = BorderStyle.FixedSingle;
            panelTarjeta.Controls.Add(lblLogo);
            panelTarjeta.Controls.Add(lblTitulo);
            panelTarjeta.Controls.Add(lblSubtitulo);
            panelTarjeta.Controls.Add(lblUser);
            panelTarjeta.Controls.Add(UserName);
            panelTarjeta.Controls.Add(lblPass);
            panelTarjeta.Controls.Add(PassWord);
            panelTarjeta.Controls.Add(ShowPassword);
            panelTarjeta.Controls.Add(lblRol);
            panelTarjeta.Controls.Add(cmbRol);
            panelTarjeta.Controls.Add(SingIn);
            panelTarjeta.Location = new Point(57, 40);
            panelTarjeta.Margin = new Padding(3, 4, 3, 4);
            panelTarjeta.Name = "panelTarjeta";
            panelTarjeta.Padding = new Padding(29, 33, 29, 33);
            panelTarjeta.Size = new Size(457, 666);
            panelTarjeta.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.Font = new Font("Segoe UI", 32F);
            lblLogo.Location = new Point(1, 20);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(455, 73);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "♻️";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblTitulo
            // 
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.FromArgb(15, 23, 42);
            lblTitulo.Location = new Point(0, 93);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(455, 40);
            lblTitulo.TabIndex = 1;
            lblTitulo.Text = "RUTA CIRCULAR";
            lblTitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.FromArgb(100, 116, 139);
            lblSubtitulo.Location = new Point(0, 133);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(455, 27);
            lblSubtitulo.TabIndex = 2;
            lblSubtitulo.Text = "Gestión de Residuos y Rutas · Centro Comercial";
            lblSubtitulo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblUser.ForeColor = Color.FromArgb(51, 65, 85);
            lblUser.Location = new Point(40, 180);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(144, 20);
            lblUser.TabIndex = 3;
            lblUser.Text = "Nombre de Usuario";
            // 
            // UserName
            // 
            UserName.BackColor = Color.FromArgb(248, 250, 252);
            UserName.BorderStyle = BorderStyle.FixedSingle;
            UserName.Font = new Font("Segoe UI", 10.5F);
            UserName.Location = new Point(40, 207);
            UserName.Margin = new Padding(3, 4, 3, 4);
            UserName.Name = "UserName";
            UserName.Size = new Size(377, 31);
            UserName.TabIndex = 4;
            UserName.Text = "admin";
            // 
            // lblPass
            // 
            lblPass.AutoSize = true;
            lblPass.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblPass.ForeColor = Color.FromArgb(51, 65, 85);
            lblPass.Location = new Point(40, 260);
            lblPass.Name = "lblPass";
            lblPass.Size = new Size(86, 20);
            lblPass.TabIndex = 5;
            lblPass.Text = "Contraseña";
            // 
            // PassWord
            // 
            PassWord.BackColor = Color.FromArgb(248, 250, 252);
            PassWord.BorderStyle = BorderStyle.FixedSingle;
            PassWord.Font = new Font("Segoe UI", 10.5F);
            PassWord.Location = new Point(40, 287);
            PassWord.Margin = new Padding(3, 4, 3, 4);
            PassWord.Name = "PassWord";
            PassWord.Size = new Size(377, 31);
            PassWord.TabIndex = 6;
            PassWord.UseSystemPasswordChar = true;
            // 
            // ShowPassword
            // 
            ShowPassword.AutoSize = true;
            ShowPassword.Font = new Font("Segoe UI", 8.5F);
            ShowPassword.ForeColor = Color.FromArgb(100, 116, 139);
            ShowPassword.Location = new Point(40, 331);
            ShowPassword.Margin = new Padding(3, 4, 3, 4);
            ShowPassword.Name = "ShowPassword";
            ShowPassword.Size = new Size(158, 24);
            ShowPassword.TabIndex = 7;
            ShowPassword.Text = "Mostrar contraseña";
            ShowPassword.UseVisualStyleBackColor = true;
            ShowPassword.CheckedChanged += ShowPassword_CheckedChanged;
            // 
            // lblRol
            // 
            lblRol.AutoSize = true;
            lblRol.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            lblRol.ForeColor = Color.FromArgb(51, 65, 85);
            lblRol.Location = new Point(40, 373);
            lblRol.Name = "lblRol";
            lblRol.Size = new Size(112, 20);
            lblRol.TabIndex = 8;
            lblRol.Text = "Rol del Sistema";
            // 
            // cmbRol
            // 
            cmbRol.BackColor = Color.FromArgb(248, 250, 252);
            cmbRol.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRol.Font = new Font("Segoe UI", 10F);
            cmbRol.FormattingEnabled = true;
            cmbRol.Items.AddRange(new object[] { "Administrador", "Operario de Aseo" });
            cmbRol.Location = new Point(40, 400);
            cmbRol.Margin = new Padding(3, 4, 3, 4);
            cmbRol.Name = "cmbRol";
            cmbRol.Size = new Size(377, 31);
            cmbRol.TabIndex = 9;
            // 
            // SingIn
            // 
            SingIn.BackColor = Color.FromArgb(5, 150, 105);
            SingIn.Cursor = Cursors.Hand;
            SingIn.FlatAppearance.BorderSize = 0;
            SingIn.FlatStyle = FlatStyle.Flat;
            SingIn.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            SingIn.ForeColor = Color.White;
            SingIn.Location = new Point(40, 467);
            SingIn.Margin = new Padding(3, 4, 3, 4);
            SingIn.Name = "SingIn";
            SingIn.Size = new Size(377, 59);
            SingIn.TabIndex = 10;
            SingIn.Text = "Iniciar Sesión ➜";
            SingIn.UseVisualStyleBackColor = false;
            SingIn.Click += SingIn_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(15, 23, 42);
            ClientSize = new Size(571, 747);
            Controls.Add(panelFondo);
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "LoginForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inicio de Sesión · RUTA CIRCULAR";
            panelFondo.ResumeLayout(false);
            panelTarjeta.ResumeLayout(false);
            panelTarjeta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelFondo;
        private Panel panelTarjeta;
        private Label lblLogo;
        private Label lblTitulo;
        private Label lblSubtitulo;
        private Label lblUser;
        private TextBox UserName;
        private Label lblPass;
        private TextBox PassWord;
        private CheckBox ShowPassword;
        private Label lblRol;
        private ComboBox cmbRol;
        private Button SingIn;
    }
}
