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
    internal class PlaneRepository : IPlaneRepository
    {
        private readonly GymDBContext _dbContext;

        public PlaneRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<Plane> GetAll() => _dbContext.planes.ToList();


        public Plane? GetById(int id) => _dbContext.planes.Find(id);
        
      

        public int Update(Plane plane)
        {
            _dbContext.Update(plane);
            return _dbContext.SaveChanges();
        }
    }
}
