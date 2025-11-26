using ST1B.Core.Entities;
using System.Threading.Tasks;

namespace ST1B.Core.Interfaces
{
    public interface IStockReductionRepository
    {
        /// <summary>
        /// Adiciona um novo registro de baixa de estoque e atualiza a quantidade do lote
        /// em uma única transação atômica.
        /// </summary>
        /// <param name="reduction">O objeto StockReduction a ser persistido.</param>
        Task AddReductionAsync(StockReduction reduction);
    }
}