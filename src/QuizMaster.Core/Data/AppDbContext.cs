using Microsoft.EntityFrameworkCore;

namespace QuizMaster.Core.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
}
