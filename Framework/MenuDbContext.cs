using Microsoft.EntityFrameworkCore;
using Domain.Models;

public class MenuDbContext : DbContext
{
    public MenuDbContext(DbContextOptions<MenuDbContext> options)
        : base(options)
    {
    }

    public DbSet<Menu> Menu { get; set; }
}