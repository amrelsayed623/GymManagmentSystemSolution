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
    internal class SessionRepository : GenericRepository<Session>
    {
        private readonly GymDBContext _dbContext;

        public SessionRepository(GymDBContext dbContext) : base(dbContext)
        {
          
        }
        //public int Add(Session session)
        //{
        //    _dbContext.Add(session);
        //    return _dbContext.SaveChanges();
        //}
          
        //public int Delete(Session session) 
        //{
        //    _dbContext.Remove(session);
        //    return _dbContext.SaveChanges();
        //}

        //public IEnumerable<Session> GetAll() => _dbContext.Sessions.ToList();


        //public Session? GetById(int id) => _dbContext.Sessions.Find(id);
        

        //public int Update(Session session)
        //{
        //    _dbContext.Update(session);
        //    return _dbContext.SaveChanges();
        //}
    }
}
