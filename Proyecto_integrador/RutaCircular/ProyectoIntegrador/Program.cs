using RutaCircular.Views;

namespace RutaCircular
{
    internal static class Program
    {
        
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.ThreadException += (sender, e) =>
                MessageBox.Show("Ocurrió un error inesperado: " + e.Exception.Message,
                    "RUTA CIRCULAR", MessageBoxButtons.OK, MessageBoxIcon.Error);

            Application.Run(new LoginForm());
        }
    }
}
