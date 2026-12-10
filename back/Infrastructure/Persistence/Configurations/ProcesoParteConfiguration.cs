using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Runpd.Api.Features.Procesos;

namespace Runpd.Api.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configura el mapeo de las partes de un proceso al esquema de SQL Server.
/// </summary>
public sealed class ProcesoParteConfiguration : IEntityTypeConfiguration<ProcesoParte>
{
    /// <summary>
    /// Define las columnas, restricciones, índice y relación con el proceso.
    /// </summary>
    /// <param name="constructor">Constructor de configuración de la entidad.</param>
    public void Configure(EntityTypeBuilder<ProcesoParte> constructor)
    {
        constructor.ToTable("ProcesosPartes");

        constructor.HasKey(parte => parte.Id);

        constructor.Property(parte => parte.Id)
            .HasColumnName("Id")
            .ValueGeneratedNever();

        constructor.Property(parte => parte.ProcesoId)
            .HasColumnName("ProcesoId")
            .IsRequired();

        constructor.Property(parte => parte.Orden)
            .HasColumnName("Orden")
            .IsRequired();

        constructor.Property(parte => parte.Rol)
            .HasColumnName("Rol")
            .HasMaxLength(20)
            .IsRequired();

        constructor.Property(parte => parte.TipoPersona)
            .HasColumnName("TipoPersona")
            .HasMaxLength(20)
            .IsRequired();

        constructor.Property(parte => parte.PrimerNombre)
            .HasColumnName("PrimerNombre")
            .HasMaxLength(80);

        constructor.Property(parte => parte.SegundoNombre)
            .HasColumnName("SegundoNombre")
            .HasMaxLength(80);

        constructor.Property(parte => parte.PrimerApellido)
            .HasColumnName("PrimerApellido")
            .HasMaxLength(80);

        constructor.Property(parte => parte.SegundoApellido)
            .HasColumnName("SegundoApellido")
            .HasMaxLength(80);

        constructor.Property(parte => parte.RazonSocial)
            .HasColumnName("RazonSocial")
            .HasMaxLength(200);

        constructor.Property(parte => parte.CorreoElectronico)
            .HasColumnName("CorreoElectronico")
            .HasMaxLength(254)
            .IsRequired();

        constructor.ToTable(tabla =>
        {
            tabla.HasCheckConstraint(
                "CK_ProcesosPartes_Rol",
                "[Rol] IN ('Demandante', 'Demandado')");
            tabla.HasCheckConstraint(
                "CK_ProcesosPartes_TipoPersona",
                "[TipoPersona] IN ('Natural', 'Juridica')");
        });

        constructor.HasIndex(parte => new { parte.ProcesoId, parte.Rol, parte.Orden })
            .HasDatabaseName("IX_ProcesosPartes_ProcesoRolOrden");

        constructor.HasOne<ProcesoDescongestion>()
            .WithMany(proceso => proceso.Partes)
            .HasForeignKey(parte => parte.ProcesoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
