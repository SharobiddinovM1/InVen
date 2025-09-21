using InVen.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InVen.DataAccess.Context;

public class AppDbContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlServer("Server=M1;Database=StadiumBookingDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");
    }

    public DbSet<Product> Products { get; set; }
    public DbSet<Client> Clients { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<Category> Categorys { get; set; }
}
