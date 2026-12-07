namespace RutaCircular.Tools
{
    public static class ModeloMatematico
    {
       
        public static double GeneracionResiduos(double afluenciaPersonasHora, double horasTranscurridas, double tasaGeneracionPorPersona)
        {
            if (afluenciaPersonasHora < 0 || horasTranscurridas < 0 || tasaGeneracionPorPersona < 0)
                return 0;

            return tasaGeneracionPorPersona * afluenciaPersonasHora * horasTranscurridas;
        }

        
        public static double CapacidadContenedorCilindricoLitros(double radioMetros, double alturaMetros)
        {
            double volumenM3 = Math.PI * radioMetros * radioMetros * alturaMetros;
            return Math.Round(volumenM3 * 1000.0, 1);
        }

        
        public static double CapacidadContenedorRectangularLitros(double largoMetros, double anchoMetros, double altoMetros)
        {
            double volumenM3 = largoMetros * anchoMetros * altoMetros;
            return Math.Round(volumenM3 * 1000.0, 1);
        }

        
        public static double IntegralGeneracionTemporal(double k, Func<double, double> afluencia, double horasTotales, int n)
        {
            ValidarSubdivisiones(n);
            if (horasTotales < 0) throw new ArgumentOutOfRangeException(nameof(horasTotales));

            double dt = horasTotales / n;
            double suma = 0;
            for (int i = 0; i < n; i++)
            {
                double tMedio = (i + 0.5) * dt;
                suma += k * afluencia(tMedio) * dt;
            }
            return suma;
        }

        
        public static double IntegralDobleRectangulo(Func<double, double, double> f,
            double x0, double x1, double y0, double y1, int nx, int ny)
        {
            ValidarSubdivisiones(nx);
            ValidarSubdivisiones(ny);

            double dx = (x1 - x0) / nx;
            double dy = (y1 - y0) / ny;
            double suma = 0;

            for (int i = 0; i < nx; i++)
            {
                double x = x0 + (i + 0.5) * dx;
                for (int j = 0; j < ny; j++)
                {
                    double y = y0 + (j + 0.5) * dy;
                    suma += f(x, y) * dx * dy;
                }
            }
            return suma;
        }

        
        public static double GeneracionAcumuladaZona(double k, Func<double, double, double, double> densidad,
            double x0, double x1, double y0, double y1, double horasTotales, int nx, int ny, int nt)
        {
            ValidarSubdivisiones(nt);

            double dt = horasTotales / nt;
            double suma = 0;
            for (int m = 0; m < nt; m++)
            {
                double t = (m + 0.5) * dt;
                double afluenciaZona = IntegralDobleRectangulo((x, y) => densidad(x, y, t), x0, x1, y0, y1, nx, ny);
                suma += k * afluenciaZona * dt;
            }
            return suma;
        }

        
        public static double VolumenCilindroIntegralTripleLitros(double radioMetros, double alturaMetros,
            int nr = 20, int nTheta = 20, int nz = 20)
        {
            ValidarSubdivisiones(nr);
            ValidarSubdivisiones(nTheta);
            ValidarSubdivisiones(nz);

            double dr = radioMetros / nr;
            double dTheta = 2 * Math.PI / nTheta;
            double dz = alturaMetros / nz;
            double volumenM3 = 0;

            for (int i = 0; i < nr; i++)
            {
                double r = (i + 0.5) * dr;
                for (int j = 0; j < nTheta; j++)
                {
                    for (int k = 0; k < nz; k++)
                    {
                        volumenM3 += r * dr * dTheta * dz; 
                    }
                }
            }
            return volumenM3 * 1000.0;
        }

        
        public static double AfluenciaEjemplo(double horas)
        {
            return 450 + 100 * Math.Sin(Math.PI * horas / 6.0);
        }

       
        public static double IntegralEjemploAnalitica(double k, double horasTotales)
        {
            return k * (450 * horasTotales + 100 * (6.0 / Math.PI) * (1 - Math.Cos(Math.PI * horasTotales / 6.0)));
        }

        
        public static double CalcularEficienciaRecorrido(double distanciaPriorizada, double distanciaFija)
        {
            if (distanciaFija <= 0) return 0;
            return Math.Round((1.0 - distanciaPriorizada / distanciaFija) * 100.0, 1);
        }

        private static void ValidarSubdivisiones(int n)
        {
            if (n <= 0)
                throw new ArgumentOutOfRangeException(nameof(n), "El número de subdivisiones debe ser positivo.");
        }
    }
}
