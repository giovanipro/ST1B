using ST1B.Core.Entities;
using ST1B.Core.Interfaces;
using ST1B.UI.Modules.Products.Items;
using System.Collections.ObjectModel;

namespace ST1B.Core.Services
{
    public class ProductsService : IProductsService
    {
        private readonly IProductsRepository _productsRepository;

        public ProductsService(IProductsRepository productsRepository)
        {
            _productsRepository = productsRepository;
        }

        public async Task<List<ProductViewItem>> GetAllProductsAsync()
        {
            var products = await _productsRepository.GetAllAsync();

            // Usa a conversão centralizada em ProductViewItem
            return products.Select(ProductViewItem.FromProduct).ToList();
        }

        public async Task<ProductViewItem> GetByIdAsync(int productId)
        {
            var product = await _productsRepository.GetByIdAsync(productId);

            // Usa a conversão centralizada
            return product != null ? ProductViewItem.FromProduct(product) : null;
        }

        public async Task<ProductViewItem> SaveProductAsync(ProductViewItem item)
        {
            var product = ProductViewItem.ToProduct(item);

            if (product.product_id == 0)
            {
                // === LÓGICA DE ADIÇÃO (CHAVE AQUI) ===
                // 1. Chama AddAsync, que retorna a entidade com o novo ID.
                var addedProduct = await _productsRepository.AddAsync(product);

                // 2. Converte o modelo de domínio (COM ID) de volta para ProductViewItem.
                // Isso garante que o ProductViewItem retornado tenha o ProductId preenchido.
                return ProductViewItem.FromProduct(addedProduct);
            }
            else
            {
                // === LÓGICA DE ATUALIZAÇÃO ===
                await _productsRepository.UpdateAsync(product);

                // Retorna o item de entrada, pois o repositório já atualizou o banco.
                return item;
            }
        }

        public async Task<ObservableCollection<PackagingViewItem>> GetAllPackagingsAsync()
        {
            var packagings = await _productsRepository.GetAllPackagingsAsync();

            var viewItems = packagings.Select(p => new PackagingViewItem
            {
                // 🚨 VERIFIQUE SE O NOME DO CAMPO AQUI CORRESPONDE À SUA CLASSE PackagingViewItem
                PackagingId = p.packaging_id, // OK: Se PackagingViewItem usa 'PackagingId'

                Description = p.description
            }).ToList();

            return new ObservableCollection<PackagingViewItem>(viewItems);
        }

        public async Task<ProductViewItem> GetProductViewByIdAsync(int productId)
        {
            // O repositório deve ser capaz de buscar o Produto e incluir os lotes relacionados (Batches).
            // Usamos a cláusula 'Include' do EF Core para carregar a hierarquia completa.

            var productEntity = await _productsRepository.GetProductWithDetailsAsync(productId); // <-- Use um método no seu repositório que inclua lotes

            if (productEntity == null)
            {
                return null;
            }

            // Mapeamento da Entidade para o Item de Visualização (ProductViewItem)
            var productViewItem = new ProductViewItem
            {
                ProductId = productEntity.product_id, // Assumindo que a PK é 'Id' na sua Entidade Product
                CommonName = productEntity.common_name,
                // ... outras propriedades do produto
            };

            // Mapeamento dos Lotes
            if (productEntity.batches != null)
            {
                foreach (var batch in productEntity.batches.Where(b => b.quantity > 0))
                {
                    productViewItem.Batches.Add(new BatchViewItem
                    {
                        BatchId = batch.batch_id,
                        BatchCode = batch.batch_code,
                        Quantity = batch.quantity,
                        NearestExpirationDate = batch.expiration_date // Ou a propriedade de data correta
                        // ...
                    });
                }
            }

            return productViewItem;
        }

        public async Task DeleteProductAsync(int productId)
        {
            await _productsRepository.DeleteAsync(productId);
        }
    }
}