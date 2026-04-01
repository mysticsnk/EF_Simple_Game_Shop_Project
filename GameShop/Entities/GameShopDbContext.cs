using Microsoft.EntityFrameworkCore;
using DotNetEnv;

namespace GameShop.Entities;

public class GameShopDbContext : DbContext
{
    public DbSet<Game> Games => Set<Game>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        Env.Load("../../../");
        optionsBuilder.UseSqlServer(Environment.GetEnvironmentVariable("CONNECTION_STRING"));
    }
}