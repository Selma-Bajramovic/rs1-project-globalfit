using API.DTOs;

namespace API.Interfaces.Services;

public interface IReservationService
{
    Task<IReadOnlyList<string>> GetReservedSlotsAsync(string trainerName, string date);
    Task<IReadOnlyList<object>> GetMyReservationsAsync(string userId);
    Task CreateReservationAsync(string userId, TrainingReservationCreateDto dto);
    Task UpdateReservationAsync(string userId, int id, TrainingReservationUpdateDto dto);
    Task CancelReservationAsync(string userId, int id);
}