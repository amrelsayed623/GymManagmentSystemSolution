using GymManagmentBLL.ViweModels.MemberViewModel;
using GymManagmentBLL.ViweModels.MemberViweModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Service.Interfaces
{
    internal interface IMemberService
    {
        IEnumerable<MemberViewModels> GetAllMember();

        bool CreateMember(CreateMemberViewModel createMember);
        MemberViewModels? GetMemberDetails(int Memberid);
        HealthRecordViewModel? GetMemberHealthRecordDetails(int Memberid);
         
    }
}
