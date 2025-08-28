using WebApiBoilerPlate.Domain.Entities;
using WebApiBoilerPlate.Domain.Interfaces;
using WebApiBoilerPlate.Infra.DbContext;
using Microsoft.EntityFrameworkCore;


namespace WebApiBoilerPlate.Infra.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ApplicationDbContext _context;

    public ProductRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(Product product)
        => await _context.Products.AddAsync(product);

    public async Task<IEnumerable<Product>> GetAllAsync()
        => await _context.Products.ToListAsync();

    public async Task<Product?> GetByIdAsync(Guid id)
        => await _context.Products.FirstOrDefaultAsync(p => p.Id == id);

    public async Task SaveChangesAsync()
        => await _context.SaveChangesAsync();
}
