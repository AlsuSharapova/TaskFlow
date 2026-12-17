using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using TaskFlow.Data;
using TaskFlow.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddEndpointsApiExplorer(); // собирает информацию об эндпоинтах
builder.Services.AddSwaggerGen();           // генерирует описание API

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<ITodoService, TodoService>();

builder.Services.AddProblemDetails();

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();    // JSON с описанием API
    app.UseSwaggerUI();  // страница для тестирования
}

app.UseHttpsRedirection();
app.MapControllers();

app.Run();