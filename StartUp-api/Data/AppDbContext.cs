using Microsoft.EntityFrameworkCore;
using StartUp_api.Models;

namespace StartUp_api.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<User> Users { get; set; } // DbSet for User entity
    }
}
