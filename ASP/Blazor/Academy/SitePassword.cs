using System.Security.Cryptography;
using System.Text;

namespace Academy;

// Простая защита сайта паролем (HTTP Basic). Пароль задаётся переменной окружения SITE_PASSWORD, в код он не записывается.
// Логин не проверяется, важен только пароль. Если переменная не задана, сайт закрыт (503).
public static class SitePasswordExtensions
{
    public static IApplicationBuilder UseSitePassword(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            string? password = Environment.GetEnvironmentVariable("SITE_PASSWORD");
            if (string.IsNullOrEmpty(password))
            {
                context.Response.StatusCode = StatusCodes.Status503ServiceUnavailable;
                await context.Response.WriteAsync("Site password is not configured.");
                return;
            }

            if (IsAuthorized(context.Request.Headers.Authorization.ToString(), password))
            {
                await next();
                return;
            }

            context.Response.Headers.WWWAuthenticate = "Basic realm=\"Academy\", charset=\"UTF-8\"";
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        });
    }

    static bool IsAuthorized(string header, string password)
    {
        const string prefix = "Basic ";
        if (!header.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)) return false;

        string decoded;
        try
        {
            decoded = Encoding.UTF8.GetString(Convert.FromBase64String(header[prefix.Length..]));
        }
        catch (FormatException)
        {
            return false;
        }

        int colon = decoded.IndexOf(':');
        if (colon < 0) return false;

        byte[] given = Encoding.UTF8.GetBytes(decoded[(colon + 1)..]);
        byte[] expected = Encoding.UTF8.GetBytes(password);
        return CryptographicOperations.FixedTimeEquals(given, expected);
    }
}
