using DomainLayer.Contract;
using DomainLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ServicesLayer.Service.Specifications
{
    public abstract class BaseSpecifications<TEntity> : ISpecifications<TEntity> where TEntity : BaseEntity
    {
        public Expression<Func<TEntity, bool>>? Criteria { get; set; }
        public List<Expression<Func<TEntity, object>>> IncludeExpression { get; set; } = [];

        public void AddCriteria(Expression<Func<TEntity, bool>> criteria)
        {
            Criteria=criteria;
        }

        public void AddInclude(Expression<Func<TEntity, object>> include)
        {
            IncludeExpression.Add(include);
        }
    }
}
