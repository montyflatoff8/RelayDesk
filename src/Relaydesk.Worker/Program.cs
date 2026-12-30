using Relaydesk.Worker;

HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

builder.Services.AddHostedService<StartupLogService>();

IHost host = builder.Build();

await host.RunAsync();
