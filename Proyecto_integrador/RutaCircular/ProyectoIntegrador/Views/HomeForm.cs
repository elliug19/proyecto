using RutaCircular.Home;
using RutaCircular.Tools;

namespace RutaCircular.Views
{
    public partial class HomeForm : Form
    {
        // Colores del tema oscuro
        private static readonly Color ColorFondo = Color.FromArgb(26, 22, 25);
        private static readonly Color ColorActivo = Color.FromArgb(42, 36, 40);
        private static readonly Color ColorAcento = Color.FromArgb(52, 211, 153);
        private static readonly Color TextoNormal = Color.FromArgb(235, 235, 235);

        private Button? _botonActivo;

        public HomeForm()
        {
            InitializeComponent();
            CargarIconos();
        }

        /// <summary>
        /// Los íconos se asignan aquí (y no en el Designer) porque se dibujan por código.
        /// </summary>
        private void CargarIconos()
        {
            picLogo.Image = IconosUI.Logo(56);
            picAvatar.Image = IconosUI.Avatar(60);
            BtMapaRutas.Image = IconosUI.Crear(IconosUI.Icono.Mapa, 36);
            BtDashboard.Image = IconosUI.Crear(IconosUI.Icono.Dashboard, 36);
            BtPuntos.Image = IconosUI.Crear(IconosUI.Icono.Puntos, 36);
            BtLogout.Image = IconosUI.Crear(IconosUI.Icono.Salir, 36);

            // "CIRCULAR" va pegado a "RUTA" sin importar la fuente del sistema
            lblMarca2.Left = lblMarca1.Right - 8;
        }

        private void HomeForm_Load(object? sender, EventArgs e)
        {
            lblUserSession.Text = $"{Sesion.Usuario}{Environment.NewLine}{Sesion.Rol}";

            // Solo el administrador puede crear, editar o eliminar puntos de recolección.
            BtPuntos.Enabled = Sesion.EsAdministrador;

            Navegar(BtMapaRutas, new ControlMapaRutas());
        }

        /// <summary>
        /// Carga dinámicamente un UserControl dentro del contenedor principal y libera el anterior
        /// (al liberarlo, cada módulo detiene su temporizador y guarda sus datos).
        /// </summary>
        public void AbrirControl(UserControl control)
        {
            foreach (Control anterior in panelContenedor.Controls.Cast<Control>().ToList())
            {
                panelContenedor.Controls.Remove(anterior);
                anterior.Dispose();
            }

            control.Dock = DockStyle.Fill;
            panelContenedor.Controls.Add(control);
            control.BringToFront();
        }

        /// <summary>Marca el botón como activo y abre el módulo correspondiente.</summary>
        private void Navegar(Button boton, UserControl control)
        {
            MarcarActivo(boton);
            AbrirControl(control);
        }

        private void MarcarActivo(Button activo)
        {
            foreach (Button b in new[] { BtMapaRutas, BtDashboard, BtPuntos })
            {
                b.BackColor = ColorFondo;
                b.ForeColor = TextoNormal;
            }

            activo.BackColor = ColorActivo;
            activo.ForeColor = Color.White;
            _botonActivo = activo;
            panelSidebar.Invalidate(true);
        }

        /// <summary>Dibuja una barra de acento a la izquierda del botón activo.</summary>
        private void Menu_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is Button b && b == _botonActivo)
            {
                using var brush = new SolidBrush(ColorAcento);
                e.Graphics.FillRectangle(brush, 0, 0, 4, b.Height);
            }
        }

        private void BtMapaRutas_Click(object? sender, EventArgs e) => Navegar(BtMapaRutas, new ControlMapaRutas());

        private void BtDashboard_Click(object? sender, EventArgs e) => Navegar(BtDashboard, new ControlDashboard());

        private void BtPuntos_Click(object? sender, EventArgs e) => Navegar(BtPuntos, new ControlPuntos());

        private void BtLogout_Click(object? sender, EventArgs e)
        {
            // Se libera el módulo abierto para que guarde sus cambios antes de cerrar la sesión.
            foreach (Control abierto in panelContenedor.Controls.Cast<Control>().ToList())
            {
                panelContenedor.Controls.Remove(abierto);
                abierto.Dispose();
            }

            Sesion.Cerrar();

            var login = new LoginForm();
            login.FormClosed += (s, args) => Application.Exit();
            login.Show();
            Hide();
        }
    }
}
