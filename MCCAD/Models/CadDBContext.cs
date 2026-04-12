using Microsoft.EntityFrameworkCore;

namespace MCCAD.Models;

public class CadDBContext : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseLazyLoadingProxies()
            .UseNpgsql("Host=localhost;User id=postgres;Password=1234;Database=cad_db");
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Drawing> Drawings { get; set; }
    public DbSet<Collaborators> Collaborators { get; set; }
    public DbSet<Team> Teams { get; set; }
    public DbSet<Membership> Memberships { get; set; }
    
    public static readonly CadDBContext Instance = new();
    public static User User;
}