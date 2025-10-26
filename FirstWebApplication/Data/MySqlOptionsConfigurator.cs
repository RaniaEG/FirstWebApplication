using Microsoft.EntityFrameworkCore.Infrastructure;

namespace FirstWebApplication
{
    static class MySqlOptionsConfigurator
    {
        public static void Configure(MySqlDbContextOptionsBuilder mySql)
        {
            mySql.EnableRetryOnFailure(5, TimeSpan.FromSeconds(10), null);
            mySql.CommandTimeout(60);
        }
    }
}
