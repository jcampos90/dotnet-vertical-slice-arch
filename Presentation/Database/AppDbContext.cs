using Microsoft.EntityFrameworkCore;
using Presentation.Entities;

namespace Presentation.Database;

public class AppDbContext: DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        
    }

    public DbSet<Article> Articles { get; set; }
}