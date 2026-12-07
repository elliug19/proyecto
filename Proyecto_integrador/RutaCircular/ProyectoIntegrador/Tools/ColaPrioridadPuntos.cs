using RutaCircular.Domain;

namespace RutaCircular.Tools
{
   
    public class ColaPrioridadPuntos
    {
        private readonly MinHeap<PuntoRecoleccion> _heap;

        public ColaPrioridadPuntos()
        {
            _heap = new MinHeap<PuntoRecoleccion>(CompararPorLlenadoDescendente);
        }

        public int Conteo => _heap.Count;

        public void Encolar(PuntoRecoleccion punto)
        {
            _heap.Encolar(punto);
        }

        public PuntoRecoleccion Desencolar()
        {
            if (_heap.EstaVacio)
                throw new InvalidOperationException("La cola de prioridad está vacía.");

            return _heap.Desencolar();
        }

       
        public PuntoRecoleccion? Inspeccionar()
        {
            return _heap.EstaVacio ? null : _heap.Inspeccionar();
        }

       
        public IEnumerable<PuntoRecoleccion> ObtenerTodosPriorizados()
        {
            return _heap.ObtenerOrdenado();
        }

        public void Limpiar()
        {
            _heap.Limpiar();
        }

        private static int CompararPorLlenadoDescendente(PuntoRecoleccion a, PuntoRecoleccion b)
        {
            int porLlenado = b.PorcentajeLlenado.CompareTo(a.PorcentajeLlenado);
            return porLlenado != 0 ? porLlenado : a.Id.CompareTo(b.Id);
        }
    }
}
