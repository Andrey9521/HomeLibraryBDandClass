using Microsoft.EntityFrameworkCore;

namespace ClassEFConsoleApp1.Models
;
public class AplicationContext : DbContext
{
    public DbSet<Users> Users => Set<Users>();

    public AplicationContext()
    {
        Database.EnsureCreated();
    }

    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=helloapp.db");
    }
}