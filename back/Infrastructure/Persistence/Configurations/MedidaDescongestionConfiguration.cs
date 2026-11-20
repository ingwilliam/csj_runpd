using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Runpd.Api.Features.Medidas;
using Runpd.Api.Features.TablasMaestras.ConsejosSeccionales;
using Runpd.Api.Features.Usuarios;

namespace Runpd.Api.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configura el mapeo de las medidas de descongestión al esquema de SQL Server.
/// </summary>
public sealed class MedidaDescongestionConfiguration : IEntityTypeConfiguration<MedidaDescongestion>
{
    /// <summary>
    /// Define las columnas, restricciones de fechas, índice único del acuerdo y relaciones de la tabla.
    /// </summary>
    /// <param name="constructor">Constructor de configuración de la entidad.</param>
    public void Configure(EntityTypeBuilder<MedidaDescongestion> constructor)
    {
        constructor.ToTable("MedidasDescongestion");

        constructor.HasKey(medida => medida.Id);

        constructor.Property(medida => medida.Id)
            .HasColumnName("Id")
            .ValueGeneratedNever();

        constructor.Property(medida => medida.ConsejoSeccionalId)
            .HasColumnName("ConsejoSeccionalId")
            .IsRequired();

        constructor.Property(medida => medida.AcuerdoNumero)
            .HasColumnName("AcuerdoNumero")
            .HasMaxLength(50)
            .IsRequired();

        constructor.Property(medida => medida.AcuerdoAnio)
            .HasColumnName("AcuerdoAnio")
            .IsRequired();

        constructor.Property(medida => medida.AcuerdoArchivo)
            .HasColumnName("AcuerdoArchivo")
            .HasMaxLength(260)
            .IsRequired();

        constructor.Property(medida => medida.FechaInicio)
            .HasColumnName("FechaInicio")
            .HasColumnType("date")
            .IsRequired();

        constructor.Property(medida => medida.FechaFin)
            .HasColumnName("FechaFin")
            .HasColumnType("date")
            .IsRequired();

        constructor.Property(medida => medida.Descripcion)
            .HasColumnName("Descripcion")
            .HasMaxLength(300);

        constructor.Property(medida => medida.ResolucionNumero)
            .HasColumnName("ResolucionNumero")
            .HasMaxLength(50);

        constructor.Property(medida => medida.ResolucionAnio)
            .HasColumnName("ResolucionAnio");

        constructor.Property(medida => medida.ResolucionArchivo)
            .HasColumnName("ResolucionArchivo")
            .HasMaxLength(260);

        constructor.Property(medida => medida.FechaRegistroUtc)
            .HasColumnName("FechaRegistroUtc")
            .HasColumnType("datetime2")
            .IsRequired();

        constructor.Property(medida => medida.CreadoPorUsuarioId)
            .HasColumnName("CreadoPorUsuarioId")
            .IsRequired();

        constructor.Property(medida => medida.Estado)
            .HasColumnName("Estado")
            .HasMaxLength(20)
            .IsRequired();

        constructor.Property(medida => medida.Activo)
            .HasColumnName("Activo")
            .IsRequired();

        // La vigencia debe terminar después de iniciar.
        // El estado solo puede tomar los valores definidos por el negocio.
        constructor.ToTable(tabla =>
        {
            tabla.HasCheckConstraint(
                "CK_MedidasDescongestion_Vigencia",
                "[FechaFin] > [FechaInicio]");
            tabla.HasCheckConstraint(
                "CK_MedidasDescongestion_Estado",
                "[Estado] IN ('Creada', 'Notificada', 'Inactiva')");
        });

        // Un mismo acuerdo no puede estar activo dos veces en el mismo consejo.
        // Las medidas inactivas se excluyen para permitir volver a crear el acuerdo tras inactivarlo.
        constructor.HasIndex(medida => new { medida.AcuerdoNumero, medida.AcuerdoAnio, medida.ConsejoSeccionalId })
            .IsUnique()
            .HasFilter("[Activo] = 1")
            .HasDatabaseName("UX_MedidasDescongestion_Acuerdo");

        // Restrict: no se puede borrar un consejo ni un usuario que tenga medidas registradas.
        constructor.HasOne<MaestraConsejoSeccional>()
            .WithMany()
            .HasForeignKey(medida => medida.ConsejoSeccionalId)
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(medida => medida.CreadoPorUsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
