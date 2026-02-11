using GymManagmentDAL.Entities;
using System;
using System.Buffers.Text;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repostories.Interfaces
{
    internal interface IGenericRepositorycs<TEntity> where TEntity : BaseEntity , new()
    {
        // GetAll
        IEnumerable<TEntity> GetAll();
      
        TEntity? GetById(int id);
        // Add
        int Add(TEntity entity);
        // Update
        int Update(TEntity entity);
        //Delete
        int Delete(TEntity entity);




    }
}
