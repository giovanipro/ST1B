using ST1B.Core.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ST1B.Core.Interfaces
{
    public interface IProductsRepository
    {
        Task<List<Product>> GetAllAsync();
        Task<Product> GetByIdAsync(int productId);

        // MANTIDO: O AddAsync que retorna o Product (agora obrigatório para obter o novo ID)
        Task<Product> AddAsync(Product entity);

        Task UpdateAsync(Product product);
        Task DeleteAsync(int productId);
        Task<List<Packaging>> GetAllPackagingsAsync();
        Task<Product> GetProductWithDetailsAsync(int productId);
    }
}