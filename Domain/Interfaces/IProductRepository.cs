using WebApiBoilerPlate.Domain.Entities;

namespace WebApiBoilerPlate.Domain.Interfaces
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(Guid id);
        Task<IEnumerable<Product>> GetAllAsync();
        Task AddAsync(Product product);
        Task SaveChangesAsync();
    }
}
