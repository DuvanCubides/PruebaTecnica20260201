using Backend.Application.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Application.Contracts
{
    public interface IUnitOfWork : IDisposable
    {
        IRepository<TEntity> Repository<TEntity>() where TEntity : Entity;
    }
}
