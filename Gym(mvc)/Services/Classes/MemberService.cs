using AutoMapper;
using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Members;

namespace Gym_mvc_.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        public MemberService(IMemberRepository memberRepository, IMapper mapper)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct);
            var veiwModels = _mapper.Map<IEnumerable<MemberViewModel>>(members);
            return veiwModels;
        }

        public async Task<MemberDetailsViewModel?> GetMemberDetailsAsync(
    int memberId, CancellationToken ct = default)
        {
            var now = DateTime.Now;

            var member = await _memberRepository
                .GetMemberWithCurrentOrUpcomingMembershipAsync(memberId, now, ct);

            if (member is null)
                return null;

            var viewModel = _mapper.Map<MemberDetailsViewModel>(member);

            var membership = member.Memberships.FirstOrDefault();

            if (membership is not null)
            {
                viewModel.MemberShipStatus = membership.Status;
            }

            return viewModel;
        }
    }
}
