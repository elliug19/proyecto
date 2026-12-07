using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RutaCircular.Contracts
{
    public interface IRepository<T,E> where T : class, IEntity<E>
    {
        void Add(T entity);
        void Update(T entity);
        void Delete(E id);
        bool Exist(E id);
        T GetById(E id);
        IEnumerable<T> GetAll(); 
    }

}
