using ModularMonolith.Integration.Api;
using ModularMonolith.Quality.Api;
using ModularMonolith.ServiceDefaults;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddIntegrationModule(builder.Configuration);
builder.Services.AddQualityModule(builder.Configuration);

var app = builder.Build();

app.MapDefaultEndpoints();
app.MapIntegrationEndpoints();

app.Run();
