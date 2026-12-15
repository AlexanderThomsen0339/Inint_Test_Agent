using SignalExchange.Core.Signals.Services;
using SignalExchange.Managers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

// Hver service og manager registreres her, så de kan injiceres gennem konstruktøren.
builder.Services.AddScoped<ISignalService, SignalService>();
builder.Services.AddSingleton<IControlSystemManager, ControlSystemManager>();

var app = builder.Build();

app.MapControllers();

app.Run();
