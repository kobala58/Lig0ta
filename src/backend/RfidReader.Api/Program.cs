using RfidReader.Api.Hubs;
using RfidReader.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Add SignalR for real-time communication
builder.Services.AddSignalR();

// Add CORS for React frontend
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp",
        policy =>
        {
            policy.WithOrigins("http://localhost:5173", "http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials();
        });
});

// Register RFID Reader Service as Singleton
builder.Services.AddSingleton<IRfidReaderService, RfidReaderService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowReactApp");

app.UseAuthorization();

app.MapControllers();

// Map SignalR Hub
app.MapHub<RfidHub>("/rfidHub");

// Start RFID Reader Service
var rfidService = app.Services.GetRequiredService<IRfidReaderService>();
_ = Task.Run(() => rfidService.StartReading());

app.Run();
