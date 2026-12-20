using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DigitalMarketingAgency.DAL.Data;

/// <summary>
/// Used only by EF Core tooling (dotnet ef migrations ...). The connection string can be
/// overridden with the GDS_CONNECTION environment variable.
/// </summary>
public class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var connectionString = Environment.GetEnvironmentVariable("GDS_CONNECTION")
            ?? "Server=(localdb)\\mssqllocaldb;Database=DigitalMarketingAgencyDb;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True";

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlServer(connectionString)
            .Options;

        return new ApplicationDbContext(options);
    }
}
