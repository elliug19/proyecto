namespace RutaCircular.Tools
{
    
    public class ListaDoble<T>
    {
        private class Nodo
        {
            public T Data { get; set; }
            public Nodo? Next { get; set; }
            public Nodo? Previous { get; set; }

            public Nodo(T data)
            {
                Data = data;
            }
        }

        private Nodo? _head;
        private Nodo? _tail;
        private Nodo? _actual;

        public int Count { get; private set; }

        
        public void Add(T data)
        {
            var nuevo = new Nodo(data);

            if (_head == null)
            {
                _head = nuevo;
                _tail = nuevo;
                _actual = nuevo;
            }
            else
            {
                _tail!.Next = nuevo;
                nuevo.Previous = _tail;
                _tail = nuevo;
            }

            Count++;
        }

        
        public bool ModificarActual(T nuevoDato)
        {
            if (_actual == null) return false;

            _actual.Data = nuevoDato;
            return true;
        }

        
        public bool EliminarActual()
        {
            if (_actual == null) return false;

            if (_actual == _head && _actual == _tail)
            {
                _head = null;
                _tail = null;
                _actual = null;
            }
            else if (_actual == _head)
            {
                _head = _head!.Next;
                _head!.Previous = null;
                _actual = _head;
            }
            else if (_actual == _tail)
            {
                _tail = _tail!.Previous;
                _tail!.Next = null;
                _actual = _tail;
            }
            else
            {
                _actual.Previous!.Next = _actual.Next;
                _actual.Next!.Previous = _actual.Previous;
                _actual = _actual.Next;
            }

            Count--;
            return true;
        }

        public bool IrAlPrimero()
        {
            if (_head == null) return false;
            _actual = _head;
            return true;
        }

        public bool IrAlUltimo()
        {
            if (_tail == null) return false;
            _actual = _tail;
            return true;
        }

        public bool Siguiente()
        {
            if (_actual?.Next == null) return false;
            _actual = _actual.Next;
            return true;
        }

        public bool Anterior()
        {
            if (_actual?.Previous == null) return false;
            _actual = _actual.Previous;
            return true;
        }

        public T ObtenerActual()
        {
            if (_actual == null)
                throw new InvalidOperationException("La lista está vacía o el cursor no es válido.");

            return _actual.Data;
        }

        
        public IEnumerable<T> Recorrer()
        {
            for (Nodo? nodo = _head; nodo != null; nodo = nodo.Next)
                yield return nodo.Data;
        }

        public void LlenarDesdeLista(IEnumerable<T> elementos)
        {
            foreach (T elemento in elementos)
                Add(elemento);
        }
    }
}
