
using Microsoft.EntityFrameworkCore;

namespace Szallas_foglalasi_API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }
}
