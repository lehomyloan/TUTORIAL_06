using Microsoft.Extensions.Hosting;
using System.Runtime.InteropServices;

var builder = Host.CreateDefaultBuilder(args);

if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
{
    builder.UseWindowsService();
}

builder.ConfigureServices(services =>
{
    services.AddHostedService<Worker>();
});

await builder.Build().RunAsync();