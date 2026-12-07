using RutaCircular.Tools;

namespace RutaCircular.Views
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            cmbRol.SelectedIndex = 0;
        }

        private void ShowPassword_CheckedChanged(object? sender, EventArgs e)
        {
            PassWord.UseSystemPasswordChar = !ShowPassword.Checked;
        }

        private void SingIn_Click(object? sender, EventArgs e)
        {
            string usuario = UserName.Text.Trim();
            string contrasena = PassWord.Text;
            string rolSeleccionado = cmbRol.SelectedItem?.ToString() ?? string.Empty;

            if (string.IsNullOrEmpty(usuario))
            {
                MessageBox.Show("Debe ingresar el nombre de usuario.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                UserName.Focus();
                return;
            }

            if (string.IsNullOrEmpty(contrasena))
            {
                MessageBox.Show("Debe ingresar la contraseña.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PassWord.Focus();
                return;
            }

            bool credencialesValidas;
            string rolReal;
            try
            {
                credencialesValidas = Autenticador.TryValidar(usuario, contrasena, out rolReal);
            }
            catch (IOException ex)
            {
                MessageBox.Show("No se pudo leer el archivo de usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Sin permiso para leer el archivo de usuarios: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!credencialesValidas || !rolReal.Equals(rolSeleccionado, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Usuario, contraseña o rol incorrectos.", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                PassWord.Clear();
                PassWord.Focus();
                return;
            }

            Sesion.Iniciar(usuario, rolReal);

            var home = new HomeForm();
            home.FormClosed += (s, args) => Application.Exit();
            home.Show();
            Hide();
        }
    }
}
