using ST1B.Core.Entities;
using System;
using System.Collections.Generic; // ➕ ADICIONAR (Para List<DiscountInfo>)
using System.Collections.ObjectModel;
using System.Linq; // ➕ ADICIONAR
using System.Windows.Media;
using ST1B.UI.Core.ViewModels;

namespace ST1B.UI.Modules.Products.Items
{
    public class ProductViewItem : ViewModelBase
    {
        // ======================
        // PROPRIEDADES DIRETAS
        // ======================
        public int ProductId { get; set; }
        public int ProductDetailId { get; set; }
        public string CommonName { get; set; }
        public string FullName { get; set; }
        public string Barcode { get; set; }
        public string NcmCode { get; set; }

        public decimal CostPrice { get; set; }
        private decimal _salePrice;
        public decimal SalePrice
        {
            get => _salePrice;
            set
            {
                if (_salePrice != value)
                {
                    _salePrice = value;
                    OnPropertyChanged(); // Notifica a UI
                                         // Se você tiver uma Margin (lucro) que depende de SalePrice, notifique-a:
                                         // OnPropertyChanged(nameof(Margin)); 
                }
            }
        }
        public List<DiscountInfo> Discounts { get; set; } = new List<DiscountInfo>();
        public string PeopleTypeName { get; set; }

        public int PackagingId { get; set; }    // ID real da embalagem
        public string PackagingDetails { get; set; }   // nome da embalagem

        public DateTime? NearestExpirationDate =>
            Batches
                // 1. Filtra lotes ativos no ViewModel Item
                .Where(b => b.Status == 1)
                // 2. Projeta a data de validade como DateTime?
                .Select(b => b.ExpirationDate as DateTime?)
                // 3. Min() em tipos anuláveis retorna null se a sequência estiver vazia
                .Min();

        public DateTime? LatestEntryDate { get; set; }

        private decimal _stockQuantity;
        public decimal StockQuantity
        {
            get => _stockQuantity;
            set
            {
                // Garante que a classe herda de ViewModelBase e que OnPropertyChanged existe.
                if (_stockQuantity != value)
                {
                    _stockQuantity = value;
                    OnPropertyChanged(); // Notifica a coluna do estoque
                    OnPropertyChanged(nameof(StockDisplay)); // Notifica a coluna de display
                    OnPropertyChanged(nameof(StockColor));   // Notifica a coluna de cor
                }
            }
        }

        private int _status;
        public int Status
        {
            get => _status;
            set
            {
                if (_status != value)
                {
                    _status = value;
                    OnPropertyChanged(); // Notifica a coluna Status (se você a usa)

                    // 🛑 CRÍTICO: Notifica a propriedade que exibe "Ativo"/"Descontinuado"
                    OnPropertyChanged(nameof(StatusText));
                }
            }
        }

        public DateTime CreatedAt { get; set; }       // Data de criação
        public DateTime? UpdatedAt { get; set; }
        public DateTime LastUpdate { get; set; }      // Atualização

        public ObservableCollection<BatchViewItem> Batches { get; set; } = new();

        // ======================
        // PROPRIEDADES CALCULADAS
        // ======================
        // O StatusText agora usa a propriedade Status refatorada:
        public string StatusText
        {
            get => Status == 1 ? "Ativo" : "Descontinuado";
            set
            {
                int novoStatus = value == "Ativo" ? 1 : 0;
                Status = novoStatus; // Usa o SET refatorado acima, que notifica
            }
        }

        public string StockDisplay => StockQuantity == 0
            ? "Esgotado"
            : StockQuantity.ToString();

        public Brush StockColor
        {
            get
            {
                if (StockQuantity == 0) return Brushes.Red;
                if (StockQuantity < 4) return Brushes.Red;
                if (StockQuantity < 10) return Brushes.Orange;
                return (Brush)(System.Windows.Application.Current.TryFindResource("TextSecondary") ?? Brushes.White);
            }
        }

        // ======================
        // MÉTODO AUXILIAR PARA CRIAR ViewItem DE Product + ProductDetail
        // ======================
        public static ProductViewItem FromProduct(ST1B.Core.Entities.Product product)
        {
            if (product == null) return null;

            var detail = product.detail;
            var salePrice = detail?.sale_price ?? 0; // Pega o preço de venda uma vez

            // 💡 CALCULA ESTOQUE TOTAL: Soma a quantidade de todos os lotes ativos
            var totalStock = product.batches?.Where(b => b.status == 1).Sum(b => b.quantity) ?? 0;

            // 💡 CRIA A LISTA DE BATCHES PARA O VIEWMODEL
            var batchViews = product.batches?.Select(b => new BatchViewItem // Assumindo a criação de BatchViewItem
            {
                BatchId = b.batch_id,
                BatchCode = b.batch_code,
                EntryDate = b.entry_date,
                ExpirationDate = b.expiration_date,
                Quantity = b.quantity,
                Status = b.status,
                UpdatedAt = b.updated_at
            }).ToList() ?? new List<BatchViewItem>();

            return new ProductViewItem
            {
                ProductId = product.product_id,
                ProductDetailId = detail?.product_detail_id ?? 0,
                CommonName = product.common_name,
                FullName = product.full_name,
                Barcode = product.barcode,
                NcmCode = product.ncm_code,

                // Mapeamentos de ProductDetail (detail)
                CostPrice = detail?.cost_price ?? 0,
                SalePrice = salePrice, // Armazena o preço de venda no ViewItem
                StockQuantity = totalStock,
                Batches = new ObservableCollection<BatchViewItem>(batchViews),
                LatestEntryDate = product.batches?
        // Garante que a data de entrada é anulável antes de aplicar Max
        .Select(b => b.entry_date as DateTime?)
        // Max() é seguro para coleções vazias de tipos anuláveis.
        .Max(),
                UpdatedAt = product.detail?.updated_at,
                PackagingDetails = detail?.packaging?.description ?? "",
                PackagingId = detail?.packaging_id ?? 0,
                Status = detail != null && detail.status ? 1 : 0,
                CreatedAt = detail?.created_at ?? DateTime.MinValue,
                LastUpdate = detail?.updated_at ?? DateTime.MinValue,

                // CORREÇÃO: Acessa 'discounts' diretamente do Product, que é a entidade correta.
                Discounts = product.discounts?.Select(d => new DiscountInfo
                {
                    discount_percentage = d.discount_percentage,
                    people_type_name = d.people_type?.people_type_name ?? "",
                    // PASSA O PREÇO DE VENDA PARA O DTO PARA QUE ELE POSSA CALCULAR O VALOR!
                    sale_price_base = salePrice
                }).ToList() ?? new List<DiscountInfo>(),
            };
        }

        public static ST1B.Core.Entities.Product ToProduct(ProductViewItem item)
        {
            return new Product
            {
                product_id = item.ProductId,
                common_name = item.CommonName,
                full_name = item.FullName,
                barcode = item.Barcode,
                ncm_code = item.NcmCode,
                detail = new ProductDetail
                {
                    product_detail_id = item.ProductDetailId,
                    cost_price = item.CostPrice,
                    sale_price = item.SalePrice,
                    status = item.Status == 1,
                    packaging_id = item.PackagingId,
                    product_id = item.ProductId
                }
            };
        }

        // ======================
        // MÉTODO CLONE
        // ======================
        public ProductViewItem Clone()
        {
            // Faz uma cópia superficial usando MemberwiseClone
            var clone = (ProductViewItem)this.MemberwiseClone();

            // Clonando a lista Discounts (para garantir que mudanças em uma não afetem a outra)
            clone.Discounts = new List<DiscountInfo>(this.Discounts.Select(d => new DiscountInfo
            {
                discount_percentage = d.discount_percentage,
                people_type_name = d.people_type_name,
                sale_price_base = d.sale_price_base
            }));

            clone.Batches = new ObservableCollection<BatchViewItem>(this.Batches.Select(b => new BatchViewItem
            {
                BatchId = b.BatchId,
                BatchCode = b.BatchCode,
                EntryDate = b.EntryDate,
                ExpirationDate = b.ExpirationDate,
                Quantity = b.Quantity,
                Status = b.Status,
                UpdatedAt = b.UpdatedAt
            }));

            return clone;
        }

        public void UpdateFrom(ProductViewItem source)
        {
            // Apenas atualiza as propriedades que podem ter mudado
            // (Isto chamará os setters que disparam OnPropertyChanged, notificando a UI)

            this.CommonName = source.CommonName;
            this.FullName = source.FullName;
            this.Barcode = source.Barcode;
            this.NcmCode = source.NcmCode;

            this.CostPrice = source.CostPrice;
            this.SalePrice = source.SalePrice;

            // **PROPRIEDADES CRÍTICAS QUE DEVEM SER ATUALIZADAS**
            this.StockQuantity = source.StockQuantity; // Isso dispara StockDisplay, StockColor
            this.Status = source.Status; // Isso dispara StatusText

            this.PackagingDetails = source.PackagingDetails;
            this.PackagingId = source.PackagingId;
            this.LatestEntryDate = source.LatestEntryDate;
            this.UpdatedAt = source.UpdatedAt;
            this.LastUpdate = source.LastUpdate;

            // ATUALIZAÇÃO DA COLEÇÃO DE LOTES (Se precisar de detalhes de lotes atualizados)
            // Se o seu ProductViewItem tem Batches como ObservableCollection<BatchViewItem>, 
            // é mais fácil limpá-lo e adicionar os novos itens:
            this.Batches.Clear();
            foreach (var batch in source.Batches)
            {
                this.Batches.Add(batch);
            }
        }

        public void CopyFrom(ProductViewItem source)
        {
            // ... outras cópias ...

            // Certifique-se de usar o setter, não o campo privado!
            this.SalePrice = source.SalePrice;
            this.StockQuantity = source.StockQuantity;
            this.Status = source.Status;
            this.CommonName = source.CommonName;

            // ...
        }
    }
}