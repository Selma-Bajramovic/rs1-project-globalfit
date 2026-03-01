using API.Entities;

namespace API.Interfaces.Repositories;

public interface IReservationRepository
{
    Task<IReadOnlyList<string>> GetReservedSlotsAsync(string trainerName, DateOnly date);
    Task<IReadOnlyList<TrainingReservation>> GetUserReservationsAsync(string userId);
    Task<TrainingReservation?> GetReservationByIdAsync(int id, string userId);
    Task<bool> IsSlotAvailableAsync(string trainerName, DateOnly date, TimeOnly startTime, int? excludeId = null);
    Task CreateReservationAsync(TrainingReservation reservation);
    Task UpdateReservationAsync(TrainingReservation reservation);
    Task DeleteReservationAsync(TrainingReservation reservation);
    Task<bool> SaveAllAsync();
}