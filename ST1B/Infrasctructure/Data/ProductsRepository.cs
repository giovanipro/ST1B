using ST1B.Core.Interfaces;
using ST1B.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System; // Adicionado para Exception

namespace ST1B.Infrastructure.Data
{
    public class ProductsRepository : IProductsRepository
    {
        private readonly AppDbContext _context;

        public ProductsRepository(AppDbContext context)
        {
            _context = context;
        }

        // ==========================
        // Recupera todos os produtos
        // ==========================
        public async Task<List<Product>> GetAllAsync()
        {
            try
            {
                // USO DE ASNOTRACKING: Essencial para DataGrids/Listas. Evita o erro de rastreamento duplo.
                return await _context.Products
                            .AsNoTracking()
                            .Include(p => p.detail)
                                .ThenInclude(d => d.packaging) // 💡 NOVO: Carregar os detalhes da Embalagem
                            .Include(p => p.discounts)
                                .ThenInclude(d => d.people_type)
                            .Include(p => p.batches)
                            .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao recuperar todos os produtos.", ex);
            }
        }

        public async Task<List<Packaging>> GetAllPackagingsAsync()
        {
            try
            {
                // 💡 Assumindo que AppDbContext tem DbSet<Packaging>
                return await _context.Packagings.AsNoTracking().ToListAsync();
            }
            catch (Exception ex)
            {
                throw new Exception("Erro ao recuperar todos os tipos de embalagem.", ex);
            }
        }

        // ==========================
        // Recupera um produto pelo ID
        // ==========================
        public async Task<Product> GetByIdAsync(int productId)
        {
            try
            {
                // USO DE ASNOTRACKING: Garante que o objeto retornado seja desconectado e seguro para edição no ViewModel.
                return await _context.Products
                    .AsNoTracking()
                    .Include(p => p.detail)
                    // CARREGAMENTO PROFUNDO: Garante o carregamento completo para a tela de detalhes.
                    .Include(p => p.discounts)
                        .ThenInclude(d => d.people_type)
                        .Include(p => p.batches)
                        .Include(p => p.detail).ThenInclude(d => d.packaging)
                    .FirstOrDefaultAsync(p => p.product_id == productId);
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao recuperar o produto com ID {productId}.", ex);
            }
        }

        // ==========================
        // Adiciona um novo produto
        // ==========================
        public async Task<Product> AddAsync(Product product) // 🎯 CORREÇÃO: Tipo de retorno agora é Task<Product>
        {
            try
            {
                var now = DateTime.Now;

                if (product.detail != null)
                {
                    // 🎯 AÇÃO NECESSÁRIA: Definir a hora de criação e atualização
                    product.detail.created_at = now;
                    product.detail.updated_at = now;
                }
                // 1. Adiciona a entidade no contexto (rastreamento e preparação para inserção).
                await _context.Products.AddAsync(product);

                // 2. Salva. O Entity Framework Core executa a inserção e preenche 
                // automaticamente a chave primária (product.product_id) no objeto 'product'.
                await _context.SaveChangesAsync();

                // 3. Retorna o objeto 'Product' agora com o ID gerado pelo banco.
                return product;
            }
            catch (Exception ex)
            {
                // Re-lança a exceção com uma mensagem mais específica.
                throw new Exception("Erro ao adicionar o produto no repositório.", ex);
            }
        }

        // ==========================
        // Atualiza um produto existente
        // ==========================
        // ProductsRepository.cs -> UpdateAsync (Versão Final Otimizada)

        public async Task UpdateAsync(Product product)
        {
            var now = DateTime.Now;
            // === 1. Tratamento da Entidade Principal (Product) ===

            // Verifica se já existe uma instância de Product com o mesmo ID rastreada.
            var trackedProduct = _context.Products.Local
                .FirstOrDefault(p => p.product_id == product.product_id);

            if (product.detail != null)
            {
                // 🎯 AÇÃO NECESSÁRIA: Atualizar o campo updated_at no objeto de entrada
                product.detail.updated_at = now;

                // O resto da lógica de rastreamento (Detached e Modified) permanece...
                // ...

                // Marca a nova instância do ProductDetail para atualização.
                _context.Entry(product.detail).State = EntityState.Modified;
            }

            if (trackedProduct != null)
            {
                // Se houver conflito, desanexa (Detached) a instância antiga para liberar o rastreamento.
                _context.Entry(trackedProduct).State = EntityState.Detached;
            }

            // Anexa a nova instância do produto (com os dados atualizados) e a marca como modificada.
            _context.Entry(product).State = EntityState.Modified;

            // === 2. Tratamento da Entidade Filha (ProductDetail) ===

            if (product.detail != null)
            {
                // Verifica se o ProductDetail tem uma chave primária válida para saber se é Update.
                if (product.detail.product_detail_id > 0)
                {
                    // Tenta encontrar a instância antiga do ProductDetail sendo rastreada.
                    var trackedDetail = _context.ProductDetails.Local
                        .FirstOrDefault(d => d.product_detail_id == product.detail.product_detail_id);

                    if (trackedDetail != null)
                    {
                        // Se houver conflito, desanexa a instância antiga do detalhe.
                        _context.Entry(trackedDetail).State = EntityState.Detached;
                    }

                    // Marca a nova instância do ProductDetail para atualização.
                    _context.Entry(product.detail).State = EntityState.Modified;
                }
                else
                {
                    // Se o product_detail_id for 0, é uma nova inserção (Add)
                    // Normalmente, isso só aconteceria se um produto fosse salvo sem detalhes anteriormente.
                    _context.Entry(product.detail).State = EntityState.Added;
                }
            }

            // === 3. Salvar Mudanças ===

            // Salva as alterações no banco de dados.
            _context.Entry(product).State = EntityState.Modified; // Para a entidade Product
            await _context.SaveChangesAsync();
        }

        public async Task<Product> GetProductWithDetailsAsync(int productId)
        {
            // Usa .Include() para buscar os lotes (Batches) junto com o Produto
            return await _context.Products
                .Include(p => p.batches)
                .FirstOrDefaultAsync(p => p.product_id == productId); // Assumindo que a PK é 'Id' na Entidade Product
        }

        // ==========================
        // Exclui um produto pelo ID
        // ==========================
        public async Task DeleteAsync(int productId)
        {
            try
            {
                // FindAsync é eficiente para buscar a entidade por PK.
                var product = await _context.Products.FindAsync(productId);

                if (product != null)
                {
                    // Remove rastreia a entidade e o EF Core lida com a exclusão em cascata configurada no DbContext.
                    _context.Products.Remove(product);
                    await _context.SaveChangesAsync();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Erro ao excluir o produto com ID {productId}.", ex);
            }
        }
    }
}