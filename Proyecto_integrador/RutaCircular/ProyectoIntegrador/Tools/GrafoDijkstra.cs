using RutaCircular.Contracts;
using RutaCircular.Domain;

namespace RutaCircular.Tools
{
    
    public class Arista
    {
        public string Destino { get; }
        public double DistanciaMetros { get; }

        public Arista(string destino, double distanciaMetros)
        {
            Destino = destino;
            DistanciaMetros = distanciaMetros;
        }
    }

    
    public class ResultadoRuta
    {
        public List<string> NodosRuta { get; } = new List<string>();
        public double DistanciaTotal { get; set; }
        public bool ExisteCamino { get; set; }
        public string DetallePasos { get; set; } = string.Empty;
    }

    
    public class GrafoDijkstra : IRutaOptimizador
    {
        
        public const string NodoOrigen = PuntoRecoleccion.NodoAcopio;

        private readonly Dictionary<string, List<Arista>> _adyacencias =
            new Dictionary<string, List<Arista>>(StringComparer.OrdinalIgnoreCase);

        public int CantidadNodos => _adyacencias.Count;

        public void AgregarNodo(string nombreNodo)
        {
            if (string.IsNullOrWhiteSpace(nombreNodo))
                throw new ArgumentException("El nombre del nodo no puede estar vacío.", nameof(nombreNodo));

            if (!_adyacencias.ContainsKey(nombreNodo))
                _adyacencias[nombreNodo] = new List<Arista>();
        }

        public void AgregarArista(string origen, string destino, double distanciaMetros, bool bidireccional = true)
        {
            if (distanciaMetros <= 0)
                throw new ArgumentOutOfRangeException(nameof(distanciaMetros), "La distancia debe ser positiva.");

            AgregarNodo(origen);
            AgregarNodo(destino);

            _adyacencias[origen].Add(new Arista(destino, distanciaMetros));
            if (bidireccional)
                _adyacencias[destino].Add(new Arista(origen, distanciaMetros));
        }

        public bool ExisteNodo(string nombreNodo)
        {
            return !string.IsNullOrEmpty(nombreNodo) && _adyacencias.ContainsKey(nombreNodo);
        }

        public IEnumerable<string> ObtenerNodos()
        {
            return _adyacencias.Keys;
        }

        
        public IEnumerable<(string Origen, string Destino, double Metros)> ObtenerAristas()
        {
            foreach (var par in _adyacencias)
            {
                foreach (var arista in par.Value)
                {
                    if (string.Compare(par.Key, arista.Destino, StringComparison.OrdinalIgnoreCase) < 0)
                        yield return (par.Key, arista.Destino, arista.DistanciaMetros);
                }
            }
        }

        
        public ResultadoRuta CalcularRutaMasCorta(string origen, string destino)
        {
            var resultado = new ResultadoRuta();

            if (!ExisteNodo(origen) || !ExisteNodo(destino))
            {
                resultado.DetallePasos = "El origen o el destino no existen en el grafo.";
                return resultado;
            }

            var distancias = new Dictionary<string, double>(StringComparer.OrdinalIgnoreCase);
            var previos = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            var visitados = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (string nodo in _adyacencias.Keys)
            {
                distancias[nodo] = double.PositiveInfinity;
                previos[nodo] = null;
            }
            distancias[origen] = 0;

            var pendientes = new MinHeap<(double Distancia, string Nodo)>(
                (a, b) => a.Distancia.CompareTo(b.Distancia));
            pendientes.Encolar((0, origen));

            var pasos = new List<string>
            {
                $"Dijkstra desde '{origen}' hacia '{destino}':",
                $"Distancia inicial a '{origen}' = 0 m; los demás nodos = infinito."
            };

            while (!pendientes.EstaVacio)
            {
                var (distanciaActual, actual) = pendientes.Desencolar();

                if (!visitados.Add(actual))
                    continue; 

                if (actual.Equals(destino, StringComparison.OrdinalIgnoreCase))
                {
                    pasos.Add($"Destino '{destino}' alcanzado con distancia óptima de {distanciaActual:0.#} m.");
                    break;
                }

                foreach (Arista arista in _adyacencias[actual])
                {
                    if (visitados.Contains(arista.Destino))
                        continue;

                    double nueva = distanciaActual + arista.DistanciaMetros;
                    if (nueva < distancias[arista.Destino])
                    {
                        string previa = double.IsPositiveInfinity(distancias[arista.Destino])
                            ? "infinito"
                            : $"{distancias[arista.Destino]:0.#} m";
                        pasos.Add($"Relajando {actual} -> {arista.Destino}: antes {previa}, ahora {nueva:0.#} m.");

                        distancias[arista.Destino] = nueva;
                        previos[arista.Destino] = actual;
                        pendientes.Encolar((nueva, arista.Destino));
                    }
                }
            }

            if (double.IsPositiveInfinity(distancias[destino]))
            {
                pasos.Add($"No existe camino entre '{origen}' y '{destino}'.");
            }
            else
            {
                resultado.ExisteCamino = true;
                resultado.DistanciaTotal = distancias[destino];

                string? paso = destino;
                while (paso != null)
                {
                    resultado.NodosRuta.Insert(0, paso);
                    paso = previos[paso];
                }

                pasos.Add($"Ruta final: {string.Join(" -> ", resultado.NodosRuta)} (total {resultado.DistanciaTotal:0.#} m).");
            }

            resultado.DetallePasos = string.Join(Environment.NewLine, pasos);
            return resultado;
        }

        
        public static GrafoDijkstra CrearGrafoCentroComercial()
        {
            var grafo = new GrafoDijkstra();

            grafo.AgregarArista(NodoOrigen, "Pasillo Central", 40);
            grafo.AgregarArista(NodoOrigen, "Sanitarios", 70);
            grafo.AgregarArista("Pasillo Central", "Sanitarios", 20);
            grafo.AgregarArista("Pasillo Central", "Plazoleta de Comidas", 60);
            grafo.AgregarArista("Sanitarios", "Plazoleta de Comidas", 30);

            grafo.AgregarArista(NodoOrigen, "Parqueadero N1", 50);
            grafo.AgregarArista("Parqueadero N1", "Pasillo Sur", 35);
            grafo.AgregarArista("Pasillo Sur", "Plazoleta de Comidas", 45);

            return grafo;
        }
    }
}
