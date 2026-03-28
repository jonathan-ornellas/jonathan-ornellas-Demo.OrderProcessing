using Demo.OrderProcessing.Domain.Entities;
using Demo.OrderProcessing.Domain.Enums;
using Demo.OrderProcessing.Domain.ValueObjects;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Demo.OrderProcessing.Infrastructure.Persistence.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order>
{
    public void Configure(EntityTypeBuilder<Order> builder)
    {
        builder.ToTable("orders");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(o => o.PedidoId).HasColumnName("pedido_id").IsRequired();
        builder.Property(o => o.ClienteId).HasColumnName("cliente_id").IsRequired();
        builder.Property(o => o.Imposto).HasColumnName("imposto").HasPrecision(18, 2)
            .HasConversion(m => m.Value, v => new Money(v));
        builder.Property(o => o.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.CriadoEm).HasColumnName("criado_em");

        builder.HasIndex(o => o.PedidoId).IsUnique();
        builder.HasIndex(o => o.Status);

        builder.HasMany(o => o.Itens)
            .WithOne()
            .HasForeignKey("order_id")
            .OnDelete(DeleteBehavior.Cascade);

        builder.Navigation(o => o.Itens).AutoInclude();
    }
}

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem>
{
    public void Configure(EntityTypeBuilder<OrderItem> builder)
    {
        builder.ToTable("order_items");

        builder.HasKey(i => i.Id);
        builder.Property(i => i.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property<long>("order_id").HasColumnName("order_id");
        builder.Property(i => i.ProdutoId).HasColumnName("produto_id").IsRequired();
        builder.Property(i => i.Quantidade).HasColumnName("quantidade").IsRequired()
            .HasConversion(q => q.Value, v => new Quantidade(v));
        builder.Property(i => i.Valor).HasColumnName("valor").HasPrecision(18, 2)
            .HasConversion(m => m.Value, v => new Money(v));
    }
}
