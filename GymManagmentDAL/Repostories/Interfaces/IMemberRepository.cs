using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repostories.Interfaces
{
    internal interface IMemberRepository
    {
        //getall
        IEnumerable<Member> GetAll();

        //get by id
        Member? GetById(int id);

        //add
        int Add(Member member);

        //update
        int Update(Member member);

        //Delete
        int Delete(int id);
    }
}
