using API.DTOs;
using API.Entities;
using API.Helpers;

namespace API.Interfaces.Repositories;

public interface IMemberRepository
{
    Task<PagedList<MemberDto>> GetMembersAsync(MemberQuery query);
    Task<MemberDto?> GetMemberByIdAsync(string id);
    Task<IReadOnlyList<Photo>> GetPhotosForMemberAsync(string userId);
    void Update(AppUser user);
    Task<bool> SaveAllAsync();
}