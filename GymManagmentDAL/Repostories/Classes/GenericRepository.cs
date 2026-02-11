using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Repostories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repostories.Classes
{
    internal class GenericRepository<TEntity> : IGenericRepositorycs<TEntity> where TEntity : BaseEntity, new()
    {
        private readonly GymDBContext _dbContext;

        public GenericRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public int Add(TEntity entity)
        {
            _dbContext.Set<TEntity>().Add(entity);
            return _dbContext.SaveChanges();
        }

        public int Delete(TEntity entity)
        {
            _dbContext.Set<TEntity>().Remove(entity);
            return _dbContext.SaveChanges();
        }



        public IEnumerable<TEntity> GetAll() => _dbContext.Set<TEntity>().ToList();


        public TEntity? GetById(int id) => _dbContext.Set<TEntity>().Find(id);
     

        public int Update(TEntity entity)
        {
            _dbContext.Set<TEntity>().Update(entity);
            return _dbContext.SaveChanges();
        }
    }
}
