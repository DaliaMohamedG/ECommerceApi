using DomainLayer.Contracts;
using DomainLayer.Models;
using Persistance.Data;

namespace Persistance.Repositories
{
    public class UnitOfWork(StoreDbContext _dbContext) : IUnitOfWork
    {
        private readonly Dictionary<string, object> _Repositories = [];
        public IGenericRepository<TEntity, Tkey> GetRepository<TEntity, Tkey>() where TEntity : BaseEntity<Tkey>
        {
            var TypeName = typeof(TEntity).Name;
            if (_Repositories.TryGetValue(TypeName, out object? value))

                return (IGenericRepository<TEntity, Tkey>)value;
            else
            {
                var Repo = new GenericRepository<TEntity, Tkey>(_dbContext);
                _Repositories["TypeName"] = Repo;
                return Repo;
            }
        }
        public async Task<int> SaveChangesAsync()
        {
            return await _dbContext.SaveChangesAsync();
        }

    }
}
