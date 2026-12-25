using DomainLayer.Contract;
using DomainLayer.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Specification
{
    public static class SpecificationEvaluator
    {
        public static IQueryable<TEntity> CreateQuery<TEntity>(IQueryable<TEntity> input ,ISpecifications<TEntity> specifications)where TEntity : BaseEntity
        {
            IQueryable<TEntity> query=input;
            if(specifications.Criteria is not null)
            {
              query=  query.Where(specifications.Criteria);
            }
         query= specifications.IncludeExpression.Aggregate(query, (a, b) => a.Include(b));
            return query;
        }
    }
}
