using Microsoft.EntityFrameworkCore;

namespace CollabBoard.Server.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Board> Boards => Set<Board>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<User>(e =>
        {
            e.Property(u => u.Nick).HasMaxLength(32);
            e.Property(u => u.Color).HasMaxLength(7);
            e.HasIndex(u => u.TokenHash).IsUnique();
        });

        b.Entity<Board>(e =>
        {
            e.Property(x => x.Name).HasMaxLength(100);
            e.HasIndex(x => x.UpdatedAt);
        });
    }
}
