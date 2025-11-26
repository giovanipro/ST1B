// Local: ST1B.Infrastructure.Data/StockReductionRepository.cs

using Microsoft.EntityFrameworkCore;
using ST1B.Core.Entities;
using ST1B.Core.Interfaces;
using System;
using System.Linq; // Necessário para o Sum() em memória
using System.Threading.Tasks;

namespace ST1B.Infrastructure.Data
{
    public class StockReductionRepository : IStockReductionRepository
    {
        private readonly AppDbContext _context; // Usa o seu DbContext

        public StockReductionRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddReductionAsync(StockReduction reduction)
        {
            // Inicia a transação para garantir que todas as operações sejam atômicas
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // 1. Localiza o Lote que será atualizado
                var batchToUpdate = await _context.Batches
                    .FirstOrDefaultAsync(b => b.batch_id == reduction.BatchId);

                if (batchToUpdate == null)
                {
                    throw new InvalidOperationException($"Lote com ID {reduction.BatchId} não encontrado.");
                }

                // 2. Valida se o estoque é suficiente
                if (batchToUpdate.quantity < reduction.ReductionQuantity)
                {
                    throw new InvalidOperationException("A quantidade de baixa excede o estoque disponível no lote.");
                }

                // 3. Atualiza a quantidade de estoque do Lote (Modificado em memória)
                batchToUpdate.quantity -= reduction.ReductionQuantity;

                // 4. Adiciona o registro de auditoria da baixa
                _context.StockReductions.Add(reduction);


                // =========================================================
                // 🎯 LÓGICA DE ATUALIZAÇÃO DO PRODUTO (CORREÇÃO DEFINITIVA)
                // =========================================================

                var currentProductId = batchToUpdate.product_id;

                // 5. Localiza o ProductDetail
                var productDetail = await _context.ProductDetails
                    .FirstOrDefaultAsync(pd => pd.product_id == currentProductId);

                if (productDetail != null)
                {
                    // 🛑 SOLUÇÃO: Forçar a busca dos lotes ATIVOS para a memória.
                    // O EF Core irá buscar todos os lotes ativos para esse produto. 
                    // Como 'batchToUpdate' é rastreado, ele terá sua nova quantidade.
                    var allActiveBatches = await _context.Batches
                        .Where(b => b.product_id == currentProductId && b.status == 1)
                        .ToListAsync(); // <-- Execução SQL e traz a lista para C#

                    // Calcula a soma EM MEMÓRIA (C# LINQ to Objects).
                    // Isso evita o erro de tradução do LINQ ao tentar somar no banco.
                    var finalStock = allActiveBatches.Sum(b => b.quantity);

                    // 6. Atualiza o Status e a Data de Modificação
                    if (finalStock <= 0)
                    {
                        // Se o estoque TOTAL zerar, define como Descontinuado
                        productDetail.status = false;
                    }
                    // Importante: Se a regra for reativar o produto quando há estoque, use:
                    // else if (productDetail.status == false) { productDetail.status = true; } 

                    // Sempre atualiza a data de modificação
                    productDetail.updated_at = DateTime.Now;
                }

                // 7. Salva as alterações (Batch, StockReduction, ProductDetail)
                await _context.SaveChangesAsync();

                // 8. Confirma a transação
                await transaction.CommitAsync();
            }
            catch (Exception)
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}