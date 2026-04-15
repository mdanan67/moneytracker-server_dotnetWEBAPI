using Microsoft.EntityFrameworkCore;
using pocker_server.model;
using AutoMapper;
using pocker_server.Reposotory.Interfaces;
using pocker_server.Reposotory.Classes;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers();
builder.Services.AddSingleton(new MapperConfiguration(cfg =>
{
    cfg.AddMaps(AppDomain.CurrentDomain.GetAssemblies());
}).CreateMapper());

builder.Services.AddDbContext<AppDbContext>(x => x.UseNpgsql(builder.Configuration.GetConnectionString("MyConn")));
builder.Services.AddScoped<IUser, UserReposotory>();
var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.MapGet("/", () =>
{
    return ("Hello World");
});
app.UseHttpsRedirection();
app.MapControllers();

app.Run();