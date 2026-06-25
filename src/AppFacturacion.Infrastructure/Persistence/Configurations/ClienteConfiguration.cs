using AppFacturacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppFacturacion.Infrastructure.Persistence.Configurations;

public sealed class ClienteConfiguration : IEntityTypeConfiguration<Cliente>
{
    public void Configure(EntityTypeBuilder<Cliente> builder)
    {
        builder.ToTable("Clientes");

        builder.HasKey(x => x.IdCliente);

        builder.Property(x => x.IdCliente)
            .HasColumnName("IdCliente");

        builder.Property(x => x.Cedula)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(x => x.Telefono)
            .HasMaxLength(15)
            .IsUnicode(false);

        builder.Property(x => x.Direccion)
            .HasMaxLength(150)
            .IsUnicode(false);

        builder.Property(x => x.Correo)
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(x => x.Estado)
            .HasDefaultValue(true);

        builder.Property(x => x.FechaCreacion)
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.HasIndex(x => x.Cedula).IsUnique();
    }
}
