using RutaCircular.Contracts;
using System.Globalization;

namespace RutaCircular.Domain
{
    /// <summary>
    /// Entidad que representa un punto de recolección de residuos en el centro comercial.
    /// Implementa las interfaces de la arquitectura por capas del proyecto:
    /// - IEntity&lt;int&gt;: identificador único.
    /// - IFactory&lt;PuntoRecoleccion&gt;: creación por patrón fábrica.
    /// - ISerialize&lt;PuntoRecoleccion&gt;: persistencia en archivo CSV plano (separador ';').
    /// </summary>
    public class PuntoRecoleccion : IEntity<int>, IFactory<PuntoRecoleccion>, ISerialize<PuntoRecoleccion>
    {
        /// <summary>Zona del cuarto donde se acopian los residuos (origen y destino de las rutas).</summary>
        public const string ZonaAcopio = "Acopio";

        /// <summary>Nombre del nodo del grafo que corresponde al cuarto de residuos.</summary>
        public const string NodoAcopio = "Cuarto de Residuos";

        public const double UmbralCritico = 80.0;
        public const double UmbralAlerta = 50.0;

        private const int CantidadCampos = 8;

        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Zona { get; set; }
        public string TipoResiduo { get; set; } // Orgánico, Reciclable, Ordinario
        public double CapacidadLitros { get; set; }
        public double NivelActualLitros { get; set; }
        public int CoordX { get; set; }
        public int CoordY { get; set; }

        /// <summary>Nodo del grafo donde está este punto. El cuarto de residuos usa el nodo de acopio.</summary>
        public string NodoGrafo => Zona == ZonaAcopio ? NodoAcopio : Nombre;

        public double PorcentajeLlenado
        {
            get
            {
                if (CapacidadLitros <= 0) return 0;
                return Math.Min(100.0, Math.Round((NivelActualLitros / CapacidadLitros) * 100.0, 1));
            }
        }

        public string EstadoCriticidad
        {
            get
            {
                if (PorcentajeLlenado >= UmbralCritico) return "Crítico";
                if (PorcentajeLlenado >= UmbralAlerta) return "Alerta";
                return "Normal";
            }
        }

        public PuntoRecoleccion()
        {
            Id = 0;
            Nombre = string.Empty;
            Zona = string.Empty;
            TipoResiduo = "Ordinario";
            CapacidadLitros = 100.0;
            NivelActualLitros = 0.0;
            CoordX = 50;
            CoordY = 50;
        }

        public static PuntoRecoleccion Create()
        {
            return new PuntoRecoleccion();
        }

        public static PuntoRecoleccion Create(string textCsv)
        {
            return Deserialize(textCsv);
        }

        public static PuntoRecoleccion CrearPunto(int id, string nombre, string zona, string tipoResiduo,
            double capacidad, double nivelActual, int x, int y)
        {
            return new PuntoRecoleccion
            {
                Id = id,
                Nombre = nombre,
                Zona = zona,
                TipoResiduo = tipoResiduo,
                CapacidadLitros = capacidad,
                NivelActualLitros = nivelActual,
                CoordX = x,
                CoordY = y
            };
        }

        /// <summary>
        /// Revisa las reglas de negocio del punto. Devuelve el mensaje de error o null si es válido.
        /// </summary>
        public string? Validar()
        {
            if (Id <= 0) return "El Id debe ser un entero positivo.";
            if (string.IsNullOrWhiteSpace(Nombre)) return "El nombre no puede estar vacío.";
            if (string.IsNullOrWhiteSpace(Zona)) return "La zona no puede estar vacía.";
            if (CapacidadLitros <= 0) return "La capacidad debe ser mayor que cero.";
            if (NivelActualLitros < 0) return "El nivel actual no puede ser negativo.";
            if (NivelActualLitros > CapacidadLitros) return "El nivel actual no puede superar la capacidad.";
            if (CoordX < 0 || CoordY < 0) return "Las coordenadas no pueden ser negativas.";
            return null;
        }

        /// <summary>
        /// Convierte una línea CSV en un punto. Lanza FormatException con un mensaje claro si la línea
        /// está dañada, para que la capa de persistencia pueda omitirla sin detener el programa.
        /// </summary>
        public static PuntoRecoleccion Deserialize(string textSCV)
        {
            string[] partes = textSCV.Split(';');
            if (partes.Length != CantidadCampos)
                throw new FormatException($"Se esperaban {CantidadCampos} campos y llegaron {partes.Length}.");

            if (!int.TryParse(partes[0].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
                throw new FormatException("El Id no es un entero válido.");
            if (!double.TryParse(partes[4].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double capacidad))
                throw new FormatException("La capacidad no es un número válido.");
            if (!double.TryParse(partes[5].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double nivel))
                throw new FormatException("El nivel actual no es un número válido.");
            if (!int.TryParse(partes[6].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int x))
                throw new FormatException("La coordenada X no es un entero válido.");
            if (!int.TryParse(partes[7].Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int y))
                throw new FormatException("La coordenada Y no es un entero válido.");

            var punto = CrearPunto(id, partes[1].Trim(), partes[2].Trim(), partes[3].Trim(), capacidad, nivel, x, y);

            string? error = punto.Validar();
            if (error != null)
                throw new FormatException(error);

            return punto;
        }

        public static string Serialize(PuntoRecoleccion obj)
        {
            return string.Format(CultureInfo.InvariantCulture,
                "{0};{1};{2};{3};{4:F1};{5:F1};{6};{7}",
                obj.Id,
                obj.Nombre.Replace(";", " "),
                obj.Zona.Replace(";", " "),
                obj.TipoResiduo.Replace(";", " "),
                obj.CapacidadLitros,
                obj.NivelActualLitros,
                obj.CoordX,
                obj.CoordY);
        }

        public override string ToString()
        {
            return $"[{Id}] {Nombre} ({Zona}) - {TipoResiduo}: {NivelActualLitros:F1}/{CapacidadLitros:F1} L ({PorcentajeLlenado}%)";
        }
    }
}
