using AppFacturacion.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AppFacturacion.Infrastructure.Persistence.Configurations;

public sealed class UsuarioConfiguration : IEntityTypeConfiguration<Usuario>
{
    public void Configure(EntityTypeBuilder<Usuario> builder)
    {
        builder.ToTable("Usuarios");

        builder.HasKey(x => x.IdUsuario);

        builder.Property(x => x.IdUsuario)
            .HasColumnName("IdUsuario");

        builder.Property(x => x.Nombre)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(x => x.Correo)
            .IsRequired()
            .HasMaxLength(100)
            .IsUnicode(false);

        builder.Property(x => x.Password)
            .IsRequired()
            .HasMaxLength(255)
            .IsUnicode(false);

        builder.Property(x => x.Rol)
            .IsRequired()
            .HasMaxLength(20)
            .IsUnicode(false);

        builder.Property(x => x.Estado)
            .HasDefaultValue(true);

        builder.Property(x => x.FechaCreacion)
            .HasColumnType("datetime")
            .HasDefaultValueSql("GETDATE()");

        builder.HasIndex(x => x.Correo).IsUnique();
    }
}
