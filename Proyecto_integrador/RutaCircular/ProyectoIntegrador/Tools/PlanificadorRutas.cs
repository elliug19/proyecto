using RutaCircular.Domain;

namespace RutaCircular.Tools
{
  
    public class PlanRuta
    {
        
        public List<string> OrdenVisita { get; } = new List<string>();

        
        public List<string> Nodos { get; } = new List<string>();

        public double DistanciaMetros { get; set; }

        
        public bool Completo { get; set; } = true;

        public List<string> Tramos { get; } = new List<string>();
    }

    
    public class PlanificadorRutas
    {
        public const double UmbralCriticoPorDefecto = 80.0;

        private readonly GrafoDijkstra _grafo;

        public PlanificadorRutas(GrafoDijkstra grafo)
        {
            _grafo = grafo ?? throw new ArgumentNullException(nameof(grafo));
        }

        
        public PlanRuta RutaFija(IEnumerable<PuntoRecoleccion> puntos)
        {
            var nodos = puntos
                .OrderBy(p => p.Id)
                .Select(p => p.NodoGrafo)
                .Where(EsDestinoValido)
                .Distinct(StringComparer.OrdinalIgnoreCase);

            return Recorrer(nodos);
        }

        
        public PlanRuta RutaPriorizada(IEnumerable<PuntoRecoleccion> puntos, double umbralCritico = UmbralCriticoPorDefecto)
        {
            var cola = new ColaPrioridadPuntos();
            foreach (var punto in puntos)
            {
                if (punto.PorcentajeLlenado >= umbralCritico && EsDestinoValido(punto.NodoGrafo))
                    cola.Encolar(punto);
            }

            var nodos = new List<string>();
            while (cola.Conteo > 0)
            {
                string nodo = cola.Desencolar().NodoGrafo;
                if (!nodos.Contains(nodo, StringComparer.OrdinalIgnoreCase))
                    nodos.Add(nodo);
            }

            return Recorrer(nodos);
        }

        private bool EsDestinoValido(string nodo)
        {
            return _grafo.ExisteNodo(nodo)
                && !nodo.Equals(GrafoDijkstra.NodoOrigen, StringComparison.OrdinalIgnoreCase);
        }

        private PlanRuta Recorrer(IEnumerable<string> visitas)
        {
            var plan = new PlanRuta();
            string actual = GrafoDijkstra.NodoOrigen;
            plan.Nodos.Add(actual);

            foreach (string destino in visitas)
            {
                plan.OrdenVisita.Add(destino);
                AgregarTramo(plan, actual, destino);
                actual = destino;
            }

            if (plan.OrdenVisita.Count > 0)
                AgregarTramo(plan, actual, GrafoDijkstra.NodoOrigen);

            return plan;
        }

        private void AgregarTramo(PlanRuta plan, string desde, string hasta)
        {
            ResultadoRuta tramo = _grafo.CalcularRutaMasCorta(desde, hasta);
            if (!tramo.ExisteCamino)
            {
                plan.Completo = false;
                plan.Tramos.Add($"{desde} -> {hasta}: sin camino");
                return;
            }

            plan.DistanciaMetros += tramo.DistanciaTotal;
            plan.Tramos.Add($"{desde} -> {hasta}: {tramo.DistanciaTotal:0.#} m  ({string.Join(" > ", tramo.NodosRuta)})");

            foreach (string nodo in tramo.NodosRuta.Skip(1))
                plan.Nodos.Add(nodo);
        }
    }
}
