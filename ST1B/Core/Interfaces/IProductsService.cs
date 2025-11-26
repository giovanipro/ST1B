using ST1B.UI.Modules.Products.Items;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace ST1B.Core.Interfaces
{
    public interface IProductsService
    {
        Task<List<ProductViewItem>> GetAllProductsAsync();
        Task<ProductViewItem> GetByIdAsync(int productId);

        // CORREÇÃO AQUI: Mudar o retorno para Task<ProductViewItem>
        Task<ProductViewItem> SaveProductAsync(ProductViewItem item);
        Task<ObservableCollection<PackagingViewItem>> GetAllPackagingsAsync();
        Task DeleteProductAsync(int productId);
    }
}