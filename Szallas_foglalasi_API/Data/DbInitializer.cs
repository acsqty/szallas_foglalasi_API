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
        }
    }
}