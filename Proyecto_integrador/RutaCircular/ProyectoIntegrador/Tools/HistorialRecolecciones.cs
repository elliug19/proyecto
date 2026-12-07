using System.Globalization;
using System.Text;

namespace RutaCircular.Tools
{
    
    public class RegistroRecoleccion
    {
        public DateTime FechaHora { get; }
        public int IdPunto { get; }
        public string NombrePunto { get; }
        public double LitrosRecogidos { get; }
        public double HorasSimuladas { get; }

        public RegistroRecoleccion(DateTime fechaHora, int idPunto, string nombrePunto, double litrosRecogidos, double horasSimuladas)
        {
            FechaHora = fechaHora;
            IdPunto = idPunto;
            NombrePunto = nombrePunto;
            LitrosRecogidos = litrosRecogidos;
            HorasSimuladas = horasSimuladas;
        }

        public string ALineaCsv()
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:yyyy-MM-dd HH:mm:ss};{1};{2};{3:F1};{4:F1}",
                FechaHora, IdPunto, NombrePunto.Replace(";", " "), LitrosRecogidos, HorasSimuladas);
        }

        public static bool TryDesdeLineaCsv(string linea, out RegistroRecoleccion? registro)
        {
            registro = null;
            string[] p = linea.Split(';');
            if (p.Length != 5) return false;

            if (!DateTime.TryParseExact(p[0], "yyyy-MM-dd HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fecha)
                || !int.TryParse(p[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id)
                || !double.TryParse(p[3], NumberStyles.Float, CultureInfo.InvariantCulture, out double litros)
                || !double.TryParse(p[4], NumberStyles.Float, CultureInfo.InvariantCulture, out double horas))
                return false;

            registro = new RegistroRecoleccion(fecha, id, p[2], litros, horas);
            return true;
        }
    }

    
    public class HistorialRecolecciones
    {
        private const string Encabezado = "fecha_hora;id_punto;punto;litros_recogidos;horas_simuladas";

        private static HistorialRecolecciones? _compartido;

        private readonly ListaDoble<RegistroRecoleccion> _registros = new ListaDoble<RegistroRecoleccion>();
        private readonly string _ruta;

        
        public static HistorialRecolecciones Compartido => _compartido ??= new HistorialRecolecciones(Configuracion.RutaHistorial);

        public HistorialRecolecciones(string ruta)
        {
            _ruta = ruta;
            Cargar();
        }

        public int Total => _registros.Count;

        public IEnumerable<RegistroRecoleccion> Todos() => _registros.Recorrer();

        public double TotalLitros() => _registros.Recorrer().Sum(r => r.LitrosRecogidos);

        
        public bool Registrar(RegistroRecoleccion registro)
        {
            _registros.Add(registro);

            try
            {
                if (!File.Exists(_ruta))
                    File.WriteAllText(_ruta, Encabezado + Environment.NewLine, Encoding.UTF8);

                File.AppendAllText(_ruta, registro.ALineaCsv() + Environment.NewLine, Encoding.UTF8);
                return true;
            }
            catch (IOException)
            {
                return false;
            }
            catch (UnauthorizedAccessException)
            {
                return false;
            }
        }

        
        public async Task<int> ExportarAsync(string rutaDestino)
        {
           
            List<string> lineas = _registros.Recorrer().Select(r => r.ALineaCsv()).ToList();

            await Task.Run(() =>
            {
                using var escritor = new StreamWriter(rutaDestino, false, Encoding.UTF8);
                escritor.WriteLine(Encabezado);
                foreach (string linea in lineas)
                    escritor.WriteLine(linea);
            });

            return lineas.Count;
        }

        private void Cargar()
        {
            if (!File.Exists(_ruta))
                return;

            try
            {
                foreach (string linea in File.ReadLines(_ruta, Encoding.UTF8).Skip(1))
                {
                    if (RegistroRecoleccion.TryDesdeLineaCsv(linea, out RegistroRecoleccion? registro) && registro != null)
                        _registros.Add(registro);
                }
            }
            catch (IOException)
            {
                
            }
        }
    }
}
