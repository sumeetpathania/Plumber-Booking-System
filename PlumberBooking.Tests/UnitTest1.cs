using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using PlumberBooking.API.Data;
using PlumberBooking.API.Services;

namespace PlumberBooking.Tests;

public class BookingServiceTests
{
    // Creates a fresh in-memory database for each test
    // so tests never share state or affect each other
    private static AppDbContext CreateDb()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;
        return new AppDbContext(options);
    }

    private static BookingService CreateService(AppDbContext db)
    {
        return new BookingService(db, NullLogger<BookingService>.Instance);
    }

    // Helper to get next Monday from today
    private static string NextMonday()
    {
        var date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
        while (date.DayOfWeek != DayOfWeek.Monday)
            date = date.AddDays(1);
        return date.ToString("yyyy-MM-dd");
    }

    [Fact]
    public async Task ValidBooking_ReturnsBooking()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var (booking, error) = await service.CreateAsync(new CreateBookingRequest
        {
            ClientName = "John Smith",
            ServiceDate = NextMonday()
        });

        Assert.Null(error);
        Assert.NotNull(booking);
        Assert.Equal("John Smith", booking.ClientName);
    }

    [Fact]
    public async Task SundayBooking_ReturnsError()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var date = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
        while (date.DayOfWeek != DayOfWeek.Sunday)
            date = date.AddDays(1);

        var (booking, error) = await service.CreateAsync(new CreateBookingRequest
        {
            ClientName = "John Smith",
            ServiceDate = date.ToString("yyyy-MM-dd")
        });

        Assert.Null(booking);
        Assert.Contains("Sunday", error);
    }

    [Fact]
    public async Task DuplicateDate_ReturnsError()
    {
        using var db = CreateDb();
        var service = CreateService(db);
        var date = NextMonday();

        await service.CreateAsync(new CreateBookingRequest
        {
            ClientName = "John Smith",
            ServiceDate = date
        });

        var (booking, error) = await service.CreateAsync(new CreateBookingRequest
        {
            ClientName = "Jane Doe",
            ServiceDate = date
        });

        Assert.Null(booking);
        Assert.Contains("already booked", error);
    }

    [Fact]
    public async Task PastDate_ReturnsError()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var (booking, error) = await service.CreateAsync(new CreateBookingRequest
        {
            ClientName = "John Smith",
            ServiceDate = "2020-01-01"
        });

        Assert.Null(booking);
        Assert.Contains("past", error);
    }

    [Fact]
    public async Task BadDateFormat_ReturnsError()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var (booking, error) = await service.CreateAsync(new CreateBookingRequest
        {
            ClientName = "John Smith",
            ServiceDate = "not-a-date"
        });

        Assert.Null(booking);
        Assert.Contains("yyyy-MM-dd", error);
    }

    [Fact]
    public async Task GetById_NotFound_ReturnsNull()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var result = await service.GetByIdAsync(999);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAll_ReturnsAllBookings()
    {
        using var db = CreateDb();
        var service = CreateService(db);

        var date1 = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1));
        while (date1.DayOfWeek == DayOfWeek.Sunday) date1 = date1.AddDays(1);

        var date2 = date1.AddDays(1);
        while (date2.DayOfWeek == DayOfWeek.Sunday) date2 = date2.AddDays(1);

        await service.CreateAsync(new CreateBookingRequest { ClientName = "Alice", ServiceDate = date1.ToString("yyyy-MM-dd") });
        await service.CreateAsync(new CreateBookingRequest { ClientName = "Bob", ServiceDate = date2.ToString("yyyy-MM-dd") });

        var bookings = await service.GetAllAsync();

        Assert.Equal(2, bookings.Count);
    }
}