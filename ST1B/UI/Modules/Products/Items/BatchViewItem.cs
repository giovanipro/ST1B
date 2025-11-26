using System;
using ST1B.Core.Entities;

namespace ST1B.UI.Modules.Products.Items
{
    public class BatchViewItem
    {
        public int BatchId { get; set; }
        public string BatchCode { get; set; }
        public DateTime EntryDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public decimal Quantity { get; set; }
        public int Status { get; set; } // 1 = ativo, 0 = expirado
        public DateTime UpdatedAt { get; set; }
        public DateTime? NearestExpirationDate { get; set; }

        // Você também pode querer um método de mapeamento de volta para a Entity Batch
        public static Batch ToBatch(BatchViewItem item)
        {
            return new Batch
            {
                batch_id = item.BatchId,
                batch_code = item.BatchCode,
                entry_date = item.EntryDate,
                expiration_date = item.ExpirationDate,
                quantity = item.Quantity,
                status = item.Status,
                updated_at = DateTime.Now
                // product_id deve ser setado fora deste método ou passado como parâmetro
            };
        }
    }
}