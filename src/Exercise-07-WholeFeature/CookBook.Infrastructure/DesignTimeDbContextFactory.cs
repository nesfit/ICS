using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace CookBook.Infrastructure;

/// <summary>
/// Used only by the command dotnet ef. It needs to know which database the migrations are for.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<CookBookDbContext>
{
    public CookBookDbContext CreateDbContext(string[] args)
        => new(new DbContextOptionsBuilder<CookBookDbContext>()
            .UseSqlite("Data Source=cookbook.db")
            .Options);
}
