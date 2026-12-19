using AutoMapper;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Classes;
using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Membership;
using Gym_mvc_.Views.Membership;

namespace Gym_mvc_.Services.Classes
{
    public class MemberShipService : IMembershipService
    {
        private readonly IMembershipRepository _membershipRepository;
        private readonly IMapper _mapper;
        private readonly IPlanRepository _planRepository;
        private readonly IMemberRepository _memberRepository;

        public MemberShipService(IMembershipRepository membershipRepository, IMapper mapper , IPlanRepository planRepository , IMemberRepository memberRepository)
        {
            _membershipRepository = membershipRepository;
            _mapper = mapper;
            _planRepository = planRepository;
            _memberRepository = memberRepository;
        }

        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(
    CancellationToken ct = default)
        {
            var memberships = await _membershipRepository
                .GetAllMemberShipWithMemberAndPlanAsync(ct: ct);

            return _mapper.Map<IEnumerable<MembershipViewModel>>(memberships);
        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _memberRepository.GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }

        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync( CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(
                p => p.IsActive, ct: ct);

            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
        }

        public async Task<string?> CreateMembershipAsync(Gym_mvc_.ViewModels.Memberships.CreateMembershipViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == model.MemberId, ct: ct);
            if (member is null) return "The selected member does not exist.";

            var plan = await _planRepository.FirstOrDefaultAsync(p => p.Id == model.PlanId, ct: ct);
            if (plan is null || !plan.IsActive) return "The selected plan does not exist or is inactive.";

            var requestedStart = (model.StartDate ?? DateTime.Today).Date;
            if (requestedStart < DateTime.Today) return "Start date cannot be in the past.";

            var latest = await _membershipRepository.GetLatestForMemberAsync(model.MemberId, ct: ct);
            var actualStart = latest is not null && latest.EndDate > requestedStart
                ? latest.EndDate
                : requestedStart;

            var membership = new Membership
            {
                MemberId = model.MemberId,
                PlanId = model.PlanId,
                StartDate = actualStart,
                EndDate = actualStart.AddDays(plan.DurationInDays)
            };

            return await _membershipRepository.AddAsync(membership, ct) > 0
                ? null
                : "The membership could not be created.";
        }

        public async Task<string?> CancelMembershipAsync(int membershipId, CancellationToken ct = default)
        {
            var membership = await _membershipRepository.FirstOrDefaultAsync(m => m.Id == membershipId, tracking: true, ct: ct);
            if (membership is null) return "Membership not found.";

            var now = DateTime.Now;
            if (membership.EndDate <= now) return "Expired memberships cannot be cancelled.";

            if (membership.StartDate > now)
                return await _membershipRepository.DeleteAsync(membership, ct) > 0 ? null : "The membership could not be cancelled.";

            membership.EndDate = now;
            membership.UpdatedAt = now;
            return await _membershipRepository.UpdateAsync(ct) > 0 ? null : "The membership could not be cancelled.";
        }
    }
}
