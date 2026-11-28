using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Project_RED.Models;

namespace Project_RED.Models
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Student> Students { get; set; } = null!;
        public DbSet<Teacher> Teachers { get; set; } = null!;
        public DbSet<Course> Courses { get; set; } = null!;
        public DbSet<Enrollment> Enrollments { get; set; } = null!;
        public DbSet<Assignment> Assignments { get; set; }
    }
}