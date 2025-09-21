using Microsoft.Data.SqlClient;
using Npgsql;
using SistemaCalidadBackend.Repositories.Implementation;
using SistemaCalidadBackend.Repositories.Interface;
using SistemaCalidadBackend.Services.Implementation;
using SistemaCalidadBackend.Services.Interface;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<iModuleService, ModuleService>();
builder.Services.AddScoped<iModuleRepository, ModuleRepository>();


//builder.Services.AddScoped<SqlConnection>(sp =>
//    new SqlConnection(sp.GetRequiredService<IConfiguration>().GetConnectionString("SqlServerConnection"))
//);

builder.Services.AddScoped<NpgsqlConnection>(sp =>
    new NpgsqlConnection(sp.GetRequiredService<IConfiguration>().GetConnectionString("PostgreSqlConnection"))
);

// Configuración de CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            // Permite el origen de tu frontend (ajusta según sea necesario)
            policy.WithOrigins("http://localhost:3000")
                  .AllowAnyHeader()
                  .AllowAnyMethod()
                  .AllowCredentials(); // Si necesitas enviar cookies o autenticación
        });
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("AllowFrontend");

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
