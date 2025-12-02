using hmWevAPI.Data;
using hmWevAPI.Repositories;
using hmWevAPI.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddScoped<IProudctRepository,ProudctRepository>();
builder.Services.AddScoped<IBasketRepository,BasketRepository>();
builder.Services.AddScoped<IUserRepository,UserRepository>();
builder.Services.AddScoped<IProudctService,ProudctService>();
builder.Services.AddScoped<IBasketService, BasketService>();
builder.Services.AddScoped<IUserServies, UserServies>();
builder.Services.AddDbContext<BigByteContext>(options =>
            options.UseSqlServer("Server=srv2\\pupils;DataBase=329228977_bigByte1;Integrated Security=SSPI;Persist Security Info=False;TrustServerCertificate=True;"));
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
