using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Runpd.Api.Features.Despachos;
using Runpd.Api.Features.Medidas;
using Runpd.Api.Features.Procesos;
using Runpd.Api.Features.Usuarios;

namespace Runpd.Api.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configura el mapeo de los procesos de descongestión al esquema de SQL Server.
/// </summary>
public sealed class ProcesoDescongestionConfiguration : IEntityTypeConfiguration<ProcesoDescongestion>
{
    /// <summary>
    /// Define las columnas, restricciones, índices y relaciones de la tabla de procesos.
    /// </summary>
    /// <param name="constructor">Constructor de configuración de la entidad.</param>
    public void Configure(EntityTypeBuilder<ProcesoDescongestion> constructor)
    {
        constructor.ToTable("ProcesosDescongestion");

        constructor.HasKey(proceso => proceso.Id);

        constructor.Property(proceso => proceso.Id)
            .HasColumnName("Id")
            .ValueGeneratedNever();

        constructor.Property(proceso => proceso.MedidaId)
            .HasColumnName("MedidaId")
            .IsRequired();

        constructor.Property(proceso => proceso.DistribucionId)
            .HasColumnName("DistribucionId")
            .IsRequired();

        constructor.Property(proceso => proceso.Codigo)
            .HasColumnName("Codigo")
            .HasMaxLength(23)
            .IsRequired();

        constructor.Property(proceso => proceso.EstadoProceso)
            .HasColumnName("EstadoProceso")
            .HasMaxLength(100)
            .IsRequired();

        constructor.Property(proceso => proceso.FechaUltimaActuacion)
            .HasColumnName("FechaUltimaActuacion")
            .HasColumnType("date")
            .IsRequired();

        constructor.Property(proceso => proceso.LinkProceso)
            .HasColumnName("LinkProceso")
            .HasMaxLength(500);

        constructor.Property(proceso => proceso.Observaciones)
            .HasColumnName("Observaciones")
            .HasMaxLength(1000);

        constructor.Property(proceso => proceso.EstadoEnvio)
            .HasColumnName("EstadoEnvio")
            .HasMaxLength(20)
            .IsRequired();

        constructor.Property(proceso => proceso.FechaEnvioUtc)
            .HasColumnName("FechaEnvioUtc")
            .HasColumnType("datetime2");

        constructor.Property(proceso => proceso.EnviadoPorUsuarioId)
            .HasColumnName("EnviadoPorUsuarioId");

        constructor.Property(proceso => proceso.NotaEnvio)
            .HasColumnName("NotaEnvio")
            .HasMaxLength(500);

        constructor.Property(proceso => proceso.Activo)
            .HasColumnName("Activo")
            .IsRequired();

        constructor.Property(proceso => proceso.FechaCreacionUtc)
            .HasColumnName("FechaCreacionUtc")
            .HasColumnType("datetime2")
            .IsRequired();

        constructor.ToTable(tabla =>
        {
            tabla.HasCheckConstraint(
                "CK_ProcesosDescongestion_Codigo",
                "[Codigo] NOT LIKE '%[^0-9]%' AND LEN([Codigo]) = 23");
            tabla.HasCheckConstraint(
                "CK_ProcesosDescongestion_EstadoEnvio",
                "[EstadoEnvio] IN ('Pendiente', 'Enviado')");
            tabla.HasCheckConstraint(
                "CK_ProcesosDescongestion_EstadoProceso",
                "[EstadoProceso] IN ('Admitida o libra mandamiento', 'Integrada la litis', 'Para señalar fecha de audiencia', 'Con fecha para audiencia inicial, de instrucción y juzgamiento', 'Decreta pruebas y señala fecha de audiencia', 'En estado de fallo', 'Para trámite de apelación')");
        });

        // El código identifica al proceso dentro de los registros activos.
        constructor.HasIndex(proceso => proceso.Codigo)
            .IsUnique()
            .HasFilter("[Activo] = 1")
            .HasDatabaseName("UX_ProcesosDescongestion_Codigo");

        constructor.HasIndex(proceso => new { proceso.MedidaId, proceso.DistribucionId })
            .HasDatabaseName("IX_ProcesosDescongestion_MedidaDistribucion");

        constructor.HasIndex(proceso => new { proceso.MedidaId, proceso.EstadoEnvio })
            .HasDatabaseName("IX_ProcesosDescongestion_MedidaEstado");

        // Restrict: no se puede borrar una medida o una distribución con procesos.
        constructor.HasOne<MedidaDescongestion>()
            .WithMany()
            .HasForeignKey(proceso => proceso.MedidaId)
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasOne<MedidaDistribucion>()
            .WithMany()
            .HasForeignKey(proceso => proceso.DistribucionId)
            .OnDelete(DeleteBehavior.Restrict);

        // Restrict: no se puede borrar el usuario que realizó un envío.
        constructor.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(proceso => proceso.EnviadoPorUsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasMany(proceso => proceso.Partes)
            .WithOne()
            .HasForeignKey(parte => parte.ProcesoId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
