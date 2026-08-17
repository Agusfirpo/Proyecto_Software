using Aplication.Interfaces;
using Aplication.Use_Case.Estudiantes;
using Aplication.Use_Case.Estudiantes.GetAll;
using Infraestructura.Command;
using Infraestructura.Persistence;
using Infraestructura.Querys;
using Microsoft.EntityFrameworkCore;
using System;

var builder = WebApplication.CreateBuilder(args);





// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// custom

builder.Services.AddDbContext<AppDBContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("LocalProjectConnection")));

builder.Services.AddScoped<IEstudianteQuery, EstudianteQuery>();
builder.Services.AddScoped<IEstudianteCommand, EstudianteCommand>();
builder.Services.AddScoped<IEstudianteService, EstudianteService>();
builder.Services.AddTransient<IServiceGetAll, ServiceGetAll>();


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

app.Run();
