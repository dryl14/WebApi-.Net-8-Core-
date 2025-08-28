using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using WebApiBoilerPlate.Domain.Entities;

namespace WebApiBoilerPlate.Infra.DbContext;

public class ApplicationDbContext : Microsoft.EntityFrameworkCore.DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options) { }

    public DbSet<Product> Products => Set<Product>();


}
