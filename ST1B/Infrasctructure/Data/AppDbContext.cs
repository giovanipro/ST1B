using Microsoft.EntityFrameworkCore;
using ST1B.Core.Data.Entities;
using ST1B.Core.Entities;

namespace ST1B.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // Definindo DbSets para as entidades
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductDetail> ProductDetails { get; set; }
        public DbSet<StockMovementItem> StockMovementItems { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Discounts> Discounts { get; set; }
        public DbSet<PeopleType> PeopleTypes { get; set; }

        // 💡 NOVO: DbSet para a entidade Batch
        public DbSet<StockReduction> StockReductions { get; set; }
        public DbSet<Batch> Batches { get; set; }
        public DbSet<Packaging> Packagings { get; set; }
        public DbSet<People> Peoples { get; set; }
        public DbSet<People_Address> PeopleAddresses { get; set; }

        // Método de configuração do modelo (OnModelCreating)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Mapeamento das tabelas
            modelBuilder.Entity<Product>().ToTable("product");
            modelBuilder.Entity<ProductDetail>().ToTable("product_detail");
            modelBuilder.Entity<Discounts>().ToTable("discounts");
            // 💡 NOVO: Mapeamento para Batch
            modelBuilder.Entity<Batch>().ToTable("batch");

            // 💡 NOVO: Mapeamento para People e People_Address
            modelBuilder.Entity<People>().ToTable("people"); // Sua tabela se chama "person" ou "people"? Assumindo "people"
            modelBuilder.Entity<People_Address>().ToTable("people_address");

            // ====================================================================
            // CONFIGURAÇÃO DA ENTIDADE PEOPLE
            // ====================================================================

            // Chave Primária (PK)
            modelBuilder.Entity<People>()
                .HasKey(p => p.PeopleId); // Assumindo que a propriedade PK na sua entidade é 'PersonId'

            modelBuilder.Entity<People>()
        .Property(p => p.PeopleId)
        .HasColumnName("people_id");

            modelBuilder.Entity<People>()
    .Property(p => p.CreatedAt)
    .HasColumnName("created_at");

            modelBuilder.Entity<People>()
    .Property(p => p.UpdatedAt)
    .HasColumnName("updated_at");

            modelBuilder.Entity<People>()
    .Property(p => p.TradeName).HasColumnName("trade_name"); // Assumindo 'trade_name'

            modelBuilder.Entity<People>()
                .Property(p => p.RecipientName).HasColumnName("recipient_name"); // Assumindo 'recipient_name'

            modelBuilder.Entity<People>()
                .Property(p => p.ForeignIdNumber).HasColumnName("foreign_id_number"); // Assumindo 'foreign_id_number'

            modelBuilder.Entity<People>()
                .Property(p => p.Contact).HasColumnName("contact"); // Assumindo 'contact'

            modelBuilder.Entity<People>()
                .Property(p => p.Status).HasColumnName("status");

            modelBuilder.Entity<People>()
    .Property(p => p.LegalName).HasColumnName("legal_name");

            modelBuilder.Entity<People>()
                .Property(p => p.TaxId).HasColumnName("tax_id");

            modelBuilder.Entity<People>()
                .Property(p => p.PeopleType).HasColumnName("people_type");

            modelBuilder.Entity<People_Address>()
    .Property(pa => pa.PostalCode).HasColumnName("postal_code");

            modelBuilder.Entity<People_Address>()
                .Property(pa => pa.StreetName).HasColumnName("street_name");

            modelBuilder.Entity<People_Address>()
                .Property(pa => pa.Number).HasColumnName("number");

            modelBuilder.Entity<People_Address>()
                .Property(pa => pa.Complement).HasColumnName("complement");

            modelBuilder.Entity<People_Address>()
                .Property(pa => pa.Neighborhood).HasColumnName("neighborhood");

            modelBuilder.Entity<People_Address>()
                .Property(pa => pa.CityName).HasColumnName("city_name");

            modelBuilder.Entity<People_Address>()
                .Property(pa => pa.StateAbbr).HasColumnName("state_abbr");

            modelBuilder.Entity<People_Address>()
                .Property(pa => pa.Country).HasColumnName("country");

            modelBuilder.Entity<People_Address>()
                .Property(pa => pa.CityCode).HasColumnName("city_code");

            modelBuilder.Entity<People_Address>()
                .Property(pa => pa.AreaCode).HasColumnName("area_code");

            // Relacionamento 1:N com People_Address
            modelBuilder.Entity<People>()
                .HasMany(p => p.Addresses) // Uma pessoa tem muitos endereços
                .WithOne(pa => pa.People)  // Cada endereço pertence a uma Pessoa (usando a prop. de navegação)
                .HasForeignKey(pa => pa.PeopleId) // A chave estrangeira é PeopleId
                .OnDelete(DeleteBehavior.Cascade);

            // ====================================================================
            // CONFIGURAÇÃO DA ENTIDADE PEOPLE_ADDRESS
            // ====================================================================

            // Chave Primária (PK)
            modelBuilder.Entity<People_Address>()
                    .Property(pa => pa.Id)
                    .HasColumnName("id");

            modelBuilder.Entity<People_Address>()
        .Property(pa => pa.PeopleId)
        .HasColumnName("people_id");

            // Relacionamento 1:1 entre Product e ProductDetail
            modelBuilder.Entity<Product>()
                .HasOne(p => p.detail)
                .WithOne()
                .HasForeignKey<ProductDetail>(d => d.product_id)
                .OnDelete(DeleteBehavior.Cascade);

            // Relacionamento 1:N entre Product e Discount
            modelBuilder.Entity<Product>()
                .HasMany(p => p.discounts)
                .WithOne(d => d.product)
                .HasForeignKey(d => d.product_id);

            // 💡 NOVO: Relacionamento 1:N entre Product e Batch
            modelBuilder.Entity<Product>()
                .HasMany(p => p.batches)
                .WithOne(b => b.product)
                .HasForeignKey(b => b.product_id)
                .OnDelete(DeleteBehavior.Cascade); // Se deletar o produto, deleta os lotes

            // Relacionamento entre Discount e PersonType (N:1)
            modelBuilder.Entity<Discounts>()
                .HasOne(d => d.people_type)
                .WithMany(p => p.discounts)
                .HasForeignKey(d => d.people_type_id);

            // Relacionamentos StockMovementItem
            modelBuilder.Entity<StockMovementItem>()
                .HasOne<Product>()
                .WithMany()
                .HasForeignKey(smi => smi.ProductId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Packaging>()
    .HasMany<ProductDetail>()
    .WithOne(pd => pd.packaging) // Assume que ProductDetail tem a prop 'packaging'
    .HasForeignKey(pd => pd.packaging_id);

            // Esta parte está redundante, mantenha apenas o bloco anterior se ele mapeia corretamente.
            // modelBuilder.Entity<StockMovementItem>()
            //      .HasOne<Product>()
            //      .WithMany()
            //      .HasForeignKey(smi => smi.ProductId)
            //      .OnDelete(DeleteBehavior.Cascade);

            base.OnModelCreating(modelBuilder);
        }
    }
}