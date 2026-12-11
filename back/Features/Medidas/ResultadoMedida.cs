using Runpd.Api.Features.Medidas.Contracts;

namespace Runpd.Api.Features.Medidas;

/// <summary>
/// Indica el resultado de una operación sobre medidas.
/// </summary>
public enum EstadoOperacionMedida
{
    /// <summary>La operación se completó correctamente.</summary>
    Ok,

    /// <summary>El usuario autenticado no existe o está inactivo.</summary>
    UsuarioNoEncontrado,

    /// <summary>El usuario autenticado no tiene un consejo seccional asignado.</summary>
    UsuarioSinConsejo,

    /// <summary>La vigencia no es válida: la fecha de fin debe ser posterior a la de inicio.</summary>
    FechasInvalidas,

    /// <summary>Una distribución tiene el mismo despacho como origen y destino.</summary>
    DistribucionInvalida,

    /// <summary>Algún archivo no es PDF, Word o Excel, supera el tamaño permitido o falta el acuerdo.</summary>
    ArchivoInvalido,

    /// <summary>Un despacho o usuario referenciado no existe.</summary>
    RelacionInvalida,

    /// <summary>Ya existe una medida con el mismo número y año de acuerdo en el consejo seccional.</summary>
    AcuerdoDuplicado,

    /// <summary>Una ruta de distribución está repetida dentro de la medida.</summary>
    RegistroDuplicado,

    /// <summary>Algún despacho de la distribución no tiene un administrador activo asignado.</summary>
    DespachoSinAdministrador,

    /// <summary>La medida no puede notificarse porque algún despacho no tiene administrador activo o correo.</summary>
    AdministradorNoDisponible,

    /// <summary>La medida no existe o no pertenece al consejo seccional del usuario.</summary>
    NoEncontrada,

    /// <summary>La medida está anulada y no admite cambios.</summary>
    MedidaAnulada,

    /// <summary>La medida ya fue notificada y no se puede notificar nuevamente.</summary>
    MedidaNotificada,

    /// <summary>La medida tiene procesos registrados y el plan de distribución no se puede cambiar.</summary>
    MedidaConProcesos
}

/// <summary>
/// Resultado de una operación sobre medidas.
/// </summary>
/// <param name="Estado">Estado de la operación.</param>
/// <param name="Medida">Medida resultante cuando el estado es <see cref="EstadoOperacionMedida.Ok"/>.</param>
public sealed record ResultadoMedida(EstadoOperacionMedida Estado, MedidaDescongestion? Medida);
