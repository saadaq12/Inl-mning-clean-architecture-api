using Microsoft.EntityFrameworkCore;
using domain.Entities;

namespace infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Här talar vi om vilka tabeller som ska finnas i databasen
    public DbSet<Product> Products { get; set; }
    public DbSet<Category> Categories { get; set; }
}