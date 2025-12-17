using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace MazeMcp.Web;

public static class WebHosting
{
    public static IHost CreateWebHost(int port, WebSocketHub webSocketHub)
    {
        var builder = WebApplication.CreateBuilder(new WebApplicationOptions
        {
            WebRootPath = "wwwroot"
        });

        builder.WebHost.ConfigureKestrel(options =>
        {
            options.ListenLocalhost(port);
        });

        var app = builder.Build();

        app.UseWebSockets();

        app.Map("/ws", async context =>
        {
            await webSocketHub.HandleConnectionAsync(context);
        });

        app.UseDefaultFiles();
        app.UseStaticFiles();

        return app;
    }
}
