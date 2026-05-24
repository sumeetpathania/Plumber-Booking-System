using Microsoft.AspNetCore.Mvc;
using PlumberBooking.API.Models;
using PlumberBooking.API.Services;

namespace PlumberBooking.API.Controllers;

[ApiController]
[Route("api/bookings")]
public class BookingsController : ControllerBase
{
    private readonly BookingService _bookingService;

    public BookingsController(BookingService bookingService)
    {
        _bookingService = bookingService;
    }

    // GET api/bookings
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var bookings = await _bookingService.GetAllAsync();
        return Ok(bookings);
    }

    // GET api/bookings/5
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var booking = await _bookingService.GetByIdAsync(id);

        if (booking is null)
            return NotFound(new { error = $"No booking found with id {id}." });

        return Ok(booking);
    }

    // POST api/bookings
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateBookingRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.ClientName))
            return BadRequest(new { error = "ClientName is required." });

        if (string.IsNullOrWhiteSpace(request.ServiceDate))
            return BadRequest(new { error = "ServiceDate is required." });

        var (booking, error) = await _bookingService.CreateAsync(request);

        if (error is not null)
            return BadRequest(new { error });

        return CreatedAtAction(nameof(GetById), new { id = booking!.Id }, booking);
    }
}