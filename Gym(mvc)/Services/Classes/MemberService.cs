using AutoMapper;
using Gym_mvc_.Entities;
using Gym_mvc_.Repositoires.Interfaces;
using Gym_mvc_.Services.Interfaces;
using Gym_mvc_.ViewModels.Members;

namespace Gym_mvc_.Services.Classes
{
    public class MemberService : IMemberService
    {
        private readonly IMemberRepository _memberRepository;
        private readonly IMapper _mapper;
        private readonly IMembershipRepository _membershipRepository;
        private readonly IAttachmentService _attachmentService;
        private const string PhotoFolder = "members";
        public MemberService(IMemberRepository memberRepository, IMapper mapper , IMembershipRepository membershipRepository, IAttachmentService attachmentService)
        {
            _memberRepository = memberRepository;
            _mapper = mapper;
            _membershipRepository = membershipRepository;
            _attachmentService = attachmentService;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            var IsOldEnough = model.DateOfBirth <= DateOnly.FromDateTime(DateTime.Now.AddYears(-16));
            if (!IsOldEnough)
            {
                return false;
            }
            if (await _memberRepository.AnyAsync(m => m.Email == model.Email, ct))
            {
                return false;
            }
            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone, ct))
            {
                return false;
            }

            var member = _mapper.Map<Members>(model);
            string? uploadedPhoto = null;
            if (model.PhotoFile is not null)
            {
                await using var stream = model.PhotoFile.OpenReadStream();
                uploadedPhoto = await _attachmentService.UploadAsync(stream, model.PhotoFile.FileName, PhotoFolder, ct);
                if (uploadedPhoto is null) return false;
                member.Photo = uploadedPhoto;
            }
            var result = await _memberRepository.AddAsync(member, ct) > 0;
            if (!result && uploadedPhoto is not null) _attachmentService.Delete(uploadedPhoto, PhotoFolder);
            return result;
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

        public async Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId,ct: ct);
            return member is null ? null : _mapper.Map<UpdateMemberViewModel>(member);
        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, tracking: true, ct: ct);

            if (member is null) return false;

            var now = DateTime.Now;

            if (await _membershipRepository.AnyAsync(m => m.MemberId == memberId && m.EndDate > now, ct))
                return false;

            var photo = member.Photo;
            var deleted = await _memberRepository.DeleteAsync(member, ct) > 0;
            if (deleted && photo is not null) _attachmentService.Delete(photo, PhotoFolder);
            return deleted;
        }

        public async Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == id, tracking: true, ct: ct);

            if (member is null) return false;

            if (await _memberRepository.AnyAsync(m => m.Email == model.Email && m.Id != id, ct))
                return false;

            if (await _memberRepository.AnyAsync(m => m.Phone == model.Phone && m.Id != id, ct))
                return false;

            var oldPhoto = member.Photo;
            string? newPhoto = null;
            if (model.PhotoFile is not null)
            {
                await using var stream = model.PhotoFile.OpenReadStream();
                newPhoto = await _attachmentService.UploadAsync(stream, model.PhotoFile.FileName, PhotoFolder, ct);
                if (newPhoto is null) return false;
            }
            _mapper.Map(model, member);
            if (newPhoto is not null) member.Photo = newPhoto;

            var saved = await _memberRepository.UpdateAsync(ct) > 0;
            if (!saved && newPhoto is not null) _attachmentService.Delete(newPhoto, PhotoFolder);
            if (saved && newPhoto is not null && oldPhoto is not null) _attachmentService.Delete(oldPhoto, PhotoFolder);
            return saved;
        }

        public async Task<(Stream Stream, string ContentType)?> GetPhotoAsync(int memberId, CancellationToken ct = default)
        {
            var member = await _memberRepository.FirstOrDefaultAsync(m => m.Id == memberId, ct: ct);
            return member is null ? null : _attachmentService.GetFile(member.Photo, PhotoFolder);
        }
    }
} 
