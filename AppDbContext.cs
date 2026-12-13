using Microsoft.EntityFrameworkCore;

namespace EfCoreIntroLab;

public class AppDbContext : DbContext
{
    public DbSet<Student> Students => Set<Student>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=students_lab.db");
    }
}