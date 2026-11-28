using firstProj.Models;
using Microsoft.EntityFrameworkCore;

namespace firstProj.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<TaskItem> Tasks { get; set; }
        public DbSet<Categories> Categories { get; set; }
    }
}