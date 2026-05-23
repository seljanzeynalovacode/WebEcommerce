using WebEcommerce.Models;

namespace WebEcommerce.Repositeries.Interfaces
{
    public interface IProductRepostory
    {
        // use crud operation
        Task<IEnumerable<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int id);
        Task<Product> AddAsync(Product product);
        Task<Product> UpdateAsync(Product product);
        Task<bool> DeleteAsync(int id);
    }
}
