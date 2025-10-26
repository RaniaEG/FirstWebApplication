using Microsoft.EntityFrameworkCore;

namespace FirstWebApplication
{
    static class DbConfigurator
    {
        public static string ConnectionString;

        // Use a fixed version; do NOT use AutoDetect at design time.
        public static ServerVersion ServerVersion = new MySqlServerVersion(new Version(11, 8, 3));
        // For MariaDB: public static ServerVersion ServerVersion = new MariaDbServerVersion(new Version(11, 4, 2));

        public static void Configure(DbContextOptionsBuilder options)
        {
            options.UseMySql(ConnectionString, ServerVersion, MySqlOptionsConfigurator.Configure);
        }
    }
}
