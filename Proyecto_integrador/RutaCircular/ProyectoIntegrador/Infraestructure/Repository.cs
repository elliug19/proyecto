using RutaCircular.Contracts;
using RutaCircular.Persistence;

namespace RutaCircular.Infraestructure
{
    
    internal class Repository<T, E> : IUnidOfWork, IRepository<T, E> where T : class, IFactory<T>, IEntity<E>, ISerialize<T>
    {
        private readonly List<T> _cache;
        private readonly DataStore<T> _store;

        public Repository(string path)
        {
            _store = new DataStore<T>(path);
            _cache = _store.LoadAll().ToList();
        }

        
        public int LineasInvalidas => _store.LineasInvalidas;

        
        public void Add(T entity)
        {
            if (Exist(entity.Id))
                throw new InvalidOperationException($"Ya existe un elemento con el Id {entity.Id}.");

            _cache.Add(entity);
        }

        public void Delete(E id)
        {
            T? existente = _cache.FirstOrDefault(d => d.Id!.Equals(id));
            if (existente != null)
                _cache.Remove(existente);
        }

        public T GetById(E id)
        {
            return _cache.FirstOrDefault(d => d.Id!.Equals(id))!;
        }

        public IEnumerable<T> GetAll()
        {
            return _cache;
        }

        public void Update(T entity)
        {
            int index = _cache.FindIndex(d => d.Id!.Equals(entity.Id));
            if (index != -1)
                _cache[index] = entity;
        }

        public bool Exist(E id)
        {
            return _cache.Exists(d => d.Id!.Equals(id));
        }

        
        public void Commit()
        {
            _store.SaveAll(_cache);
        }
    }
}
