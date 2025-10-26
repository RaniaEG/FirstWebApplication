using Microsoft.AspNetCore.Authentication.Cookies;

namespace FirstWebApplication
{

    static class CookieConfigurator
    {
        public static void Configure(CookieAuthenticationOptions options)
        {
            options.LoginPath = "/Account/Login";
            options.AccessDeniedPath = "/Account/AccessDenied";
        }
    }
}
