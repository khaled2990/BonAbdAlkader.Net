using DomainLayer.Contract;
using DomainLayer.Entity;
using InfrastructureLayer.Database;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repository
{
    internal class UnitOfWork(BonDbContext bonDbContext) : IUnitOfWork

    {
        private readonly Dictionary<string , object> genericRepository=new Dictionary<string , object>();
        public  IGenericRepository<TEntity> GetRepository<TEntity>() where TEntity : BaseEntity
        {
           
            if (genericRepository.TryGetValue(typeof(TEntity).Name,out object? Repo)){

                return  (IGenericRepository<TEntity>)Repo;
            }
            var repo=new GenericRepository<TEntity>(bonDbContext);
            genericRepository.Add(typeof(TEntity).Name , repo);
            return repo;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await bonDbContext.SaveChangesAsync();
        }
    }
}
