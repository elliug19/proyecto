using RutaCircular.Contracts;
using RutaCircular.Domain;

namespace RutaCircular.Infraestructure
{
    
    public class RepositoryPuntoRecoleccion : IRepository<PuntoRecoleccion, int>, IUnidOfWork
    {
        private readonly Repository<PuntoRecoleccion, int> _repository;

        public RepositoryPuntoRecoleccion(string dataFilePath)
        {
            _repository = new Repository<PuntoRecoleccion, int>(dataFilePath);
        }

        
        public int LineasInvalidas => _repository.LineasInvalidas;

        public void Add(PuntoRecoleccion entity) => _repository.Add(entity);

        public void Commit() => _repository.Commit();

        public void Delete(int id) => _repository.Delete(id);

        public bool Exist(int id) => _repository.Exist(id);

        public IEnumerable<PuntoRecoleccion> GetAll() => _repository.GetAll();

        public PuntoRecoleccion GetById(int id) => _repository.GetById(id);

        public void Update(PuntoRecoleccion entity) => _repository.Update(entity);
    }
}
