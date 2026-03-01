using API.DTOs;
using API.Entities;
using API.Helpers;
using API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repositories;

public class MemberRepository(AppDbContext context) : IMemberRepository
{
    public async Task<PagedList<MemberDto>> GetMembersAsync(MemberQuery query)
    {
        var queryable = context.Users
            .Include(u => u.Photos)
            .AsQueryable();

        if (!string.IsNullOrEmpty(query.Gender))
            queryable = queryable.Where(u => u.Gender == query.Gender);

        if (!string.IsNullOrEmpty(query.City))
            queryable = queryable.Where(u => u.City.Contains(query.City));

        queryable = query.SortBy?.ToLower() switch
        {
            "created" => queryable.OrderByDescending(u => u.Created),
            _ => queryable.OrderBy(u => u.DisplayName)
        };

        var dtoQuery = queryable.Select(u => new MemberDto
        {
            Id = u.Id,
            DisplayName = u.DisplayName,
            ImageUrl = u.Photos.FirstOrDefault() != null
                ? u.Photos.First().Url
                : string.Empty,
            Age = CalculateAge(u.DateOfBirth),
            Gender = u.Gender,
            City = u.City,
            Country = u.Country,
            Description = u.Description,
            Created = u.Created,
            LastActive = u.LastActive,
            Photos = u.Photos.Select(p => new PhotoDto
            {
                Id = p.Id,
                Url = p.Url,
                PublicId = p.PublicId
            }).ToList()
        });

        return await PagedList<MemberDto>.CreateAsync(
            dtoQuery,
            query.Page,
            query.PageSize
        );
    }

    public async Task<MemberDto?> GetMemberByIdAsync(string id)
    {
        return await context.Users
            .Where(u => u.Id == id)
            .Include(u => u.Photos)
            .Select(u => new MemberDto
            {
                Id = u.Id,
                DisplayName = u.DisplayName,
                ImageUrl = u.Photos.FirstOrDefault() != null
                    ? u.Photos.First().Url
                    : string.Empty,
                Age = CalculateAge(u.DateOfBirth),
                Gender = u.Gender,
                City = u.City,
                Country = u.Country,
                Description = u.Description,
                Created = u.Created,
                LastActive = u.LastActive,
                Photos = u.Photos.Select(p => new PhotoDto
                {
                    Id = p.Id,
                    Url = p.Url,
                    PublicId = p.PublicId
                }).ToList()
            })
            .FirstOrDefaultAsync();
    }

    public async Task<IReadOnlyList<Photo>> GetPhotosForMemberAsync(string userId)
    {
        return await context.Photos
            .Where(p => p.AppUserId == userId)
            .OrderBy(p => p.Id)
            .ToListAsync();
    }

    public void Update(AppUser user)
    {
        context.Entry(user).State = EntityState.Modified;
    }

    public async Task<bool> SaveAllAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }

    private static int CalculateAge(DateOnly dateOfBirth)
    {
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var age = today.Year - dateOfBirth.Year;
        if (dateOfBirth > today.AddYears(-age)) age--;
        return age;
    }
}