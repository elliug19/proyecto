namespace RutaCircular.Tools
{
    
    public static class Configuracion
    {
        public static string DirectorioDatos
        {
            get
            {
                string carpeta = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "RutaCircular");
                Directory.CreateDirectory(carpeta);
                return carpeta;
            }
        }

        public static string RutaPuntos => Path.Combine(DirectorioDatos, "PuntosRecoleccion.csv");

        public static string RutaHistorial => Path.Combine(DirectorioDatos, "HistorialRecolecciones.csv");

        public static string RutaUsuarios => Path.Combine(DirectorioDatos, "Usuarios.csv");
    }
}
