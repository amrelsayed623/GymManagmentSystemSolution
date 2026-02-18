using GymManagmentBLL.Service.Interfaces;
using GymManagmentBLL.ViweModels.MemberViewModel;
using GymManagmentBLL.ViweModels.MemberViweModel;
using GymManagmentDAL.Entities;
using GymManagmentDAL.Repostories.Interfaces;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Service.Classes
{
    internal class MemberService : IMemberService
    {
        private readonly IGenericRepositorycs<Member> _memberRepository;
        private readonly IGenericRepositorycs<Membership> _memberShipRepository;
        private readonly IPlaneRepository _planeRepository;
        private readonly IGenericRepositorycs<HealthRecord> _healthRecordRepository;

        public MemberService(IGenericRepositorycs <Member> MemberRepository,
          IGenericRepositorycs <Membership> MemberShipRepository,
          IPlaneRepository planeRepository,
          IGenericRepositorycs<HealthRecord> healthRecordRepository)
        {
          _memberRepository = MemberRepository;
            _memberShipRepository = MemberShipRepository;
            _planeRepository = planeRepository;
            _healthRecordRepository = healthRecordRepository;
        }

        public bool CreateMember(CreateMemberViewModel createMember)
        {
            try
            {
                // Cheak if email is exist
                var emailExist = _memberRepository.GetAll(x => x.Email == createMember.Email).Any();
                // cheak if phone is exist
                var PhoneExist = _memberRepository.GetAll(x => x.Phone == createMember.Phone).Any();
                // if one of them is exist return false
                if (emailExist || PhoneExist) return false;
                var Member = new Member()
                {
                    Name = createMember.Name,
                    Email = createMember.Email,
                    Phone = createMember.Phone,
                    Gender = createMember.Gender,
                    DateOfBirth = createMember.DateOfBirth,
                    Address = new Address()
                    {
                        City = createMember.city,
                        Street = createMember.Street,
                        BuldingNumber = createMember.BuildingNumber,
                    },
                    HealthRecord = new HealthRecord()
                    {
                        Height = createMember.HealthRecord.Height,
                        Weight = createMember.HealthRecord.Weight,
                        BloodType = createMember.HealthRecord.BloodType,
                        Note = createMember.HealthRecord.Note,
                    }
                };
                return _memberRepository.Add(Member) > 0;
            }
            catch (Exception)
            {
                return false;
            }


        }

        public IEnumerable<MemberViewModels> GetAllMember()
        {
            var Members = _memberRepository.GetAll();
            if (Members is null || !Members.Any()) return [];
            #region Way 01
            //var MemberViewModels = new List<MemberViewModels>();
            //foreach (var Member in Members)
            //{
            //    var MemberViewModel = new MemberViewModels()
            //    {
            //Id = Member .Id,
            //Name = Member .Name,
            //Email = Member .Email,
            //Phone = Member .Phone,
            //Photo = Member .Phote,
            // Gender = Member .Gender.ToString()

            //    };
            //    MemberViewModels.Add(MemberViewModel);
            //}
            //return MemberViewModels;
            #endregion
            var MemberViewMdels = Members.Select(Member => new MemberViewModels()
            {
                Id = Member.Id,
                Name = Member .Name,
                Email = Member .Email,
                Phone = Member .Phone,
                Photo = Member .Phote,
                Gender = Member .Gender.ToString()


            });
            return MemberViewMdels;


        }

        public MemberViewModels? GetMemberDetails(int Memberid)
        {
            var Member = _memberRepository.GetById(Memberid);
            if (Member is null) return null;
            var viewmodel = new MemberViewModels()
            {
                Name = Member.Name,
                Email = Member.Email,
                Phone = Member.Phone,
                Gender = Member.Gender.ToString(),
                DateOfBirth = Member.DateOfBirth.ToShortDateString(),
                Address = $"{Member.Address.BuldingNumber} {Member.Address.Street} {Member.Address.City}",
                Photo = Member.Phote

            };
            // active member ship
            var ActiveMemberShip = _memberShipRepository.GetAll(x => x.MemberId == Memberid && x.Status == "Active").FirstOrDefault();
            if (ActiveMemberShip is not null)
            {
             viewmodel.MembershipStartDate = ActiveMemberShip.CreatedAt.ToShortDateString();
                viewmodel.MembershipEnddate = ActiveMemberShip.EndDate.ToShortDateString();
               var plane = _planeRepository.GetById(ActiveMemberShip.PlaneId);
                viewmodel.PlanName = plane?.Name;
            }
            return viewmodel;
        }

        public HealthRecordViewModel? GetMemberHealthRecordDetails(int Memberid)
        {
            var MemberHealthRecord = _healthRecordRepository.GetById(Memberid);
            if (MemberHealthRecord is null) return null;
           return new HealthRecordViewModel()
                {
               BloodType = MemberHealthRecord.BloodType,
               Height = MemberHealthRecord.Height,
                Weight = MemberHealthRecord.Weight,
                Note = MemberHealthRecord.Note
            };
           
        }
    }
}
