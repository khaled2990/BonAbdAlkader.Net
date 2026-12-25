using DomainLayer.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Contract
{
    public interface ISpecifications<TEntity> where TEntity : BaseEntity
    {

        Expression<Func<TEntity,bool>>? Criteria { get; set; }

        List<Expression<Func<TEntity, Object>>> IncludeExpression { get; set; }
    }
}
