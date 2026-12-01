using HomeworkTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace HomeworkTracker.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Homework> Homeworks => Set<Homework>();
}
