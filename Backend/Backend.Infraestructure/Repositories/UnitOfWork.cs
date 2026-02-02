using Backend.Application.Contracts;
using Backend.Application.Domain.Models.Common;
using Backend.Infraestructure.Persistence;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Backend.Infraestructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private Hashtable _repositories;
        private readonly UniversityDbContext _context;
        public UnitOfWork(UniversityDbContext context) => _context = context;
        public async Task<int> Complete() => await _context.SaveChangesAsync();
        public void Dispose() => _context.Dispose();
        public IRepository<TEntity> Repository<TEntity>() where TEntity : Entity
        {
            if(_repositories == null)
                _repositories = new Hashtable();
            var type = typeof(TEntity).Name;

            if (!_repositories.ContainsKey(type))
            {
                var repositoryType = typeof(Repository<>);
                var repository = Activator.CreateInstance(repositoryType.MakeGenericType(typeof(TEntity)), _context);
                _repositories.Add(type, repository);
            }
            return (IRepository<TEntity>)_repositories[type];
        }
    }
}
