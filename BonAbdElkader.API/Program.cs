using BonAbdElkader.API.Common;
using BonAbdElkader.API.CustomMiddelWares;
using DomainLayer.Contract;
using DomainLayer.Entity;
using InfrastructureLayer.Common;
using InfrastructureLayer.Database;
using InfrastructureLayer.Repository;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ServicesLayer.Abstraction;
using ServicesLayer.Common;
using ServicesLayer.Service;
using StackExchange.Redis;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllers();
// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddIdentity<User, IdentityRole>(options =>
{
    options.SignIn.RequireConfirmedEmail = true;
    options.User.RequireUniqueEmail = true;
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 6;
    options.Password.RequiredUniqueChars = 0;

}).AddEntityFrameworkStores<BonDbContext>()
.AddDefaultTokenProviders();


builder.Services.RegisterService(builder.Configuration);
builder.Services.AddRepository();
builder.Services.AddService();


var app = builder.Build();

app.UseExceptionHandler("/error");
//using var scope = app.Services.CreateScope();
//var service = scope.ServiceProvider.GetRequiredService<IDataSeed>();
//await service.Insert();

// Configure the HTTP request pipeline.
app.UseMiddleware<CustomExceptionHandlerMiddelWare>();

app.UseSwagger();
app.UseSwaggerUI();


app.UseHttpsRedirection();

app.UseFileServer(); // app.UseFileServer() = app.UseDefaultFiles() + app.UseStaticFiles()
//app.UseDefaultFiles();
//app.UseStaticFiles();

app.UseRouting();
app.UseCors("Frontend");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
//app.MapStaticAssets();

app.Run();