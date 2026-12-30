using Microsoft.EntityFrameworkCore;

namespace CollabBoard.Server.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
}
