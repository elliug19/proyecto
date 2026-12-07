namespace RutaCircular.Tools
{
   
    public class MinHeap<T>
    {
        private readonly List<T> _elementos = new List<T>();
        private readonly Comparison<T> _comparar;

        public MinHeap(Comparison<T> comparar)
        {
            _comparar = comparar ?? throw new ArgumentNullException(nameof(comparar));
        }

        public int Count => _elementos.Count;

        public bool EstaVacio => _elementos.Count == 0;

        
        public void Encolar(T elemento)
        {
            _elementos.Add(elemento);
            SubirDesde(_elementos.Count - 1);
        }

        
        public T Inspeccionar()
        {
            if (EstaVacio)
                throw new InvalidOperationException("El montículo está vacío.");

            return _elementos[0];
        }

        
        public T Desencolar()
        {
            if (EstaVacio)
                throw new InvalidOperationException("El montículo está vacío.");

            T raiz = _elementos[0];
            int ultimo = _elementos.Count - 1;

            _elementos[0] = _elementos[ultimo];
            _elementos.RemoveAt(ultimo);

            if (_elementos.Count > 0)
                BajarDesde(0);

            return raiz;
        }

        public void Limpiar()
        {
            _elementos.Clear();
        }

        
        public List<T> ObtenerOrdenado()
        {
            var copia = new MinHeap<T>(_comparar);
            copia._elementos.AddRange(_elementos);

            var resultado = new List<T>(_elementos.Count);
            while (!copia.EstaVacio)
                resultado.Add(copia.Desencolar());

            return resultado;
        }

        private void SubirDesde(int indice)
        {
            while (indice > 0)
            {
                int padre = (indice - 1) / 2;
                if (_comparar(_elementos[indice], _elementos[padre]) >= 0)
                    break;

                Intercambiar(indice, padre);
                indice = padre;
            }
        }

        private void BajarDesde(int indice)
        {
            int cantidad = _elementos.Count;

            while (true)
            {
                int izquierdo = 2 * indice + 1;
                int derecho = izquierdo + 1;
                int menor = indice;

                if (izquierdo < cantidad && _comparar(_elementos[izquierdo], _elementos[menor]) < 0)
                    menor = izquierdo;

                if (derecho < cantidad && _comparar(_elementos[derecho], _elementos[menor]) < 0)
                    menor = derecho;

                if (menor == indice)
                    break;

                Intercambiar(indice, menor);
                indice = menor;
            }
        }

        private void Intercambiar(int i, int j)
        {
            (_elementos[i], _elementos[j]) = (_elementos[j], _elementos[i]);
        }
    }
}
