using ChatSupport.Core.Interfaces;
using ChatSupport.Infrastructure.BackgroundServices;
using ChatSupport.Infrastructure.Data;
using ChatSupport.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Chat Support Queue API",
        Version = "v1",
        Description = "A real-time chat support queue management system with FIFO queuing, agent assignment based on seniority, shift management, and overflow handling."
    });
});

builder.Services.AddSingleton<IDataStore, InMemoryDataStore>();
builder.Services.AddSingleton<ITimeProvider, SimulatedTimeProvider>();
builder.Services.AddSingleton<IShiftService, ShiftService>();
builder.Services.AddSingleton<IAgentCoordinatorService, AgentCoordinatorService>();
builder.Services.AddSingleton<IQueueService, QueueService>();
builder.Services.AddSingleton<ISessionMonitorService, SessionMonitorService>();

builder.Services.AddHostedService<SessionMonitorBackgroundService>();
builder.Services.AddHostedService<ShiftManagerBackgroundService>();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Chat Support Queue API v1");
    });
}

app.UseCors("AllowAll");
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

await app.RunAsync();
