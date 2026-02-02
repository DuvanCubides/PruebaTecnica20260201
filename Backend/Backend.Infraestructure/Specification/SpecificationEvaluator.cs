using Backend.Application.Contracts;
using Backend.Application.Domain.Models.Common;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Backend.Infraestructure.Specification
{
    public class SpecificationEvaluator<T> where T : Entity
    {
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> spec)
        {
            if (spec.Criteria != null)
                inputQuery = inputQuery.Where(spec.Criteria);

            inputQuery = spec.Includes.Aggregate(inputQuery, (current, include) => current.Include(include));
            inputQuery = spec.IncludeString.Aggregate(inputQuery, (current, include) => current.Include(include));

            if (spec.ThenBy != null)
                inputQuery = inputQuery.OrderBy(spec.OrderBy).ThenBy(spec.ThenBy);

            if (spec.OrderBy != null  && spec.ThenBy == null)
                inputQuery = inputQuery.OrderBy(spec.OrderBy);

            if (spec.OrderByDescending != null)
                inputQuery = inputQuery.OrderByDescending(spec.OrderByDescending);

            if(spec.IsPagingEnabled)
                inputQuery = inputQuery.Skip(spec.Skip).Take(spec.Take);

            return inputQuery;
        }
    }
}
