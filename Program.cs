using Microsoft.EntityFrameworkCore;
using pr14server.DB;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Подключение к БД (как у друга)
string connection = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<ExamContext>(op => op.UseSqlServer(connection));

// Learn more about configuring Swagger/OpenAPI
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run("http://0.0.0.0:5102");