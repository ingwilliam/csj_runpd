using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Runpd.Api.Features.Despachos;
using Runpd.Api.Features.Medidas;
using Runpd.Api.Features.TablasMaestras.ConsejosSeccionales;
using Runpd.Api.Features.Usuarios;

namespace Runpd.Api.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configura el mapeo de las solicitudes de administrador de despacho.
/// </summary>
public sealed class SolicitudAdministradorDespachoConfiguration
    : IEntityTypeConfiguration<SolicitudAdministradorDespacho>
{
    /// <summary>
    /// Define las columnas, relaciones e índices de la tabla de solicitudes.
    /// </summary>
    /// <param name="constructor">Constructor de configuración de la entidad.</param>
    public void Configure(EntityTypeBuilder<SolicitudAdministradorDespacho> constructor)
    {
        constructor.ToTable("SolicitudesAdministradorDespacho");

        constructor.HasKey(solicitud => solicitud.Id);

        constructor.Property(solicitud => solicitud.Id)
            .HasColumnName("Id")
            .ValueGeneratedNever();

        constructor.Property(solicitud => solicitud.DespachoId)
            .HasColumnName("DespachoId")
            .IsRequired();

        constructor.Property(solicitud => solicitud.ConsejoSeccionalId)
            .HasColumnName("ConsejoSeccionalId")
            .IsRequired();

        constructor.Property(solicitud => solicitud.Tipo)
            .HasColumnName("Tipo")
            .HasConversion<string>()
            .HasMaxLength(20)
            .IsRequired();

        constructor.Property(solicitud => solicitud.SolicitanteUsuarioId)
            .HasColumnName("SolicitanteUsuarioId")
            .IsRequired();

        constructor.Property(solicitud => solicitud.AdministradorActualUsuarioId)
            .HasColumnName("AdministradorActualUsuarioId");

        constructor.Property(solicitud => solicitud.NuevoPrimerNombre)
            .HasColumnName("NuevoPrimerNombre")
            .HasMaxLength(100)
            .IsRequired();

        constructor.Property(solicitud => solicitud.NuevoSegundoNombre)
            .HasColumnName("NuevoSegundoNombre")
            .HasMaxLength(100);

        constructor.Property(solicitud => solicitud.NuevoPrimerApellido)
            .HasColumnName("NuevoPrimerApellido")
            .HasMaxLength(100)
            .IsRequired();

        constructor.Property(solicitud => solicitud.NuevoSegundoApellido)
            .HasColumnName("NuevoSegundoApellido")
            .HasMaxLength(100);

        constructor.Property(solicitud => solicitud.NuevoCorreoElectronico)
            .HasColumnName("NuevoCorreoElectronico")
            .HasMaxLength(254)
            .IsRequired();

        constructor.Property(solicitud => solicitud.CorreoEnviado)
            .HasColumnName("CorreoEnviado")
            .IsRequired();

        constructor.Property(solicitud => solicitud.FechaCreacionUtc)
            .HasColumnName("FechaCreacionUtc")
            .HasColumnType("datetime2")
            .IsRequired();

        // Restrict: no se puede borrar un despacho, consejo o usuario referenciado por una solicitud.
        constructor.HasOne<Despacho>()
            .WithMany()
            .HasForeignKey(solicitud => solicitud.DespachoId)
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasOne<MaestraConsejoSeccional>()
            .WithMany()
            .HasForeignKey(solicitud => solicitud.ConsejoSeccionalId)
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(solicitud => solicitud.SolicitanteUsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(solicitud => solicitud.AdministradorActualUsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasIndex(solicitud => solicitud.DespachoId)
            .HasDatabaseName("IX_SolicitudesAdministradorDespacho_DespachoId");

        constructor.HasIndex(solicitud => solicitud.SolicitanteUsuarioId)
            .HasDatabaseName("IX_SolicitudesAdministradorDespacho_SolicitanteUsuarioId");

        constructor.HasIndex(solicitud => solicitud.AdministradorActualUsuarioId)
            .HasDatabaseName("IX_SolicitudesAdministradorDespacho_AdministradorActualUsuarioId");

        constructor.HasIndex(solicitud => solicitud.FechaCreacionUtc)
            .HasDatabaseName("IX_SolicitudesAdministradorDespacho_FechaCreacionUtc");
    }
}
