using HelpDeskSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HelpDeskSystem.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    // таблицы в базе данных
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<AppUser> Users => Set<AppUser>();
    public DbSet<TicketEvent> TicketEvents => Set<TicketEvent>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // имена ролей и логины не должны повторяться
        modelBuilder.Entity<Role>().HasIndex(x => x.Name).IsUnique();
        modelBuilder.Entity<AppUser>().HasIndex(x => x.UserName).IsUnique();

        // описание не длиннее 1000 символов
        modelBuilder.Entity<TicketEvent>()
            .Property(x => x.Description)
            .HasMaxLength(1000);

        // начальные данные 
        modelBuilder.Entity<Role>().HasData(
            new Role { Id = 1, Name = "Admin" },
            new Role { Id = 2, Name = "Analyst" },
            new Role { Id = 3, Name = "Operator" }
        );

        modelBuilder.Entity<AppUser>().HasData(
            new AppUser { Id = 1, UserName = "admin", PasswordHash = "Admin123!", RoleId = 1, IsActive = true },
            new AppUser { Id = 2, UserName = "analyst", PasswordHash = "Analyst123!", RoleId = 2, IsActive = true },
            new AppUser { Id = 3, UserName = "operator", PasswordHash = "Operator123!", RoleId = 3, IsActive = true }
        );
    }
}