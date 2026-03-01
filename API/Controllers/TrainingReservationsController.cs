using API.DTOs;
using API.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace API.Controllers;

public class TrainingReservationsController(IReservationService reservationService) : BaseApiController
{
    [HttpGet("reserved")]
    public async Task<ActionResult<IReadOnlyList<string>>> GetReservedSlots(
        [FromQuery] string trainerName,
        [FromQuery] string date)
    {
        if (string.IsNullOrWhiteSpace(trainerName) || string.IsNullOrWhiteSpace(date))
            return BadRequest("trainerName and date are required.");

        try
        {
            var slots = await reservationService.GetReservedSlotsAsync(trainerName, date);
            return Ok(slots);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize]
    [HttpGet("my")]
    public async Task<ActionResult<IReadOnlyList<object>>> GetMyReservations()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        var reservations = await reservationService.GetMyReservationsAsync(userId);
        return Ok(reservations);
    }

    [Authorize]
    [HttpDelete("{id:int}")]
    public async Task<ActionResult> Cancel(int id)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            await reservationService.CancelReservationAsync(userId, id);
            return Ok();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
    }

    [Authorize]
    [HttpPost]
    public async Task<ActionResult> Create([FromBody] TrainingReservationCreateDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            await reservationService.CreateReservationAsync(userId, dto);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(ex.Message);
        }
    }

    [Authorize]
    [HttpPut("{id:int}")]
    public async Task<ActionResult> Update(int id, [FromBody] TrainingReservationUpdateDto dto)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrWhiteSpace(userId))
            return Unauthorized();

        try
        {
            await reservationService.UpdateReservationAsync(userId, id, dto);
            return NoContent();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}