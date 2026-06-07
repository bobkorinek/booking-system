using FestoolBookingSystem.Application.Reservations;
using FestoolBookingSystem.Application.Rooms;
using FestoolBookingSystem.Domain.Reservations;
using FestoolBookingSystem.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;

namespace FestoolBookingSystem
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllers();
            builder.Services.AddDbContext<BookingDbContext>(options =>
            {
                var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? "Data Source=festoolbooking.db";
                options.UseSqlite(connectionString);
            });
            builder.Services.AddScoped<IReservationRepository, ReservationRepository>();
            builder.Services.AddScoped<IRoomRepository, RoomRepository>();
            builder.Services.AddScoped<ReservationService>();
            builder.Services.AddScoped<RoomService>();
            builder.Services.AddOpenApi();

            var app = builder.Build();

            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<BookingDbContext>();
                db.Database.EnsureCreated();
            }

            if (app.Environment.IsDevelopment())
            {
                app.MapOpenApi();
            }

            app.UseHttpsRedirection();
            app.UseAuthorization();

            app.MapControllers();
            app.Run();
        }
    }
}
