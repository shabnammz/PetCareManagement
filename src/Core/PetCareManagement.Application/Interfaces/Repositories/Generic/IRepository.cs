using PetCareManagement.Domain.Entities;
using System.Linq.Expressions;

namespace PetCareManagement.Application.Interfaces.Repositories.Generic
{
    public interface IRepository<T> where T : BaseEntity, new()
    {
        IQueryable<T> GetAll(
            Expression<Func<T, bool>>? filter = null,
            Expression<Func<T, object>>? sort = null,
            bool isDescending = false,
            bool isIgnore = false,
            bool asNoTracking = false,
            int page = 0,
            int take = 0,
            params string[] includes
            );
        Task<T> GetByIdAsync(long? id, bool isIgnore = false, bool asNoTracking = false, params string[] includes);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<bool> AnyAsync(Expression<Func<T, bool>> filter);
        Task SaveChangesAsync();
    }
}
