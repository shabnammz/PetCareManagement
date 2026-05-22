using Microsoft.EntityFrameworkCore;
using PetCareManagement.Application.Interfaces.Repositories.Generic;
using PetCareManagement.Domain.Entities;
using PetCareManagement.Persistence.Contexts;
using System.Linq.Expressions;

namespace PetCareManagement.Persistence.Implementations.Repositories.Generic
{
    internal class Repository<T> : IRepository<T> where T : BaseEntity, new()
    {
        protected readonly DbSet<T> _dbSet;
        protected readonly AppDbContext _context;

        public Repository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }
        public void Add(T entity)
        {
            _dbSet.Add(entity);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> filter)
        {
            return await _dbSet.AnyAsync(filter);
        }

        public void Delete(T entity)
        {
            _dbSet.Remove(entity);
        }

        public IQueryable<T> GetAll(
            Expression<Func<T, bool>>? filter = null,
            Expression<Func<T, object>>? sort = null,
            bool isDescending = false,
            bool isIgnore = false,
            bool asNoTracking = false,
            int page = 0,
            int take = 0,
            params string[] includes
            )
        {
            IQueryable<T> query = _dbSet;


            if (isIgnore)
                query = query.IgnoreQueryFilters();

            if (asNoTracking)
                query = query.AsNoTracking();

            if (filter is not null) 
                query = query.Where(filter);

            if (includes is not null && includes.Length > 0)
                query = _getIncludes(query, includes);

            if (sort is not null)
            {
                query = isDescending ? query.OrderByDescending(sort) : query.OrderBy(sort);
            }

            if (page > 0 && take > 0)
                query = query.Skip((page - 1) * take).Take(take);

            return query;
        }

        public async Task<T> GetByIdAsync(long? id, bool isIgnore = false, bool asNoTracking = false, params string[] includes)
        {
            IQueryable<T> query = _dbSet;
            if (isIgnore)
                query = query.IgnoreQueryFilters();

            if (asNoTracking)
                query = query.AsNoTracking();

            if (includes is not null && includes.Length > 0)
                query = _getIncludes(query, includes);

            return await query.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }

        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        protected IQueryable<T> _getIncludes(IQueryable<T> query, params string[] includes)
        {
            for (int i = 0; i < includes.Length; i++)
                query = query.Include(includes[i]);

            return query;
        }

    }
}
