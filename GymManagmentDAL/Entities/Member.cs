using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Entities
{
    public class Member : GymUser
    {
        //JoinDate===CreatedAt Of BaseEntity
        public string? Phote { get; set; }
        #region HealthRecord
        public HealthRecord HealthRecord { get; set; } = null!;
        #endregion

        #region Member-MemberShip
        public ICollection<Membership> Memberships { get; set; } = null!;
        #endregion
        #region Member - MemberSession
        public ICollection<MemberSession> MemberSessions { get; set; } = null!;
        #endregion
    }
}
