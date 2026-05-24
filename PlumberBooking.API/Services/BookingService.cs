using Microsoft.EntityFrameworkCore;
using PlumberBooking.API.Data;
using PlumberBooking.API.Models;

namespace PlumberBooking.API.Services;

//shape of data coming IN from the client
public class CreateBookingRequest
{
    public string ClientName { get; set; } = string.Empty;
    public string ServiceDate { get; set; } = string.Empty;
}

public class BookingService
{
    private readonly AppDbContext _db;
    private readonly ILogger<BookingService> _logger;

    public BookingService(AppDbContext db, ILogger<BookingService> logger)
    {
        _db = db;
        _logger = logger;
    }

    //  Get all bookings
    public async Task<List<Booking>> GetAllAsync()
    {
        var bookings = await _db.Bookings
            .OrderBy(b => b.ServiceDate)
            .ToListAsync();

        _logger.LogInformation("Retrieved {Count} bookings.", bookings.Count);
        return bookings;
    }

    // get one booking
    public async Task<Booking?> GetByIdAsync(int id)
    {
        var booking = await _db.Bookings.FindAsync(id);

        if (booking is null)
            _logger.LogWarning("Booking {Id} not found.", id);

        return booking;
    }

    // Create a booking
    // Returns (booking, errorMessage)
    // If error is not null, something was rejected
    public async Task<(Booking? Booking, string? Error)> CreateAsync(CreateBookingRequest request)
    {
        // Rule 1: validate date format
        if (!DateOnly.TryParseExact(request.ServiceDate, "yyyy-MM-dd", out var serviceDate))
            return (null, "ServiceDate must be in yyyy-MM-dd format e.g. 2025-06-15");

        // Rule 2: no past dates
        if (serviceDate < DateOnly.FromDateTime(DateTime.UtcNow))
            return (null, "ServiceDate cannot be in the past.");

        // Rule 3: no Sundays
        if (serviceDate.DayOfWeek == DayOfWeek.Sunday)
            return (null, $"{serviceDate} is a Sunday. The plumber does not work on Sundays.");

        // Rule 4: no double booking (application level check)
        bool alreadyBooked = await _db.Bookings.AnyAsync(b => b.ServiceDate == serviceDate);
        if (alreadyBooked)
            return (null, $"{serviceDate} is already booked. Please choose another date.");

        var booking = new Booking
        {
            ClientName  = request.ClientName.Trim(),
            ServiceDate = serviceDate
        };

        _db.Bookings.Add(booking);

        try
        {
            await _db.SaveChangesAsync();
            _logger.LogInformation("Booking created: Id={Id} Client={Client} Date={Date}",
                booking.Id, booking.ClientName, booking.ServiceDate);
        }
        catch (DbUpdateException)
        {
            // Rule 4: database level catch — two requests slipped through at the same time
            _logger.LogWarning("Duplicate booking blocked by DB constraint for {Date}", serviceDate);
            return (null, $"{serviceDate} is already booked. Please choose another date.");
        }

        return (booking, null);
    }
}
