using Gym_mvc_.ViewModels.Members;

namespace Gym_mvc_.Services.Interfaces
{
    public interface IMemberService
    {
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync(CancellationToken ct = default!);

        Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int memberId, CancellationToken ct = default!);

        Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default!);

        Task<UpdateMemberViewModel?> GetMemberToUpdateAsync(int memberId, CancellationToken ct = default!);

        Task<bool> UpdateMemberDetailsAsync(int id, UpdateMemberViewModel model, CancellationToken ct = default!); 

        Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct = default!);

        Task<(Stream Stream, string ContentType)?> GetPhotoAsync(int memberId, CancellationToken ct = default);
    }



}
