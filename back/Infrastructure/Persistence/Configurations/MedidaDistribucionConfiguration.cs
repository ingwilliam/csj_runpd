using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Runpd.Api.Features.Despachos;
using Runpd.Api.Features.Medidas;

namespace Runpd.Api.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configura el mapeo de la distribución de procesos de una medida al esquema de SQL Server.
/// </summary>
public sealed class MedidaDistribucionConfiguration : IEntityTypeConfiguration<MedidaDistribucion>
{
    /// <summary>
    /// Define las columnas, las restricciones de origen, destino y procesos, y las relaciones de la tabla.
    /// </summary>
    /// <param name="constructor">Constructor de configuración de la entidad.</param>
    public void Configure(EntityTypeBuilder<MedidaDistribucion> constructor)
    {
        constructor.ToTable("MedidasDistribuciones");

        constructor.HasKey(distribucion => distribucion.Id);

        constructor.Property(distribucion => distribucion.Id)
            .HasColumnName("Id")
            .ValueGeneratedNever();

        constructor.Property(distribucion => distribucion.MedidaId)
            .HasColumnName("MedidaId")
            .IsRequired();

        constructor.Property(distribucion => distribucion.DespachoOrigenId)
            .HasColumnName("DespachoOrigenId")
            .IsRequired();

        constructor.Property(distribucion => distribucion.DespachoDestinoId)
            .HasColumnName("DespachoDestinoId")
            .IsRequired();

        constructor.Property(distribucion => distribucion.ProcesosAutorizados)
            .HasColumnName("ProcesosAutorizados")
            .IsRequired();

        // Un despacho no puede trasladarse procesos a sí mismo.
        constructor.ToTable(tabla =>
        {
            tabla.HasCheckConstraint(
                "CK_MedidasDistribuciones_ProcesosPositivos",
                "[ProcesosAutorizados] > 0");
            tabla.HasCheckConstraint(
                "CK_MedidasDistribuciones_OrigenDistintoDestino",
                "[DespachoOrigenId] <> [DespachoDestinoId]");
        });

        // Una misma ruta origen-destino no puede repetirse dentro de la medida.
        constructor.HasIndex(distribucion => new
            {
                distribucion.MedidaId,
                distribucion.DespachoOrigenId,
                distribucion.DespachoDestinoId
            })
            .IsUnique()
            .HasDatabaseName("UX_MedidasDistribuciones_Ruta");

        // Cascade: al borrar una medida se borra su plan de distribución.
        constructor.HasOne<MedidaDescongestion>()
            .WithMany()
            .HasForeignKey(distribucion => distribucion.MedidaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict: no se puede borrar un despacho que esté en una medida.
        constructor.HasOne<Despacho>()
            .WithMany()
            .HasForeignKey(distribucion => distribucion.DespachoOrigenId)
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasOne<Despacho>()
            .WithMany()
            .HasForeignKey(distribucion => distribucion.DespachoDestinoId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
