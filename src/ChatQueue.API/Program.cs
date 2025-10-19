using ChatQueue.Application.Commands;
using ChatQueue.Application.Services;
using ChatQueue.Domain.Services;
using ChatQueue.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// MediatR
builder.Services.AddMediatR(cfg =>
    cfg.RegisterServicesFromAssembly(typeof(CreateChatSessionCommand).Assembly));

// Services
builder.Services.AddSingleton<CapacityCalculationService>();
builder.Services.AddSingleton<TeamService>();
builder.Services.AddSingleton<IQueueCoordinatorService, QueueCoordinatorService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.Run();
