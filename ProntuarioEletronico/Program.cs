using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using ProntuarioEletronico.Application.Models;
using ProntuarioEletronico.Domain.Entidades;
using ProntuarioEletronico.Domain.Interfaces;
using ProntuarioEletronico.Infrastructure.Data.Context;
using ProntuarioEletronico.Infrastructure.Data.Repository;
using ProntuarioEletronico.Service.Services;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


// AutoMapper (forma correta .NET 8)
builder.Services.AddAutoMapper(typeof(Program).Assembly);

builder.Services.AddScoped(typeof(IBaseService<>), typeof(BaseService<>));
builder.Services.AddScoped(typeof(IBaseRepository<>), typeof(BaseRepository<>));
builder.Services.AddScoped<SessaoTerapiaService>();

builder.Services.AddDbContext<SqlServerContext>();

// DI - Repository e Service
builder.Services.AddScoped<IBaseRepository<Paciente>, BaseRepository<Paciente>>();
builder.Services.AddScoped<IBaseService<Paciente>, BaseService<Paciente>>();

builder.Services.AddScoped<IBaseRepository<SessaoTerapia>, BaseRepository<SessaoTerapia>>();
builder.Services.AddScoped<IBaseService<SessaoTerapia>, BaseService<SessaoTerapia>>();

var app = builder.Build();

// Pipeline HTTP
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
