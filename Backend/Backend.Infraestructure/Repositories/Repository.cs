using Backend.Application.Contracts;
using Backend.Application.Domain.Models.Common;
using Backend.Infraestructure.Persistence;
using Backend.Infraestructure.Specification;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Backend.Infraestructure.Repositories
{
    public class Repository<T> : IRepository<T> where T : Entity
    {
        protected readonly UniversityDbContext _context;
        public Repository(UniversityDbContext context) => _context = context;
        private IQueryable<T> ApplySpecification(ISpecification<T> spec) => SpecificationEvaluator<T>.GetQuery(_context.Set<T>().AsQueryable(), spec);
        public async Task<int> CountAsync(ISpecification<T> spec) => await ApplySpecification(spec).CountAsync();
        public async Task<T> GetByIdAsync(int id) => await _context.Set<T>().FindAsync(id);
        public async Task<IReadOnlyList<T>> GetAllAsync() => await _context.Set<T>().ToListAsync();
        public async Task<IReadOnlyList<T>> GetAllWithSpec(ISpecification<T> spec) => await ApplySpecification(spec).ToListAsync();
        public async Task<T> GetFirstWithSpec(ISpecification<T> spec) => await ApplySpecification(spec).FirstOrDefaultAsync();
        public async Task<T> GetFirstOrDefaultAsync(Expression<Func<T,bool>> predicate) => await _context.Set<T>().FirstOrDefaultAsync(predicate);

        public async Task<T> AddAsync(T entity)
        {
            _context.Set<T>().Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        public async Task<T> UpdateAsync(T entity)
        {
            _context.Entry(entity).State = EntityState.Modified;
            _context.Set<T>().Update(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
        public async Task<T> DeleteAsync(T entity)
        {
            _context.Entry(entity).State = EntityState.Deleted;
            _context.Set<T>().Remove(entity);
            await _context.SaveChangesAsync();
            return entity;
        }
    }
}
