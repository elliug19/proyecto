namespace RutaCircular.Tools
{
    
    public static class ParametrosSimulacion
    {
        
        public const double PasoHoras = 0.5;

        
        private const int VariacionAfluencia = 30;

        
        public static double TasaLitrosPorPersona(string zona)
        {
            return zona == "Comidas" ? 0.045 : 0.020;
        }

       
        public static double AfluenciaMedia(string zona)
        {
            return zona switch
            {
                "Comidas" => 450,
                "Baños" => 250,
                "Pasillos" => 180,
                "Parqueadero" => 100,
                _ => 50
            };
        }

        
        public static double AfluenciaSimulada(string zona, Random aleatorio)
        {
            double variacion = aleatorio.Next(-VariacionAfluencia, VariacionAfluencia + 1);
            return Math.Max(0, AfluenciaMedia(zona) + variacion);
        }
    }
}
