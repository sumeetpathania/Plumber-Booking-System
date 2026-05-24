using PlumberBooking.API.Data;
using PlumberBooking.API.Middleware;
using PlumberBooking.API.Services;
using Microsoft.EntityFrameworkCore;
using Serilog;

// Setup Serilog before anything else so even startup errors get logged
Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .WriteTo.File("logs/plumber-.log", rollingInterval: RollingInterval.Day)
    .CreateLogger();

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog();

// Register services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register the database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite("Data Source=plumber.db"));

// Register our booking service
// Scoped = one instance created per request, disposed when request ends
builder.Services.AddScoped<BookingService>();

var app = builder.Build();

// Create the database file and tables if they don't exist yet
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.EnsureCreated();
}

// Middleware pipeline - order matters
app.UseMiddleware<ExceptionMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

Log.Information("Plumber Booking API is starting...");

app.Run();