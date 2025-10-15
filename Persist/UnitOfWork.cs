using GenericCRUDLib.Persist.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Collections;

namespace GenericCRUDLib.Persist
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly DbContext _context;
        private Hashtable _repositories = new();

        public UnitOfWork(DbContext context)
        {
            _context = context;
        }

        public IRepository<T> Repository<T>() where T : class
        {
            var type = typeof(T).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryInstance = new Repository<T>(_context);
                _repositories.Add(type, repositoryInstance);
            }

            return (IRepository<T>)_repositories[type]!;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
