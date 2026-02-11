using GymManagmentDAL.Data.Context;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Repostories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repostories.Classes
{
    internal class MemberRepository : IMemberRepository
    {
        private readonly GymDBContext _dbContext;
        //ask Clr inject object from GymDBContext
        public MemberRepository(GymDBContext dbContext)
        {
            _dbContext = dbContext;
        }
        public int Add(Member member)
        {
            _dbContext.Members.Add(member);
            return _dbContext.SaveChanges();

        }

        public int Delete(int id)
        {
            var Member = _dbContext.Members.Find(id);
            if (Member is null)
                return 0;

            _dbContext.Members.Remove(Member);
            return _dbContext.SaveChanges();
        }

        public IEnumerable<Member> GetAll() => _dbContext.Members.ToList();




        public Member? GetById(int id) => _dbContext.Members.Find(id);
       

        public int Update(Member member)
        {
            _dbContext.Members.Update(member);
            return _dbContext.SaveChanges();
        }
    }
}
