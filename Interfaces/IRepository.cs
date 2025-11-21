using Depitest.Model;

namespace Depitest.Interfaces
{
    public interface IRepository<T> where T : class 
    {
        public List<T> Get();
        public T GetById(int id);
        public T GetByName(string name);
        public void Add(T product);
        public void Delete(int id);
        public void Update(T product);
    }
}
