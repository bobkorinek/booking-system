using FestoolBookingSystem.Domain.Reservations;
using Microsoft.EntityFrameworkCore;

namespace FestoolBookingSystem.Infrastructure.EF
{
    internal sealed class BookingDbContext(DbContextOptions<BookingDbContext> options) : DbContext(options)
    {
        public DbSet<Room> Rooms => Set<Room>();
        public DbSet<Reservation> Reservations => Set<Reservation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>(entity =>
            {
                entity.ToTable("Rooms");
                entity.HasKey(room => room.Id);
                entity.Property(room => room.Id)
                    .HasConversion(id => id.Value, value => new RoomId(value))
                    .ValueGeneratedNever();
                entity.Property(room => room.Name).IsRequired();
                entity.Property(room => room.Capacity).IsRequired();
                entity.OwnsOne(room => room.Location, location =>
                {
                    location.Property(value => value.Building).HasColumnName("Building").IsRequired();
                    location.Property(value => value.Floor).HasColumnName("Floor").IsRequired();
                });
                entity.OwnsMany(room => room.Equipment, equipment =>
                {
                    equipment.ToTable("RoomEquipment");
                    equipment.WithOwner().HasForeignKey("RoomId");
                    equipment.Property<int>("Id").ValueGeneratedOnAdd();
                    equipment.HasKey("Id");
                    equipment.Property(item => item.Name).IsRequired();
                });
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.ToTable("Reservations");
                entity.HasKey(reservation => reservation.Id);
                entity.Property(reservation => reservation.Id)
                    .HasConversion(id => id.Value, value => new ReservationId(value))
                    .ValueGeneratedNever();
                entity.Property(reservation => reservation.RoomId)
                    .HasConversion(id => id.Value, value => new RoomId(value))
                    .IsRequired();
                entity.Property(reservation => reservation.Name).IsRequired();
                entity.Property(reservation => reservation.BookedFor).IsRequired();
                entity.Property(reservation => reservation.StartsAt).IsRequired();
                entity.Property(reservation => reservation.EndsAt).IsRequired();
                entity.Property(reservation => reservation.NumberOfAttendees).IsRequired();
                entity.HasIndex(reservation => new { reservation.RoomId, reservation.StartsAt, reservation.EndsAt });
            });
        }
    }
}
