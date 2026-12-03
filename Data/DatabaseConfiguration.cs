using Microsoft.EntityFrameworkCore;
using Npgsql;
namespace WtLab12Music.Razor.Data;
public static class DatabaseConfiguration
{
    public static string GetConnectionString(IConfiguration config)
    {
        string? url = config["DATABASE_URL"];
        NpgsqlConnectionStringBuilder cs;
        if (!string.IsNullOrWhiteSpace(url))
        {
            var uri = new Uri(url);
            var credentials = uri.UserInfo.Split(':', 2);
            if ((uri.Scheme != "postgres" && uri.Scheme != "postgresql") || credentials.Length != 2)
                throw new InvalidOperationException("Invalid PostgreSQL DATABASE_URL.");
            cs = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host, Port = uri.Port > 0 ? uri.Port : 5432,
                Database = Uri.UnescapeDataString(uri.AbsolutePath.TrimStart('/')),
                Username = Uri.UnescapeDataString(credentials[0]), Password = Uri.UnescapeDataString(credentials[1]),
                SslMode = SslMode.Require
            };
        }
        else
        {
            var value = config.GetConnectionString("DefaultConnection");
            if (string.IsNullOrWhiteSpace(value))
                throw new InvalidOperationException("Set DATABASE_URL or ConnectionStrings__DefaultConnection.");
            cs = new NpgsqlConnectionStringBuilder(value);
        }
        cs.MaxPoolSize = 5;
        cs.ApplicationName = "wt12-razor-shkred";
        return cs.ConnectionString;
    }
    public static void Configure(DbContextOptionsBuilder options, IConfiguration config) =>
        options.UseNpgsql(GetConnectionString(config), npgsql =>
            npgsql.MigrationsHistoryTable("__EFMigrationsHistory", AppDbContext.Schema));
}
