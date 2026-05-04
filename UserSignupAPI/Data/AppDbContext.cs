using Microsoft.EntityFrameworkCore;
using UserSignupAPI.Models;

namespace UserSignupAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Task_Item> TodoItems { get; set; }
    }
}