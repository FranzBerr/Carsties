using AuctionService.Data;
// using AuctionService.RequestHelpers;
using Microsoft.EntityFrameworkCore;
// using Npgsql;
using AutoMapper;
// using AutoMapper.Extensions.Microsoft.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddControllers();
builder.Services.AddDbContext<AuctionDbContext>(options => 
{
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        npgsql => npgsql.EnableRetryOnFailure()
        );
});

// AutoMapper 16.x – manuelle Registrierung
// builder.Services.AddAutoMapper(cfg =>
// {
//     cfg.AddProfile<MappingProfiles>();
// });
builder.Services.AddAutoMapper(typeof(Program).Assembly);
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
    // Optional: Swagger
    // app.UseSwagger();
    // app.UseSwaggerUI();
}
// Configure the HTTP request pipeline.
// app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// seed
try
{
 DbInitializer.InitDb(app);   
}
catch (Exception e)
{
    
    Console.WriteLine(e);
}

app.Run();

