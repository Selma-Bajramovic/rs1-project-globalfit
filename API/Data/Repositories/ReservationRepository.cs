using API.Data;
using API.Entities;
using API.Interfaces.Repositories;
using Microsoft.EntityFrameworkCore;

namespace API.Data.Repositories;

public class ReservationRepository(AppDbContext context) : IReservationRepository
{
    public async Task<IReadOnlyList<string>> GetReservedSlotsAsync(string trainerName, DateOnly date)
    {
        return await context.TrainingReservations
            .Where(x => x.TrainerName == trainerName && x.Date == date)
            .Select(x => x.StartTime.ToString("HH:mm"))
            .ToListAsync();
    }

    public async Task<IReadOnlyList<TrainingReservation>> GetUserReservationsAsync(string userId)
    {
        return await context.TrainingReservations
            .Where(x => x.AppUserId == userId)
            .OrderBy(x => x.Date)
            .ThenBy(x => x.StartTime)
            .ToListAsync();
    }

    public async Task<TrainingReservation?> GetReservationByIdAsync(int id, string userId)
    {
        return await context.TrainingReservations
            .FirstOrDefaultAsync(x => x.Id == id && x.AppUserId == userId);
    }

    public async Task<bool> IsSlotAvailableAsync(string trainerName, DateOnly date, TimeOnly startTime, int? excludeId = null)
    {
        var query = context.TrainingReservations
            .Where(x => x.TrainerName == trainerName && x.Date == date && x.StartTime == startTime);

        if (excludeId.HasValue)
            query = query.Where(x => x.Id != excludeId.Value);

        return !await query.AnyAsync();
    }

    public Task CreateReservationAsync(TrainingReservation reservation)
    {
        context.TrainingReservations.Add(reservation);
        return Task.CompletedTask;
    }

    public Task UpdateReservationAsync(TrainingReservation reservation)
    {
        context.TrainingReservations.Update(reservation);
        return Task.CompletedTask;
    }

    public Task DeleteReservationAsync(TrainingReservation reservation)
    {
        context.TrainingReservations.Remove(reservation);
        return Task.CompletedTask;
    }

    public async Task<bool> SaveAllAsync()
    {
        return await context.SaveChangesAsync() > 0;
    }
}