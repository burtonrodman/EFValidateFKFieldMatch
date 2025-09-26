using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace EFValidateFKFieldMatch;

/// <summary>
/// since we're not in a host application, provide this so ef tools can create an instance during migration operations.
/// </summary>
public class MyDbContextFactory : IDesignTimeDbContextFactory<MyDbContext>
{
    public const string LocalDbConnectionString = @"server=(localdb)\mssqllocaldb;Database=VisitingAngelsCorporateFrontend-dev;Trusted_Connection=true;";

    public MyDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<MyDbContext>()
            .UseSqlServer(LocalDbConnectionString)
            .Options;

        return new MyDbContext(options);
    }
}
