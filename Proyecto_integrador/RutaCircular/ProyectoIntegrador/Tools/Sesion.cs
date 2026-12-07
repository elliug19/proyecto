namespace RutaCircular.Tools
{
    
    public static class Sesion
    {
        public static string Usuario { get; private set; } = string.Empty;
        public static string Rol { get; private set; } = string.Empty;

        public static bool EsAdministrador => Rol == Autenticador.RolAdministrador;

        public static void Iniciar(string usuario, string rol)
        {
            Usuario = usuario;
            Rol = rol;
        }

        public static void Cerrar()
        {
            Usuario = string.Empty;
            Rol = string.Empty;
        }
    }
}
