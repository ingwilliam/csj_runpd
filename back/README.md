# API Runpd

API de administración de usuarios y roles con ASP.NET Core, Entity Framework Core, SQL Server y autenticación JWT.

## Estructura

- `Features/Usuarios`: endpoints, lógica y contratos de usuarios.
- `Features/Roles`: endpoints, lógica y contratos de roles.
- `Infrastructure/Persistence`: contexto y mapeo a SQL Server.
- `Migrations`: migraciones de la base de datos.

## Preparar el entorno local

El archivo `.env` local no se versiona. Créalo desde la plantilla y completa `DB_PASSWORD` con la contraseña local de SQL Server:

```powershell
Copy-Item .env.example .env
```

Si una clave contiene `$` o `#`, escríbela entre comillas simples en `.env`. Configura `JWT_SECRET` con una clave aleatoria de al menos 32 bytes; usa un valor diferente por entorno. La plantilla `.env.example` no contiene secretos.

En desarrollo, la API carga `.env` automáticamente al ejecutar `dotnet run`. En esa ejecución `DB_HOST=127.0.0.1`; en el contenedor, Compose lo cambia a `sqlserver`.

## Migraciones de base de datos

En desarrollo, `dotnet run` aplica automáticamente las migraciones pendientes al iniciar. Para aplicarlas manualmente, con SQL Server en ejecución, usa:

```powershell
dotnet tool restore
dotnet ef database update
```

Las migraciones crean las tablas `Usuarios`, `Roles` y `UsuariosRoles`. Para cambios futuros, genera una nueva migración con `dotnet ef migrations add NombreDescriptivo`. En producción, aplica las migraciones como un paso controlado del despliegue; el contenedor no las ejecuta automáticamente.

## Roles y administrador inicial

Al iniciar, la API verifica que existan los seis roles del sistema (`Administrador del sistema`, `Administrador de la UDAE`, `Administrador del Consejo Seccional`, `Administrador del Despacho`, `Consulta` y `Reportes`) y reactiva los que hayan sido desactivados manualmente.

Si no existe ningún usuario activo con el rol `Administrador del sistema`, la API usa `ADMIN_EMAIL`. Si el usuario ya existe, le garantiza el rol, lo activa si hace falta y le asigna `ADMIN_PASSWORD` (mínimo 8 caracteres) solo si no tiene contraseña; nunca la sobrescribe. Si el usuario no existe, lo crea con `ADMIN_PASSWORD` y los nombres `ADMIN_PRIMER_NOMBRE`, `ADMIN_SEGUNDO_NOMBRE`, `ADMIN_PRIMER_APELLIDO` y `ADMIN_SEGUNDO_APELLIDO` (los dos últimos opcionales). Si `ADMIN_EMAIL` no está configurado y no hay administrador activo, deja una advertencia en el log.

En producción, configura estas variables desde el gestor de secretos. No guardes credenciales en archivos versionados.

## Ejecutar directamente en el equipo

```powershell
dotnet run --project .\Runpd.Api.csproj
```

La API queda disponible en `http://localhost:5159`.

## Ejecutar en Docker

El contenedor de SQL Server debe estar activo en la red Docker `sql_server_default`. Desde esta carpeta, ejecuta:

```powershell
docker compose up --build -d
```

Compose toma las credenciales de `.env` y configura el host como `sqlserver`. El `.env` no se copia a la imagen ni debe desplegarse en producción.

En producción, configura las variables `DB_*` desde el gestor de secretos del entorno y usa un usuario SQL dedicado con permisos limitados, no `sa`.

`POST /api/autenticacion/login` recibe `correoElectronico` y `contrasena`. Si las credenciales pertenecen a un usuario activo, devuelve `accessToken`, `tokenType` (`Bearer`) y `expiraUtc`. Las credenciales inválidas o los usuarios inactivos reciben `401`.

Todos los endpoints de `/api/usuarios` y `/api/roles` requieren un JWT válido cuyo usuario tenga el rol `Administrador del sistema`. Envía el token en el encabezado `Authorization: Bearer <accessToken>`. Las rutas devuelven `401` si falta o no es válido el token y `403` si el usuario autenticado carece del rol requerido. Los tokens duran 60 minutos.

`GET /api/usuarios` acepta `pagina` (1 por defecto), `tamano` (20 por defecto, máximo 100), `busqueda` (máximo 100 caracteres) y `estado` (`todos`, `activos` o `inactivos`). Devuelve `items`, `pagina`, `tamano`, `total`, `totalPaginas`, `totalUsuarios`, `totalActivos` y `totalInactivos`. `total` corresponde al resultado filtrado; los totales globales no aplican filtros. La búsqueda recorre nombres, correo y roles sin distinguir mayúsculas ni tildes, y el listado se ordena del más reciente al más antiguo. Los parámetros inválidos responden `400`.

El resto de endpoints de `/api/usuarios` son `GET/{id}`, `POST`, `PUT/{id}`, `PUT/{id}/roles` y `PATCH /{id}/activo/{true|false}`. El `id` es un UUID (`Guid`). El JSON de un usuario usa `id`, `primerNombre`, `segundoNombre`, `primerApellido`, `segundoApellido`, `correoElectronico`, `activo`, `fechaCreacionUtc`, `roles`, `consejoSeccionalId`, `consejoSeccionalNombre`, `despachoId` y `despachoNombre`; `segundoNombre`, `segundoApellido`, `consejoSeccionalId`, `consejoSeccionalNombre`, `despachoId` y `despachoNombre` pueden ser `null`. `POST` crea al usuario activo y exige `contrasena`; la contraseña se guarda como hash en la columna `Contrasena` y nunca se devuelve. `PATCH /{id}/activo/{true|false}` es la única forma de activar o desactivar, y conserva el registro.

Un usuario puede tener varios roles. `POST` y `PUT/{id}` aceptan `roles` opcional con GUIDs de roles activos: si un rol no existe o está inactivo responden `400` y no modifican nada. En `POST`, omitir `roles` crea el usuario sin roles. En `PUT/{id}`, omitir `roles` deja los roles igual, `[]` quita todos y una lista los reemplaza. Para cambiar solo los roles sin reenviar los datos del usuario usa `PUT /api/usuarios/{id}/roles` con el cuerpo `{"roles":["<guid>","<guid>"],"consejoSeccionalId":"<guid>","despachoId":"<guid>"}`; `consejoSeccionalId` y `despachoId` son opcionales y, si se omiten, conservan el valor actual. Ninguna de estas operaciones puede dejar el sistema sin un usuario activo con el rol `Administrador del sistema`.

El consejo seccional es obligatorio para los roles `Administrador del Consejo Seccional` y `Administrador del Despacho`. El despacho es obligatorio solo para `Administrador del Despacho`, debe estar activo y pertenecer al consejo seleccionado. Un despacho solo puede estar asignado a un usuario, incluso si ese usuario está inactivo; el índice único filtrado `UX_Usuarios_DespachoId` impide duplicados. Al quitar el rol de despacho, el despacho se limpia; el consejo se limpia cuando no queda ningún rol que lo exija. Los estados de validación responden `400` o `409` con un mensaje en español.

Los roles se administran con `GET /api/roles`, `POST /api/roles` y `PATCH /api/roles/{id}/activo/{true|false}`. El catálogo del sistema es `Administrador del sistema`, `Administrador de la UDAE`, `Administrador del Consejo Seccional`, `Administrador del Despacho`, `Consulta` y `Reportes`; estos roles no pueden desactivarse. Un rol personalizado solo se desactiva si no tiene usuarios asignados.

Todas las tablas de negocio incluyen `Activo` y `FechaCreacionUtc`; la tabla puente `UsuariosRoles` no los necesita porque asignar o quitar un rol es un `INSERT` o `DELETE`.

## Tablas maestras

Las tablas maestras son catálogos de solo consulta para usuarios autenticados. Cada una vive en su carpeta dentro de `Features/TablasMaestras/`.

`MaestraConsejosSeccionales` guarda los consejos seccionales con `Id`, `Nombre`, `Activo` y `FechaCreacionUtc`. Al crearse, el registro queda activo. La migración `SembrarConsejosSeccionales` carga los 24 consejos seccionales con IDs fijos, porque otras tablas los referencian. La carga solo inserta los IDs que no existen, así que es segura en bases con datos previos. Al revertirla no se borran datos.

`GET /api/maestras/consejos-seccionales` requiere un JWT válido (cualquier rol) y devuelve solo los consejos activos, ordenados por nombre, como lista simple: `[{ id, nombre, activo, fechaCreacionUtc }]`. Sin token responde `401`.

`MaestraDepartamentos` guarda los departamentos con `Id`, `Nombre`, `CodigoDivpola` (DIVIPOLA, único y guardado como texto para conservar los ceros iniciales), `Activo` y `FechaCreacionUtc`. La migración `SembrarDepartamentos` carga los 33 registros (32 departamentos y Bogotá, D.C.) con IDs fijos y la misma regla de inserción segura. `GET /api/maestras/departamentos` requiere JWT (cualquier rol) y devuelve solo los activos, como lista simple con `codigoDivpola`.

`MaestraMunicipios` guarda los municipios con `Id`, `Tipo`, `Pdet`, `Nombre`, `CodigoDivpola` (único), `DepartamentoId` (obligatorio), `ConsejoSeccionalId` y `DireccionSeccionalId` (opcionales), `Activo` y `FechaCreacionUtc`. La migración `SembrarMunicipios` carga los 1122 municipios con IDs fijos y la misma regla de inserción segura. `GET /api/maestras/municipios?departamentoId={guid}` requiere JWT y devuelve los municipios activos del departamento, ordenados por nombre. Sin `departamentoId` responde `400`.

`MaestraJurisdicciones` guarda las jurisdicciones con `Id`, `Nombre`, `Funcion`, `Activo` y `FechaCreacionUtc`. La migración `SembrarJurisdicciones` carga las 5 jurisdicciones con IDs fijos y la misma regla de inserción segura. `GET /api/maestras/jurisdicciones` requiere JWT (cualquier rol) y devuelve solo las activas, ordenadas por nombre.

`MaestraEntidades` guarda las entidades con `Id`, `Codigo`, `Nombre`, `JurisdiccionId` (obligatorio), `Activo` y `FechaCreacionUtc`. `JurisdiccionId` referencia a `MaestraJurisdicciones` con borrado restringido. La migración `SembrarEntidades` carga las 13 entidades con IDs fijos y la misma regla de inserción segura. `GET /api/maestras/entidades` requiere JWT (cualquier rol) y devuelve solo las activas, ordenadas por nombre.

`MaestraDireccionesSeccionales` sigue el mismo patrón. La migración `SembrarDireccionesSeccionales` carga las 23 direcciones seccionales con IDs fijos, con la misma regla de inserción segura y sin borrado al revertir. `GET /api/maestras/direcciones-seccionales` requiere JWT (cualquier rol) y devuelve solo las activas, como lista simple.

`MaestraEspecialidades` guarda las especialidades con `Id`, `Nombre`, `Descripcion` (opcional), `Activo` y `FechaCreacionUtc`. La migración `SembrarEspecialidades` carga las 4 especialidades (Civil, Familia, Laboral y Penal) con IDs fijos y la misma regla de inserción segura. `GET /api/maestras/especialidades` requiere JWT (cualquier rol) y devuelve solo las activas, ordenadas por nombre.

`MaestraSubEspecialidades` guarda las sub especialidades con `Id`, `EspecialidadId` (opcional, referencia a `MaestraEspecialidades` con borrado restringido), `Nombre`, `Descripcion` (opcional), `Promiscuo`, `Codigo` (opcional y no único), `Activo` y `FechaCreacionUtc`. La migración `SembrarSubEspecialidades` carga las 40 sub especialidades con IDs fijos y la misma regla de inserción segura. `GET /api/maestras/sub-especialidades` requiere JWT (cualquier rol) y devuelve solo las activas, ordenadas por nombre.

`MaestraDistritos` guarda los distritos con `Id`, `Nombre`, `JurisdiccionId` (obligatorio, referencia a `MaestraJurisdicciones` con borrado restringido), `SubEspecialidadId` (opcional, referencia a `MaestraSubEspecialidades` con borrado que deja la relación en nulo), `Activo` y `FechaCreacionUtc`. La migración `SembrarDistritos` carga los 169 distritos con IDs fijos y la misma regla de inserción segura. `GET /api/maestras/distritos` requiere JWT (cualquier rol) y devuelve solo los activos, ordenados por nombre.

`MaestraCircuitos` guarda los circuitos con `Id`, `Nombre`, `DistritoId` (obligatorio, referencia a `MaestraDistritos` con borrado restringido), `SubEspecialidadId` (opcional, referencia a `MaestraSubEspecialidades` con borrado que deja la relación en nulo), `Activo` y `FechaCreacionUtc`. La migración `SembrarCircuitos` carga los 745 circuitos con IDs fijos y la misma regla de inserción segura. `GET /api/maestras/circuitos` requiere JWT (cualquier rol) y devuelve solo los activos, ordenados por nombre.

`MaestraDespachosClasificaciones` guarda la clasificación territorial de los despachos con `Id`, `JurisdiccionId`, `MunicipioId`, `SubEspecialidadId` (opcional), `DistritoId`, `CircuitoId` (opcional), `Activo` y `FechaCreacionUtc`. El índice único sobre `(JurisdiccionId, MunicipioId, SubEspecialidadId)` garantiza una sola clasificación por sub especialidad; EF agrega el filtro `SubEspecialidadId IS NOT NULL`, por lo que puede haber varias generales y el resolver devuelve la primera. La migración `SembrarDespachosClasificaciones` carga 10 registros con IDs fijos: cinco generales y cinco específicos para municipios de Antioquia.

`GET /api/maestras/despachos-clasificaciones/resolver-territorio?jurisdiccionId={guid}&municipioId={guid}&subEspecialidadId={guid}` requiere JWT (cualquier rol). `jurisdiccionId` y `municipioId` son obligatorios; sin ellos responde `400`. Devuelve `{ general, especifico }`: `general` es el registro activo con `SubEspecialidadId` nulo y `especifico` es el registro activo de la sub especialidad solicitada. Si no se envía `subEspecialidadId`, `especifico` es `null`; si no hay coincidencia, el campo correspondiente es `null`.

## Despachos

Los despachos son un módulo propio en `Features/Despachos/`, con CRUD y sin siembra de datos. La tabla `Despachos` tiene un índice único en `Codigo`, y sus relaciones apuntan a las tablas maestras: `MunicipioId` y `JurisdiccionId` son obligatorias; `EspecialidadId`, `SubEspecialidadId`, `DistritoId`, `CircuitoId`, `DistritoSubEspecialidadId`, `CircuitoSubEspecialidadId` y `EntidadId` son opcionales. `SubEspecialidadId` usa borrado que deja la relación en nulo; el resto restringe el borrado.

El estado (`CREADO`, `MODIFICADO`, `TRASLADADO` o `SUPRIMIDO`) lo envía el front y el backend solo valida que sea uno de esos valores.

Endpoints:
- `GET /api/despachos`: lista paginada (`pagina`, `tamano`, `busqueda` por código o nombre, `estado` con `todos`, `activos` o `inactivos`). Roles: `Administrador de la UDAE`, `Consulta` y `Administrador del sistema`.
- `GET /api/despachos/opciones?consejoSeccionalId={guid}&usuarioId={guid}`: devuelve los despachos activos disponibles del consejo, ordenados por código, como `[{ id, codigo, nombre }]`. Omite los despachos ya asignados a otro administrador; `usuarioId` es opcional y conserva el despacho del usuario que se edita. Mismos roles de lectura.
- `GET /api/despachos/{id}`: mismos roles de lectura.
- `POST /api/despachos`: crea un despacho (`201`). Solo `Administrador de la UDAE`.
- `PUT /api/despachos/{id}`: actualiza los datos. Solo `Administrador de la UDAE`.
- `PATCH /api/despachos/{id}/activo/{true|false}`: cambia solo `Activo`. Solo `Administrador de la UDAE`.

Respuestas de error: `400` si una relación no existe o está inactiva, `404` si el despacho no existe y `409` si el código ya pertenece a otro despacho.

## Medidas de descongestión

Una medida agrupa un acuerdo, sus archivos y una o más distribuciones de procesos entre despachos del consejo seccional. El administrador de cada despacho se obtiene del usuario activo con rol `Administrador del Despacho` que tiene asignado ese `DespachoId`; no existe una asignación de administradores por medida. La tabla `MedidasAdministradores` fue eliminada.

- `GET /api/medidas/opciones`: devuelve los despachos activos del consejo con su administrador actual, activo o inactivo:
  `{ id, codigo, nombre, tieneAdministrador, administrador: { id, primerNombre, segundoNombre, primerApellido, segundoApellido, correoElectronico, activo } | null }`.
- `POST /api/medidas` y `PUT /api/medidas/{id}`: rechazan la operación con `400` si algún despacho de la distribución no tiene un administrador activo.
- `GET /api/medidas/{id}`: devuelve `administradores` derivados del usuario asignado a cada despacho, con su estado `activo`.
- `POST /api/medidas/{id}/notificar`: exige que todos los despachos involucrados tengan un administrador activo con correo; si falta alguno, responde `409` y no cambia el estado.
- `POST /api/medidas/solicitud-administrador-despacho`: con rol `Administrador del Consejo Seccional`, envía a todos los administradores del sistema activos un correo para crear, activar o cambiar el administrador de un despacho del consejo. Cuerpo:
  ```json
  {
    "despachoId": "<guid>",
    "tipo": "Creacion",
    "nuevoAdministrador": {
      "primerNombre": "...",
      "segundoNombre": null,
      "primerApellido": "...",
      "segundoApellido": null,
      "correoElectronico": "..."
    }
  }
  ```
  `tipo` puede ser `Creacion` o `Cambio`. Responde `409` si el despacho ya tiene administrador activo para una creación, si un cambio no tiene administrador actual o si el nuevo administrador es igual al actual. Si el correo propuesto ya existe, la solicitud se envía con un aviso. Cada solicitud se guarda en `SolicitudesAdministradorDespacho` para auditoría, con `CorreoEnviado` para indicar si el correo salió correctamente.

## Procesos de descongestión (despacho origen)

Los procesos los registra el usuario con rol `Administrador del Despacho` que tiene asignado el **despacho origen**. El rol `Administrador del sistema` no basta por sí solo. Solo se pueden seleccionar medidas activas, en estado `Notificada` y no vencidas.

El cupo se controla por distribución origen→destino: cada proceso se asocia a una `MedidaDistribucion` y no puede superar sus `ProcesosAutorizados`. El envío es por lotes y puede ser parcial. Un proceso enviado queda bloqueado para edición y eliminación.

Endpoints:

- `GET /api/procesos/despachos`: despacho asignado al usuario, si aparece como origen en alguna medida, para mostrar su información.
- `GET /api/procesos/medidas`: medidas donde el despacho del usuario aparece como origen, con su resumen, destinos, cupos y administradores derivados del usuario.
- `GET /api/procesos/medidas/{medidaId}/despachos/{despachoOrigenId}/procesos`: página de procesos con búsqueda por código, demandante o demandado.
- `GET /api/procesos/{id}`: detalle del proceso con sus partes y datos de envío.
- `POST /api/procesos/medidas/{medidaId}/despachos/{despachoOrigenId}/procesos`: registra un proceso pendiente.
- `PUT /api/procesos/{id}`: actualiza un proceso pendiente.
- `DELETE /api/procesos/{id}`: elimina lógicamente un proceso pendiente; los enviados no se pueden eliminar.
- `POST /api/procesos/medidas/{medidaId}/despachos/{despachoOrigenId}/envios`: envía los procesos seleccionados al administrador del despacho destino.
- `GET /api/procesos/catalogos`: estados procesales, tipos de persona y roles de parte.

Reglas principales:

- El código del proceso debe tener exactamente 23 dígitos y es único entre procesos activos.
- La fecha de última actuación no puede ser futura.
- Se exige al menos un demandante y un demandado. Para persona natural son obligatorios primer nombre y primer apellido; para persona jurídica, la razón social. Todas las partes requieren correo válido.
- Los procesos nuevos quedan en estado `Pendiente`; el envío los pasa a `Enviado` con fecha y usuario.
- El envío exige que el despacho destino tenga un usuario activo con rol de administrador y correo.
- La notificación se envía al administrador del destino con copia a los administradores activos del Consejo Seccional. Si falla el SMTP, los procesos no se marcan como enviados y se puede reintentar.
- Si una medida ya tiene procesos, no se puede cambiar su distribución; los demás datos de la medida se pueden actualizar. El backend responde `409` si el plan cambia.

Respuestas de error: `400` por datos inválidos, `403` si el usuario no administra el despacho origen, `404` si la medida o el proceso no existen, `409` por cupo completo, código repetido, medida no disponible, proceso ya enviado o destino sin administrador, y `502` si falla el correo. La eliminación de procesos pendientes es lógica: se conserva el registro con `Activo = 0`.
