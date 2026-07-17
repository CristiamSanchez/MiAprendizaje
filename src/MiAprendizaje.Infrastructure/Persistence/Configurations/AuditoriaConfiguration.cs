using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MiAprendizaje.Domain.Entities;

namespace MiAprendizaje.Infrastructure.Persistence.Configurations;

public class AuditoriaConfiguration
    : IEntityTypeConfiguration<Auditoria>
{
    public void Configure(EntityTypeBuilder<Auditoria> builder)
    {
        builder.ToTable("Auditorias");

        builder.HasKey(x => x.Id);

        builder.Property(x => x.UsuarioId)
            .HasMaxLength(450);

        builder.Property(x => x.NombreUsuario)
            .HasMaxLength(200)
            .IsRequired();

        builder.Property(x => x.Accion)
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(x => x.Entidad)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(x => x.EntidadId)
            .HasMaxLength(100);

        builder.Property(x => x.DatosAnteriores);

        builder.Property(x => x.DatosNuevos);

        builder.Property(x => x.DireccionIp)
            .HasMaxLength(45);

        builder.Property(x => x.MetodoHttp)
            .HasMaxLength(10);

        builder.Property(x => x.Ruta)
            .HasMaxLength(500);

        builder.Property(x => x.FechaUtc)
            .IsRequired();

        builder.HasIndex(x => x.FechaUtc);

        builder.HasIndex(x => new
        {
            x.Entidad,
            x.EntidadId
        });
    }
}