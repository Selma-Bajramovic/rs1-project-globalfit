using API.DTOs;
using API.Entities;
using API.Helpers;
using API.Interfaces.Repositories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[Authorize]
public class MembersController(IMemberRepository memberRepository) : BaseApiController
{
    [HttpGet]
    public async Task<ActionResult<PagedList<MemberDto>>> GetMembers([FromQuery] MemberQuery query)
    {
        var members = await memberRepository.GetMembersAsync(query);

        Response.Headers.Append("X-Pagination",
            System.Text.Json.JsonSerializer.Serialize(new
            {
                members.CurrentPage,
                members.TotalPages,
                members.PageSize,
                members.TotalCount
            }));

        return Ok(members);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<MemberDto>> GetMember(string id)
    {
        var member = await memberRepository.GetMemberByIdAsync(id);

        if (member == null) return NotFound();

        return member;
    }

    [HttpGet("{id}/photos")]
    public async Task<ActionResult<IReadOnlyList<Photo>>> GetMemberPhotos(string id)
    {
        return Ok(await memberRepository.GetPhotosForMemberAsync(id));
    }
}