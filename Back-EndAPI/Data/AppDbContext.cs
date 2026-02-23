using ClassLibrary.Entities;
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{

    // ✅ ADD THIS
    public DbSet<EmployeeEntity> Employees => Set<EmployeeEntity>();

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }
}