using DomainLayer.Contract;
using DomainLayer.Entity;
using InfrastructureLayer.Database;
using InfrastructureLayer.Specification;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Repository
{
    internal class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
    {
        private readonly Database.BonDbContext _dbContextBin;

        public GenericRepository(Database.BonDbContext dbContextBin)
        {
            _dbContextBin = dbContextBin;
        }

        public async Task Add(TEntity entity)
        {
           await _dbContextBin.Set<TEntity>().AddAsync(entity);
        }

        public void Delete(TEntity entity)
        {
            _dbContextBin.Set<TEntity>().Remove(entity!);
        }

       

        public async Task<IEnumerable<TEntity>> GetAll(ISpecifications<TEntity> specifications)
        {
            var entity = _dbContextBin.Set<TEntity>();
            var result=SpecificationEvaluator.CreateQuery<TEntity>(entity, specifications);
            if (result is null) return [];
            return await result.ToListAsync();
        }
        public async Task<TEntity?> GetById(ISpecifications<TEntity> specifications)
        {
            var entity = _dbContextBin.Set<TEntity>();
            var result = SpecificationEvaluator.CreateQuery<TEntity>(entity, specifications);
            return await result.FirstOrDefaultAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _dbContextBin.SaveChangesAsync();
        }

        public void Update(TEntity entity)
        {
            _dbContextBin.Set<TEntity>().Update(entity);
        }

    }
}
