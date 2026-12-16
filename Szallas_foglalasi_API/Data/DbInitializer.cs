
using Microsoft.EntityFrameworkCore;
using Szallas_foglalasi_API.Models;

namespace Szallas_foglalasi_API.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            // Szobatípusok
            if (!await context.RoomTypes.AnyAsync())
            {
                context.RoomTypes.AddRange(
                    new RoomType
                    {
                        Name = "Egyágyas",
                        Capacity = 1,
                        PricePerNight = 12000,
                        Description = "Egy fő részére"
                    },
                    new RoomType
                    {
                        Name = "Kétágyas",
                        Capacity = 2,
                        PricePerNight = 18000,
                        Description = "Két fő részére"
                    },
                    new RoomType
                    {
                        Name = "Családi",
                        Capacity = 4,
                        PricePerNight = 28000,
                        Description = "Családok részére"
                    }
                );

                await context.SaveChangesAsync();
            }

            // Szobák
            if (!await context.Rooms.AnyAsync())
            {
                context.Rooms.AddRange(
                    new Room { Number = 101, Floor = 1, RoomTypeId = 1, IsActive = true },
                    new Room { Number = 102, Floor = 1, RoomTypeId = 2, IsActive = true },
                    new Room { Number = 103, Floor = 1, RoomTypeId = 2, IsActive = true },
                    new Room { Number = 104, Floor = 1, RoomTypeId = 1, IsActive = true },
                    new Room { Number = 201, Floor = 2, RoomTypeId = 3, IsActive = true },
                    new Room { Number = 202, Floor = 2, RoomTypeId = 3, IsActive = true },
                    new Room { Number = 203, Floor = 2, RoomTypeId = 2, IsActive = true },
                    new Room { Number = 204, Floor = 2, RoomTypeId = 2, IsActive = true }
                );

                await context.SaveChangesAsync();
            }

            // Vendégek
            if (!await context.Guests.AnyAsync())
            {
                context.Guests.AddRange(
                    new Guest
                    {
                        Name = "Kovács Péter",
                        Email = "peter@example.com",
                        Phone = "301234567",
                        RegisteredAt = DateTime.UtcNow
                    },
                    new Guest
                    {
                        Name = "Nagy Anna",
                        Email = "anna@example.com",
                        Phone = "302345678",
                        RegisteredAt = DateTime.UtcNow
                    },
                    new Guest
                    {
                        Name = "Tóth Gábor",
                        Email = "gabor@example.com",
                        Phone = "303456789",
                        RegisteredAt = DateTime.UtcNow
                    },
                    new Guest
                    {
                        Name = "Szabó Eszter",
                        Email = "eszter@example.com",
                        Phone = "304567890",
                        RegisteredAt = DateTime.UtcNow
                    },
                    new Guest
                    {
                        Name = "Kiss Balázs",
                        Email = "balazs@example.com",
                        Phone = "305678901",
                        RegisteredAt = DateTime.UtcNow
                    }
                );

                await context.SaveChangesAsync();
            }

            // Foglalások
            var bookingSeeds = new[]
            {
                new
                {
                    GuestEmail = "anna@example.com",
                    RoomNumber = 102,
                    CheckIn = new DateTime(2027, 1, 20),
                    CheckOut = new DateTime(2027, 1, 22),
                    NumberOfGuests = 2,
                    Status = "Függő"
                },
                new
                {
                    GuestEmail = "gabor@example.com",
                    RoomNumber = 103,
                    CheckIn = new DateTime(2027, 1, 21),
                    CheckOut = new DateTime(2027, 1, 24),
                    NumberOfGuests = 2,
                    Status = "Megerősített"
                },
                new
                {
                    GuestEmail = "eszter@example.com",
                    RoomNumber = 104,
                    CheckIn = new DateTime(2027, 1, 25),
                    CheckOut = new DateTime(2027, 1, 28),
                    NumberOfGuests = 1,
                    Status = "Megerősített"
                },
                new
                {
                    GuestEmail = "balazs@example.com",
                    RoomNumber = 201,
                    CheckIn = new DateTime(2026, 12, 14),
                    CheckOut = new DateTime(2026, 12, 17),
                    NumberOfGuests = 3,
                    Status = "Bejelentkezett"
                },
                new
                {
                    GuestEmail = "peter@example.com",
                    RoomNumber = 202,
                    CheckIn = new DateTime(2026, 12, 14),
                    CheckOut = new DateTime(2026, 12, 18),
                    NumberOfGuests = 4,
                    Status = "Bejelentkezett"
                },
                new
                {
                    GuestEmail = "anna@example.com",
                    RoomNumber = 203,
                    CheckIn = new DateTime(2026, 11, 1),
                    CheckOut = new DateTime(2026, 11, 4),
                    NumberOfGuests = 2,
                    Status = "Kijelentkezett"
                },
                new
                {
                    GuestEmail = "gabor@example.com",
                    RoomNumber = 204,
                    CheckIn = new DateTime(2026, 10, 10),
                    CheckOut = new DateTime(2026, 10, 12),
                    NumberOfGuests = 2,
                    Status = "Kijelentkezett"
                },
                new
                {
                    GuestEmail = "eszter@example.com",
                    RoomNumber = 101,
                    CheckIn = new DateTime(2027, 2, 1),
                    CheckOut = new DateTime(2027, 2, 4),
                    NumberOfGuests = 1,
                    Status = "Lemondott"
                },
                new
                {
                    GuestEmail = "balazs@example.com",
                    RoomNumber = 102,
                    CheckIn = new DateTime(2027, 3, 1),
                    CheckOut = new DateTime(2027, 3, 3),
                    NumberOfGuests = 2,
                    Status = "Lemondott"
                },

                new
                {
                    GuestEmail = "peter@example.com",
                    RoomNumber = 103,
                    CheckIn = new DateTime(2027, 4, 10),
                    CheckOut = new DateTime(2027, 4, 13),
                    NumberOfGuests = 2,
                    Status = "Függő"
                }
            };

            foreach (var seed in bookingSeeds)
            {
                bool alreadyExists = await context.Bookings.AnyAsync(b =>
                    b.Guest.Email == seed.GuestEmail &&
                    b.Room.Number == seed.RoomNumber &&
                    b.CheckIn == seed.CheckIn);

                if (alreadyExists)
                    continue;

                var guest = await context.Guests
                    .FirstAsync(g => g.Email == seed.GuestEmail);

                var room = await context.Rooms
                    .Include(r => r.RoomType)
                    .FirstAsync(r => r.Number == seed.RoomNumber);

                int nights = (seed.CheckOut - seed.CheckIn).Days;

                var booking = new Booking
                {
                    GuestId = guest.Id,
                    RoomId = room.Id,
                    CheckIn = seed.CheckIn,
                    CheckOut = seed.CheckOut,
                    NumberOfGuests = seed.NumberOfGuests,
                    Status = seed.Status,
                    TotalPrice = nights * room.RoomType.PricePerNight,
                    CreatedAt = DateTime.UtcNow
                };

                context.Bookings.Add(booking);
            }

            await context.SaveChangesAsync();

            // Értékelések
            var completedBookings = await context.Bookings
                .Where(b => b.Status == "Kijelentkezett")
                .OrderBy(b => b.Id)
                .ToListAsync();

            if (completedBookings.Count >= 2)
            {
                var firstBooking = completedBookings[0];
                var secondBooking = completedBookings[1];

                if (!await context.Reviews.AnyAsync(r =>
                    r.BookingId == firstBooking.Id))
                {
                    context.Reviews.Add(new Review
                    {
                        BookingId = firstBooking.Id,
                        Rating = 5,
                        Comment = "Nagyon elégedettek voltunk a szállással.",
                        CreatedAt = DateTime.UtcNow
                    });
                }

                if (!await context.Reviews.AnyAsync(r =>
                    r.BookingId == secondBooking.Id))
                {
                    context.Reviews.Add(new Review
                    {
                        BookingId = secondBooking.Id,
                        Rating = 4,
                        Comment = "Kényelmes szoba, kedves kiszolgálás.",
                        CreatedAt = DateTime.UtcNow
                    });
                }

                await context.SaveChangesAsync();
            }
        }
    }
}
