namespace Runpd.Api.Features.Procesos.Contracts;

/// <summary>
/// Datos de un despacho usados por el módulo de procesos.
/// </summary>
/// <param name="Id">Identificador del despacho.</param>
/// <param name="Codigo">Código del despacho.</param>
/// <param name="Nombre">Nombre del despacho.</param>
/// <param name="EsDescongestion">Indica si el despacho es de descongestión.</param>
/// <param name="Estado">Estado funcional del despacho.</param>
/// <param name="Promiscuo">Indica si el despacho es promiscuo.</param>
/// <param name="Direccion">Dirección del despacho, si existe.</param>
/// <param name="Correo">Correo del despacho, si existe.</param>
/// <param name="MunicipioId">Identificador del municipio.</param>
/// <param name="MunicipioNombre">Nombre del municipio.</param>
/// <param name="JurisdiccionId">Identificador de la jurisdicción.</param>
/// <param name="JurisdiccionNombre">Nombre de la jurisdicción.</param>
/// <param name="DistritoId">Identificador del distrito, si existe.</param>
/// <param name="DistritoNombre">Nombre del distrito, si existe.</param>
/// <param name="CircuitoId">Identificador del circuito, si existe.</param>
/// <param name="CircuitoNombre">Nombre del circuito, si existe.</param>
/// <param name="EspecialidadId">Identificador de la especialidad, si existe.</param>
/// <param name="EspecialidadNombre">Nombre de la especialidad, si existe.</param>
/// <param name="SubEspecialidadId">Identificador de la sub especialidad, si existe.</param>
/// <param name="SubEspecialidadNombre">Nombre de la sub especialidad, si existe.</param>
public sealed record DespachoProcesoResponse(
    Guid Id,
    string Codigo,
    string Nombre,
    bool EsDescongestion,
    string Estado,
    bool Promiscuo,
    string? Direccion,
    string? Correo,
    Guid MunicipioId,
    string MunicipioNombre,
    Guid JurisdiccionId,
    string JurisdiccionNombre,
    Guid? DistritoId,
    string? DistritoNombre,
    Guid? CircuitoId,
    string? CircuitoNombre,
    Guid? EspecialidadId,
    string? EspecialidadNombre,
    Guid? SubEspecialidadId,
    string? SubEspecialidadNombre);

/// <summary>
/// Administrador de un despacho dentro de una medida.
/// </summary>
/// <param name="UsuarioId">Identificador del usuario administrador.</param>
/// <param name="NombreCompleto">Nombre completo del administrador.</param>
/// <param name="CorreoElectronico">Correo electrónico del administrador.</param>
/// <param name="Activo">Indica si el administrador está activo.</param>
public sealed record AdministradorProcesoResponse(
    Guid UsuarioId,
    string NombreCompleto,
    string CorreoElectronico,
    bool Activo);

/// <summary>
/// Distribución origen-destino de una medida con sus cupos y procesos registrados.
/// </summary>
/// <param name="DistribucionId">Identificador de la distribución.</param>
/// <param name="DespachoId">Identificador del despacho destino.</param>
/// <param name="Codigo">Código del despacho destino.</param>
/// <param name="Nombre">Nombre del despacho destino.</param>
/// <param name="ProcesosAutorizados">Cupo autorizado para la ruta.</param>
/// <param name="ProcesosRegistrados">Procesos activos registrados en la ruta.</param>
/// <param name="ProcesosPendientes">Procesos registrados pendientes de envío.</param>
/// <param name="ProcesosEnviados">Procesos ya enviados al destino.</param>
/// <param name="Administrador">Administrador del despacho destino, si está registrado.</param>
public sealed record DestinoDistribucionResponse(
    Guid DistribucionId,
    Guid DespachoId,
    string Codigo,
    string Nombre,
    int ProcesosAutorizados,
    int ProcesosRegistrados,
    int ProcesosPendientes,
    int ProcesosEnviados,
    AdministradorProcesoResponse? Administrador);
