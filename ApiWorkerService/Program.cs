using ApiWorkerService;
using ApiWorkerService.Services;

var builder = Host.CreateApplicationBuilder(args);

// Permite ejecutarse como Windows Service
builder.Services.AddWindowsService();

// Registrar HttpClient
builder.Services.AddHttpClient<ApiClientService>();

// Registrar Worker
builder.Services.AddHostedService<Worker>();

var host = builder.Build();
await host.RunAsync();
