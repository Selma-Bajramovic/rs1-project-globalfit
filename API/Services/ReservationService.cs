using API.DTOs;
using API.Entities;
using API.Interfaces.Repositories;
using API.Interfaces.Services;

namespace API.Services;

public class ReservationService(IReservationRepository repository) : IReservationService
{
    public async Task<IReadOnlyList<string>> GetReservedSlotsAsync(string trainerName, string date)
    {
        if (!DateOnly.TryParse(date, out var d))
            throw new ArgumentException("Invalid date format. Use yyyy-MM-dd.");

        return await repository.GetReservedSlotsAsync(trainerName, d);
    }

    public async Task<IReadOnlyList<object>> GetMyReservationsAsync(string userId)
    {
        var reservations = await repository.GetUserReservationsAsync(userId);

        return reservations.Select(x => new
        {
            x.Id,
            x.TrainerName,
            Date = x.Date.ToString("yyyy-MM-dd"),
            StartTime = x.StartTime.ToString("HH:mm"),
            EndTime = x.EndTime.ToString("HH:mm"),
            x.CreatedAtUtc
        }).ToList<object>();
    }

    public async Task CreateReservationAsync(string userId, TrainingReservationCreateDto dto)
    {
        if (!DateOnly.TryParse(dto.Date, out var date))
            throw new ArgumentException("Invalid date format.");

        if (!TimeOnly.TryParse(dto.StartTime, out var startTime))
            throw new ArgumentException("Invalid time format.");

        var tomorrow = DateOnly.FromDateTime(DateTime.Now.Date.AddDays(1));
        if (date < tomorrow)
            throw new InvalidOperationException("Date must be from tomorrow onwards.");

        if (date.ToDateTime(TimeOnly.MinValue).DayOfWeek == DayOfWeek.Sunday)
            throw new InvalidOperationException("Sundays are not available.");

        var allowed = new HashSet<string>(
            Enumerable.Range(8, 11).Select(h => new TimeOnly(h, 0).ToString("HH:mm"))
        );

        if (!allowed.Contains(startTime.ToString("HH:mm")))
            throw new InvalidOperationException("Invalid slot. Allowed 08:00–18:00.");

        var isAvailable = await repository.IsSlotAvailableAsync(dto.TrainerName, date, startTime);
        if (!isAvailable)
            throw new InvalidOperationException("This time slot is already reserved.");

        var reservation = new TrainingReservation
        {
            TrainerName = dto.TrainerName,
            Date = date,
            StartTime = startTime,
            EndTime = startTime.AddMinutes(60),
            AppUserId = userId
        };

        await repository.CreateReservationAsync(reservation);
        await repository.SaveAllAsync();
    }

    public async Task UpdateReservationAsync(string userId, int id, TrainingReservationUpdateDto dto)
    {
        var reservation = await repository.GetReservationByIdAsync(id, userId);
        if (reservation == null)
            throw new KeyNotFoundException("Reservation not found.");

        if (reservation.Date.ToDateTime(reservation.StartTime) < DateTime.Now.AddHours(24))
            throw new InvalidOperationException("You can update only 24+ hours before the session.");

        if (!DateOnly.TryParse(dto.Date, out var newDate))
            throw new ArgumentException("Invalid date format.");

        if (!TimeOnly.TryParse(dto.StartTime, out var newStart))
            throw new ArgumentException("Invalid time format.");

        if (newDate.ToDateTime(newStart) < DateTime.Now.AddHours(24))
            throw new InvalidOperationException("New time must be 24+ hours from now.");

        if (newDate.ToDateTime(TimeOnly.MinValue).DayOfWeek == DayOfWeek.Sunday)
            throw new InvalidOperationException("Sundays are not available.");

        var allowed = new HashSet<string>(
            Enumerable.Range(8, 11).Select(h => new TimeOnly(h, 0).ToString("HH:mm"))
        );

        if (!allowed.Contains(newStart.ToString("HH:mm")))
            throw new InvalidOperationException("Invalid slot.");

        var isAvailable = await repository.IsSlotAvailableAsync(reservation.TrainerName, newDate, newStart, id);
        if (!isAvailable)
            throw new InvalidOperationException("This time slot is already reserved.");

        reservation.Date = newDate;
        reservation.StartTime = newStart;
        reservation.EndTime = newStart.AddMinutes(60);

        await repository.UpdateReservationAsync(reservation);
        await repository.SaveAllAsync();
    }

    public async Task CancelReservationAsync(string userId, int id)
    {
        var reservation = await repository.GetReservationByIdAsync(id, userId);
        if (reservation == null)
            throw new KeyNotFoundException("Reservation not found.");

        await repository.DeleteReservationAsync(reservation);
        await repository.SaveAllAsync();
    }
}