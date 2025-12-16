using SampleApi.Models;
using Microsoft.EntityFrameworkCore;

namespace SampleApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Users> Users { get; set; }
    }
}
