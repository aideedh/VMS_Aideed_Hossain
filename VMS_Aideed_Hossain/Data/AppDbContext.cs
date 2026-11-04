using Microsoft.EntityFrameworkCore;
using VMS_Aideed_Hossain.Models;

namespace VMS_Aideed_Hossain.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Vehicle> Vehicles { get; set; }
    }
}
