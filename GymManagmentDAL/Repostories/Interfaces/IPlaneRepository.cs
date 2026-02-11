using GymManagmentDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using Plane = GymManagmentDAL.Entities.Plane;

namespace GymManagmentDAL.Repostories.Interfaces
{
    internal interface IPlaneRepository
    {
        IEnumerable<Plane> GetAll();
        Plane? GetById(int id);
        int Update(Plane plane);
    }
}
