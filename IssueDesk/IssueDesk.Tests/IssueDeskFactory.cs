using System.Data.Common;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;

namespace IssueDesk.Tests;

public class IssueDeskFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.ConfigureServices(services =>
        {
            var oldDatabaseConfiguration = services.SingleOrDefault(
                service =>
                    service.ServiceType ==
                    typeof(IDbContextOptionsConfiguration<IssueDbContext>));

            if (oldDatabaseConfiguration != null)
                services.Remove(oldDatabaseConfiguration);

            services.AddSingleton<DbConnection>(_ =>
            {
                var connection =
                    new SqliteConnection("Data Source=:memory:");

                connection.Open();

                return connection;
            });

            services.AddDbContext<IssueDbContext>((services, options) =>
            {
                DbConnection connection =
                    services.GetRequiredService<DbConnection>();

                options.UseSqlite(connection);
            });
        });
    }
}