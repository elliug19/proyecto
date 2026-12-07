using System.Security.Cryptography;

namespace RutaCircular.Tools
{
    
    public static class Autenticador
    {
        public const string RolAdministrador = "Administrador";
        public const string RolOperario = "Operario de Aseo";

        private const int Iteraciones = 100_000;
        private const int TamanoSal = 16;
        private const int TamanoHash = 32;

        
        public static bool TryValidar(string usuario, string contrasena, out string rol)
        {
            rol = string.Empty;

            AsegurarArchivoDeUsuarios();

            foreach (string linea in File.ReadLines(Configuracion.RutaUsuarios))
            {
                string[] partes = linea.Split(';');
                if (partes.Length != 4 || !partes[0].Equals(usuario, StringComparison.OrdinalIgnoreCase))
                    continue;

                try
                {
                    byte[] sal = Convert.FromHexString(partes[1]);
                    byte[] hashGuardado = Convert.FromHexString(partes[2]);
                    byte[] hashCalculado = CalcularHash(contrasena, sal);

                    if (CryptographicOperations.FixedTimeEquals(hashGuardado, hashCalculado))
                    {
                        rol = partes[3];
                        return true;
                    }
                }
                catch (FormatException)
                {
                    
                }
            }

            return false;
        }

        private static void AsegurarArchivoDeUsuarios()
        {
            if (File.Exists(Configuracion.RutaUsuarios))
                return;

            var lineas = new[]
            {
                CrearLinea("admin", "admin123", RolAdministrador),
                CrearLinea("operario", "aseo2026", RolOperario)
            };
            File.WriteAllLines(Configuracion.RutaUsuarios, lineas);
        }

        private static string CrearLinea(string usuario, string contrasena, string rol)
        {
            byte[] sal = RandomNumberGenerator.GetBytes(TamanoSal);
            byte[] hash = CalcularHash(contrasena, sal);
            return $"{usuario};{Convert.ToHexString(sal)};{Convert.ToHexString(hash)};{rol}";
        }

        private static byte[] CalcularHash(string contrasena, byte[] sal)
        {
            return Rfc2898DeriveBytes.Pbkdf2(contrasena, sal, Iteraciones, HashAlgorithmName.SHA256, TamanoHash);
        }
    }
}
