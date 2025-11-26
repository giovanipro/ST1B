using ST1B.Core.Entities;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ST1B.Core.Entities
{
    [Table("stock_reduction")]
    public class StockReduction
    {
        // ========================================================
        // 1. Chave Primária
        // ========================================================
        [Key]
        [Column("id")]
        public int Id { get; set; }

        // ========================================================
        // 2. Chaves Estrangeiras (Foreign Keys)
        // ========================================================

        // FK para a tabela batch (Lote)
        [Column("batch_id")]
        public int BatchId { get; set; }

        // FK para a tabela product
        [Column("product_id")]
        public int ProductId { get; set; }

        // FK para a tabela user (Auditoria)
        [Column("user_id")]
        public int UserId { get; set; }

        // ========================================================
        // 3. Dados da Baixa
        // ========================================================

        [Column("reduction_quantity")]
        public decimal ReductionQuantity { get; set; }

        [Column("reduction_reason")]
        public string ReductionReason { get; set; }

        // ========================================================
        // 4. Auditoria
        // ========================================================

        [Column("reduced_at")]
        public DateTime ReducedAt { get; set; }

        // ========================================================
        // 5. Propriedades de Navegação (Relacionamentos)
        // ========================================================

        [ForeignKey(nameof(BatchId))]
        public Batch Batch { get; set; }

        [ForeignKey(nameof(ProductId))]
        public Product Product { get; set; }

        // Substitua 'User' pela sua classe de usuário (e.g., SystemUser, AppUser)
        [ForeignKey(nameof(UserId))]
        public User User { get; set; }
    }
}