
using WebApiBoilerPlate.Application.DTO;
using Microsoft.EntityFrameworkCore;

using WebApiBoilerPlate.Application.Interfaces;
using WebApiBoilerPlate.Domain.Entities;
using WebApiBoilerPlate.Domain.Interfaces;
using WebApiBoilerPlate.Infra.DbContext;

namespace WebApiBoilerPlate.Application.Service  // 🟡 Watch the namespace — use "Service" or "Services" consistently
{
    public class ProductService : IProductService
    {
        private readonly ApplicationDbContext _context;

        public ProductService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Product>> GetAllProductsAsync()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(Guid id)
        {
            return await _context.Products.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Product> CreateProductAsync(Product product)
        {
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return product;
        }

        public async Task UpdateProductAsync(Product product)
        {
            _context.Products.Update(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteProductAsync(Guid id)
        {
            var product = await GetProductByIdAsync(id);
            if (product == null) return;
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}

