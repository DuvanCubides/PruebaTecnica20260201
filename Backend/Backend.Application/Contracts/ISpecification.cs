using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace Backend.Application.Contracts
{
    public interface ISpecification<T>
    {
        Expression <Func<T,bool>> Criteria { get; }
        List<Expression<Func<T, object>>> Includes { get; }
        List<string> IncludeString { get; }
        Expression<Func<T, object>> OrderBy { get; }
        Expression<Func<T, object>> ThenBy { get; }
        Expression<Func<T, object>> OrderByDescending { get; }
        int Take { get; }
        int Skip { get; }
        bool IsPagingEnabled { get; }

    }
}
