using RutaCircular.Contracts;
using System.Text;

namespace RutaCircular.Persistence
{
    
    internal class DataStore<T> : IDataStore<T> where T : class, IFactory<T>, ISerialize<T>
    {
        private readonly string _path;

       
        public int LineasInvalidas { get; private set; }

        public DataStore(string path)
        {
            _path = path;
        }

        public IEnumerable<T> LoadAll()
        {
            var lista = new List<T>();
            LineasInvalidas = 0;

            if (!File.Exists(_path))
                return lista;

            foreach (string linea in File.ReadLines(_path, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(linea))
                    continue;

                try
                {
                    lista.Add(T.Create(linea));
                }
                catch (FormatException)
                {
                    LineasInvalidas++;
                }
            }

            return lista;
        }

        public void SaveAll(IEnumerable<T> list)
        {
            var sb = new StringBuilder();
            foreach (T item in list)
                sb.AppendLine(T.Serialize(item));

            
            string temporal = _path + ".tmp";
            File.WriteAllText(temporal, sb.ToString(), Encoding.UTF8);
            File.Move(temporal, _path, overwrite: true);
        }
    }
}
