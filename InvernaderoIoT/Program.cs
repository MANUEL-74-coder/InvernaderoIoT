using Microsoft.EntityFrameworkCore;
using InvernaderoIoT.Data;
using InvernaderoIoT.Hubs;
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

// 1. Configurar la conexión a PostgreSQL (RF.ARQ.01)
var connectionString = builder.Configuration.GetConnectionString("PostgresConnection");
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseNpgsql(connectionString));

// 2. Agregar SignalR para tiempo real (Ilustración 1)
builder.Services.AddSignalR();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// 3. Mapear el Hub y los Controladores
app.MapControllers();
app.MapHub<InvernaderoHub>("/invernaderoHub");

app.Run();