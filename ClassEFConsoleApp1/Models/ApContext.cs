using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ClassEFConsoleApp1.Models;

public class ApContext : DbContext
{
    public DbSet<Books> Books => Set<Books>();

    public ApContext()
    {
        Database.EnsureCreated();
    }

    override protected void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=Library.db");
    }

    override protected void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Books>().HasData(
            new Books(1, "Sherlok Holms", "Jon Still", "Detective", 2008),
            new Books(2,"The Silent Patient", "Alex Michaelides", "Thriller", 2019),
            new Books(3,"Dune", "Frank Herbert", "Science Fiction", 1965),
            new Books(4, "Pride and Prejudice", "Jane Austen", "Romance", 1813),
            new Books(5,"Sapiens", "Yuval Noah Harari", "Non-fiction", 2011)
            );
    }
}