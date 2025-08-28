using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;
using WebApiBoilerPlate.Application.Interfaces;
using WebApiBoilerPlate.Domain.Entities;
using WebApiBoilerPlate.Domain.Interfaces;
using WebApiBoilerPlate.Infra.DbContext;
using WebApiBoilerPlate.Infra.Repositories;
using WebApiBoilerPlate.Application.Service;

var builder = WebApplication.CreateBuilder(args);

// EF Core
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    //options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
options.UseInMemoryDatabase("MyInMemoryDb"));


// DI
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ProductService>();

builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddControllers()
    .AddNewtonsoftJson();


var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

    db.Products.AddRange(
        new Product { Id = Guid.NewGuid(), Name = "Test Product 1", Price = 10.99M },
        new Product { Id = Guid.NewGuid(), Name = "Test Product 2", Price = 20.49M }
    );

    db.SaveChanges();
}

app.Run();

app.Run();
