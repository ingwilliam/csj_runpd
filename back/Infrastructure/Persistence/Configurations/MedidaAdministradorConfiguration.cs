using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Runpd.Api.Features.Despachos;
using Runpd.Api.Features.Medidas;
using Runpd.Api.Features.Usuarios;

namespace Runpd.Api.Infrastructure.Persistence.Configurations;

/// <summary>
/// Configura el mapeo de los administradores de despacho de una medida al esquema de SQL Server.
/// </summary>
public sealed class MedidaAdministradorConfiguration : IEntityTypeConfiguration<MedidaAdministrador>
{
    /// <summary>
    /// Define las columnas, el índice único por despacho y las relaciones de la tabla.
    /// </summary>
    /// <param name="constructor">Constructor de configuración de la entidad.</param>
    public void Configure(EntityTypeBuilder<MedidaAdministrador> constructor)
    {
        constructor.ToTable("MedidasAdministradores");

        constructor.HasKey(administrador => administrador.Id);

        constructor.Property(administrador => administrador.Id)
            .HasColumnName("Id")
            .ValueGeneratedNever();

        constructor.Property(administrador => administrador.MedidaId)
            .HasColumnName("MedidaId")
            .IsRequired();

        constructor.Property(administrador => administrador.DespachoId)
            .HasColumnName("DespachoId")
            .IsRequired();

        constructor.Property(administrador => administrador.UsuarioId)
            .HasColumnName("UsuarioId")
            .IsRequired();

        // Cada despacho de una medida tiene un solo administrador.
        constructor.HasIndex(administrador => new { administrador.MedidaId, administrador.DespachoId })
            .IsUnique()
            .HasDatabaseName("UX_MedidasAdministradores_Despacho");

        // Cascade: al borrar una medida se borran sus asignaciones de administradores.
        constructor.HasOne<MedidaDescongestion>()
            .WithMany()
            .HasForeignKey(administrador => administrador.MedidaId)
            .OnDelete(DeleteBehavior.Cascade);

        // Restrict: no se puede borrar un despacho ni un usuario asignado a una medida.
        constructor.HasOne<Despacho>()
            .WithMany()
            .HasForeignKey(administrador => administrador.DespachoId)
            .OnDelete(DeleteBehavior.Restrict);

        constructor.HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(administrador => administrador.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
