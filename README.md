# Vida Universitaria

Plataforma SaaS de reseñas de profesores y cursos, matrículas estudiantiles y reportes para universidades. La API REST está desarrollada con ASP.NET Core 10 y SQL Server.

**Bases de Datos II · BTI23**

Universidad Latina de Costa Rica · Escuela de Tecnologías de la Información y Comunicación

[Instalar la base de datos](#instalación-y-ejecución-de-la-base-de-datos) · [Iniciar la API](#ejecución-de-la-api) · [Probar en Swagger](#demostración-en-swagger) · [Revisar las pruebas](#pruebas-funcionales) · [Examinar los planes de ejecución](#optimización-de-consultas)

## Integrantes

| Estudiante | GitHub |
|---|---|
| Kendall Quesada | kenmendoza2712-ops|
| Maverick García | MavGarciaB|
| Yorleni Rivera | Yorleni-06|
| Diego Marchena | DiegoMarchena06|

## Descripción

Un estudiante con perfil académico consulta sus matrículas, elige una lección y escribe una reseña con calificaciones y comentarios. La reseña entra en revisión. Cuando un administrador la publica, cualquier visitante puede consultarla y sus calificaciones cuentan para la reputación del profesor. Si el administrador la oculta, sale de la consulta pública y del cálculo.

El modelo de servicio contempla acceso gratuito para estudiantes y planes de suscripción para universidades. La aplicación registra planes y períodos, calcula la vigencia de cada suscripción y ofrece reportes a administradores y coordinadores. La autorización de los reportes depende del rol y es independiente de la vigencia de la suscripción.

## Arquitectura

```text
Swagger UI u otro cliente HTTP
    │  HTTPS · JSON · JWT para operaciones protegidas
    ▼
API REST · ASP.NET Core 10
    │  Controladores → servicios → EF Core y Microsoft.Data.SqlClient
    ▼
SQL Server · VidaUniversitariaDB · esquema VidaU
    Procedimientos almacenados, funciones, tablas y triggers
```

| Componente | Responsabilidad |
|---|---|
| [Program.cs](database/API/Vidauniversitaria.Api/Program.cs) | Configura la conexión, los servicios, la autenticación, la autorización y OpenAPI. |
| [Controllers](database/API/Vidauniversitaria.Api/Controllers) y [DTOs](database/API/Vidauniversitaria.Api/DTOs) | Reciben las solicitudes, validan sus campos y definen la forma de las respuestas. |
| [Security](database/API/Vidauniversitaria.Api/Security) | Genera los JWT y aplica las reglas generales por rol. Los atributos de cada acción definen las excepciones. |
| [Services](database/API/Vidauniversitaria.Api/Services) y [Data](database/API/Vidauniversitaria.Api/Data) | Ejecutan procedimientos con parámetros y traducen los errores de negocio a respuestas HTTP. El perfil combina los datos personales y las ubicaciones de dos conjuntos de resultados. |
| [Models/Scaffold](database/API/Vidauniversitaria.Api/Models/Scaffold) | Contiene las entidades generadas a partir del esquema relacional. |
| [SQL Server](database) | Mantiene las relaciones y restricciones, ejecuta transacciones y registra la actividad en bitácora. |

## Estructura del repositorio

[Diagramas](Diagramas) reúne los modelos del proyecto. [database](database) contiene los scripts SQL y [database/API](database/API) agrupa la aplicación, los permisos y las pruebas de acceso.

<details>
<summary>Ver el árbol de carpetas y archivos principales</summary>

```text
VidaUniversitaria/
├── Diagramas/
│   ├── UML-E-R.jpg.jpeg
│   └── ModeloRelacional (2).jpg.jpeg
├── database/
│   ├── API/
│   │   ├── Permisos_API.sql
│   │   ├── Permisos_Auth.sql
│   │   ├── Prueba_Registro_Rol.sql
│   │   ├── Verificacion_Permisos.sql
│   │   ├── Revision_Auth.md
│   │   ├── Plan_Hash_Contrasenas.md
│   │   └── Vidauniversitaria.Api/
│   │       ├── Controllers/
│   │       ├── Data/
│   │       │   ├── Scaffold/VidaUniversitariaScaffoldContext.cs
│   │       │   └── SqlExceptionHandler.cs
│   │       ├── DTOs/
│   │       ├── Models/Scaffold/
│   │       ├── Properties/launchSettings.json
│   │       ├── Security/
│   │       ├── Services/
│   │       ├── Program.cs
│   │       ├── Vidauniversitaria.Api.csproj
│   │       ├── Vidauniversitaria.Api.slnx
│   │       ├── Vidauniversitaria.Api.Auth.http
│   │       └── Vidauniversitaria.Api.http
│   ├── Control y Acceso/Control_Acceso.sql
│   ├── Funciones y Triggers/
│   │   ├── Funciones.sql
│   │   └── Triggers.sql
│   ├── Optimizaciones/
│   │   ├── 01_Carga_Volumen.sql
│   │   ├── 01_Indices.sql
│   │   ├── 02_Medicion.sql
│   │   ├── Plan_Antes.sqlplan
│   │   ├── Plan_despues.sqlplan
│   │   └── LEEME.md
│   ├── Procedimientos almacenados/
│   │   ├── 00_LEEME.txt
│   │   ├── 01_Rol.sql … 19_Carrera_Estudiante.sql
│   │   ├── 20_Autenticacion.sql
│   │   └── Procedimientos Completos/PROCEDIMIENTOS COMPLETOS.sql
│   ├── Pruebas/DATOS SEMILLA Y PRUEBAS.sql
│   └── Tablas/
│       ├── ESQUEMA Y TABLAS.sql
│       └── Tabla_*.sql
├── .gitattributes
├── .gitignore
├── NewRepo.slnx
└── README.md
```

</details>

## Modelo de datos

[Modelo entidad-relación](Diagramas/UML-E-R.jpg.jpeg) · [Modelo relacional](Diagramas/ModeloRelacional%20%282%29.jpg.jpeg) · [Definición SQL](database/Tablas/ESQUEMA%20Y%20TABLAS.sql)

| Área | Tablas |
|---|---|
| Identidad y auditoría | `Rol`, `Usuario`, `Bitacora` |
| Instituciones y suscripción | `Universidad`, `Sede`, `Plan`, `Suscripcion` |
| Oferta académica | `Carrera`, `Curso`, `Profesor`, `Leccion` |
| Perfiles y participación | `Estudiante`, `Matricula`, `Resennia`, `Evaluacion` |
| Relaciones | `Universidad_Profesor`, `Sede_Carrera`, `Carrera_Curso`, `Carrera_Estudiante` |

### Reglas de negocio

- **Cuenta y perfil.** El registro público asigna el rol `Estudiante`. Si se proporcionan `carnet`, `idCarrera` y `annoIngreso`, la misma transacción crea la cuenta, el perfil y su relación con la carrera. Una cuenta sin perfil puede iniciar sesión y consultar los catálogos.
- **Matrícula.** Se vincula al estudiante y admite los estados `Matriculado`, `Retirado` y `Finalizado`. La tabla `Matricula` no incluye un identificador de lección.
- **Reseñas.** Cada estudiante puede registrar una reseña por lección. Al crearla o editarla desde las rutas personales, queda en `EnRevision`. El administrador puede asignar `Visible` u `Oculta`. La consulta pública omite el identificador del estudiante.
- **Evaluaciones.** El estudiante solo puede crear, editar o eliminar evaluaciones de sus propias reseñas mientras estén en revisión. Las notas van de 1 a 5. El reporte promedia las evaluaciones de reseñas visibles y devuelve `null` si el profesor aún no tiene calificaciones públicas.
- **Suscripciones.** Una universidad no puede tener períodos activos superpuestos. La vigencia requiere estado `Activa` y que la fecha actual esté dentro del período. Una fecha final nula deja el período abierto.

## Objetos de la base de datos

El inventario cuenta cada objeto una sola vez, aunque aparezca en los scripts individuales y en el consolidado.

| Objeto | Cantidad | Alcance |
|---|---:|---|
| Tablas | 19 | 81 columnas y 20 claves foráneas |
| Procedimientos | 109 | 95 CRUD, 8 de autenticación, 3 consultas públicas, 1 promedio por reseña y 2 reportes |
| Funciones | 3 | `fn_Auth_IntentosFallidos`, `fn_Suscripcion_Vigente` y `fn_Profesor_Reputacion` |
| Triggers | 2 | `trg_Suscripcion_ValidarTraslape` y `trg_Resennia_AuditarEstado` |
| Índices de optimización | 8 | Un índice para acceso, tres para reputación y cuatro para perfil. Se cuentan solo los de `01_Indices.sql`. |
| Procedimientos con transacciones explícitas | 63 | Incluyen inicio, confirmación y reversión |

OpenAPI expone **119 operaciones HTTP en 57 rutas**, agrupadas en 21 controladores. Los servicios llaman a 108 procedimientos distintos. El procedimiento restante, `sp_Evaluacion_PromedioResennia`, se utiliza en las pruebas SQL.

## Requisitos

- SQL Server 2019 o posterior, incluida la edición Express, con autenticación de SQL Server habilitada para `app_user`.
- SQL Server Management Studio y una cuenta de instalación con permisos para crear la base, los inicios de sesión, los usuarios y los objetos.
- SDK de .NET 10, Git y acceso a los paquetes NuGet. Visual Studio con soporte para .NET 10 es opcional.
- Certificado HTTPS de desarrollo de confianza para ejecutar el perfil `https`.

## Instalación y ejecución de la base de datos

Para obtener una copia nueva, ejecutar en PowerShell lo siguiente.

```powershell
git clone https://github.com/kenmendoza2712-ops/VidaUniversitaria.git
Set-Location VidaUniversitaria
```

En SQL Server Management Studio (SSMS), conectarse con la cuenta de instalación a una instancia de laboratorio donde aún no exista `VidaUniversitariaDB`. Abrir y ejecutar los archivos completos, con sus separadores `GO`, en este orden.

| Paso | Script | Qué comprobar |
|---:|---|---|
| 1 | [ESQUEMA Y TABLAS.sql](database/Tablas/ESQUEMA%20Y%20TABLAS.sql) | Crea `VidaUniversitariaDB`, el esquema `VidaU` y 19 tablas. Los archivos `Tabla_*.sql` son las versiones individuales. |
| 2 | [Control_Acceso.sql](database/Control%20y%20Acceso/Control_Acceso.sql) | Crea los inicios de sesión y usuarios que falten. Si `app_user` ya existía, conserva su contraseña. |
| 3 | [PROCEDIMIENTOS COMPLETOS.sql](database/Procedimientos%20almacenados/Procedimientos%20Completos/PROCEDIMIENTOS%20COMPLETOS.sql) | Instala los procedimientos de las 19 tablas y de autenticación. Como alternativa, ejecutar los [20 archivos individuales](database/Procedimientos%20almacenados) en orden de `01_Rol.sql` a `20_Autenticacion.sql`. Elegir una sola opción. |
| 4 | [Funciones.sql](database/Funciones%20y%20Triggers/Funciones.sql) | Define las tres funciones y los dos procedimientos de reportes. La función de intentos fallidos también se define en el paso 3. |
| 5 | [Triggers.sql](database/Funciones%20y%20Triggers/Triggers.sql) | Instala el control de traslapes y el registro de cambios de estado de las reseñas. |
| 6 | [DATOS SEMILLA Y PRUEBAS.sql](database/Pruebas/DATOS%20SEMILLA%20Y%20PRUEBAS.sql) | Ejecutar una vez para cargar los datos de demostración. El archivo incluye pruebas que provocan rechazos controlados. |
| 7 | [Permisos_API.sql](database/API/Permisos_API.sql) | La verificación de `app_user` debe mostrar 95 de 95 procedimientos CRUD, cinco permisos adicionales en `1` y las tres escrituras directas en `0`. |
| 8 | [Permisos_Auth.sql](database/API/Permisos_Auth.sql) | Los ocho procedimientos de autenticación deben mostrar `1` y `PuedeLeerContrasena` debe mostrar `0`. |
| 9 | [01_Indices.sql](database/Optimizaciones/01_Indices.sql) | La consulta final debe listar los ocho índices de optimización. |

> **Para medir el rendimiento**, conservar una copia de laboratorio al terminar el paso 8, antes de crear los índices. La carga masiva es opcional y se reserva para la [prueba de rendimiento](#cómo-repetir-la-medición).

### Verificación en SSMS

Ejecutar esta consulta con la cuenta de instalación.

```sql
USE VidaUniversitariaDB;
GO
SELECT type AS Tipo, COUNT(*) AS Cantidad
FROM sys.objects
WHERE schema_id = SCHEMA_ID('VidaU')
  AND type IN ('U', 'P', 'FN', 'IF', 'TF', 'TR')
GROUP BY type
ORDER BY type;
GO
```

Se esperan 19 tablas (`U`), 109 procedimientos (`P`), dos funciones escalares (`FN`), una función de tabla en línea (`IF`) y dos triggers (`TR`).

Con una cuenta que pueda ejecutar `EXECUTE AS USER`, [Verificacion_Permisos.sql](database/API/Verificacion_Permisos.sql) comprueba la denegación de escritura directa y los permisos de `app_admin`. En una base de pruebas, [Prueba_Registro_Rol.sql](database/API/Prueba_Registro_Rol.sql) verifica la asignación de `Estudiante` y el rechazo de un rol enviado por el cliente o un nombre vacío.

## Ejecución de la API

En Visual Studio, abrir [Vidauniversitaria.Api.slnx](database/API/Vidauniversitaria.Api/Vidauniversitaria.Api.slnx). Esta solución encuentra el proyecto mediante una ruta relativa. `NewRepo.slnx`, en la raíz, contiene una ruta ligada al equipo de origen.

### Configuración local

La API utiliza `ConnectionStrings:VidaU` para conectarse a SQL Server. El usuario técnico `app_user` es distinto de las cuentas que inician sesión en Swagger. Elegir uno de los dos métodos siguientes para guardar la configuración local. Usar `TrustServerCertificate=True` únicamente en desarrollo.

<details>
<summary>Opción 1 · Configurar los secretos desde PowerShell</summary>

Ejecutar desde la raíz del repositorio en PowerShell. El bloque solicita el servidor y la contraseña de `app_user`, y crea una clave de firma aleatoria. Ejecutarlo una sola vez por instalación. Volver a generar la clave invalida los tokens existentes.

```powershell
$proyecto = "database/API/Vidauniversitaria.Api/Vidauniversitaria.Api.csproj"
$servidor = Read-Host "Instancia de SQL Server, por ejemplo localhost\SQLEXPRESS"
$clave = Read-Host "Contraseña de app_user" -AsSecureString
$credencial = New-Object System.Management.Automation.PSCredential("app_user", $clave)
$conexion = New-Object System.Data.Common.DbConnectionStringBuilder
$conexion["Server"] = $servidor
$conexion["Database"] = "VidaUniversitariaDB"
$conexion["User ID"] = "app_user"
$conexion["Password"] = $credencial.GetNetworkCredential().Password
$conexion["Encrypt"] = "True"
$conexion["TrustServerCertificate"] = "True"

$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
$config = @{
    ConnectionStrings = @{ VidaU = $conexion.ConnectionString }
    Jwt = @{
        Key = [Convert]::ToBase64String($bytes)
        Issuer = "Vidauniversitaria.Api"
        Audience = "Vidauniversitaria.Cliente"
        ExpireHours = 8
    }
}
$config | ConvertTo-Json -Depth 3 | dotnet user-secrets set --project $proyecto
Remove-Variable config, conexion, clave, credencial, bytes
```

</details>

<details>
<summary>Opción 2 · Configurar los secretos desde Visual Studio</summary>

En Visual Studio, abrir **Administrar secretos de usuario** desde el menú contextual del proyecto. El proyecto ya tiene `UserSecretsId`. Sustituir los marcadores y utilizar una clave de firma aleatoria de al menos 32 caracteres. Para una instancia con nombre, escribir `localhost\\SQLEXPRESS` en JSON.

```json
{
  "ConnectionStrings": {
    "VidaU": "Server=<INSTANCIA>;Database=VidaUniversitariaDB;User ID=app_user;Password=<CLAVE_SQL>;Encrypt=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "<CLAVE_ALEATORIA_LOCAL>",
    "Issuer": "Vidauniversitaria.Api",
    "Audience": "Vidauniversitaria.Cliente",
    "ExpireHours": 8
  }
}
```

</details>

### Compilación e inicio

Ejecutar en PowerShell desde la raíz del repositorio.

```powershell
$proyecto = "database/API/Vidauniversitaria.Api/Vidauniversitaria.Api.csproj"
dotnet restore $proyecto
dotnet build $proyecto --no-restore
dotnet run --project $proyecto --launch-profile https
```

En el entorno `Development`, abrir [Swagger UI](https://localhost:7170/swagger/index.html?url=/openapi/v1.json) o consultar [OpenAPI](https://localhost:7170/openapi/v1.json). El [perfil de desarrollo](database/API/Vidauniversitaria.Api/Properties/launchSettings.json) también escucha en `http://localhost:5120`. Para usar los [ejemplos de autenticación](database/API/Vidauniversitaria.Api/Vidauniversitaria.Api.Auth.http) por HTTPS, ajustar `@host` a `https://localhost:7170`.

### Demostración en Swagger

La [semilla](database/Pruebas/DATOS%20SEMILLA%20Y%20PRUEBAS.sql) crea dos cuentas. Buscar cada correo en el archivo para identificar su contraseña inicial. El rol `Coordinador` se crea sin una cuenta de ejemplo.

| Cuenta de demostración | Rol | Prueba sugerida |
|---|---|---|
| `kendall.quesada@vidau.example` | Estudiante | Consultar el perfil, la matrícula y las reseñas propias. |
| `admin@vidau.example` | Administrador | Gestionar cursos, moderar reseñas y consultar reportes. |

1. Sin autorización, ejecutar `GET /api/resennias/publicas` y `GET /api/cursos`. Se esperan `200` y `401`, respectivamente.
2. En `POST /api/auth/login`, seleccionar **Try it out**, completar el cuerpo de la solicitud y pulsar **Execute**.

```json
{
  "correo": "kendall.quesada@vidau.example",
  "contrasena": "<CONTRASEÑA_DE_LA_CUENTA>"
}
```

3. Copiar únicamente el valor del campo `token` de la respuesta `200`. En **Authorize**, pegarlo sin comillas y sin el prefijo `Bearer`. Confirmar con **Authorize** y cerrar el cuadro.
4. Ejecutar `GET /api/auth/perfil`, `GET /api/matriculas` y `GET /api/cursos`. Las tres consultas deben devolver `200`. El mismo estudiante recibe `403` en `GET /api/usuarios`.
5. En **Authorize → Logout**, retirar el token. Repetir el inicio de sesión con el administrador y pegar el nuevo token. Ahora `GET /api/usuarios` debe devolver `200`. Para probar el [CRUD de cursos](#ejemplo-de-crud-de-cursos), mantener esta sesión activa.
6. Al finalizar, ejecutar `POST /api/auth/logout` para registrar el cierre en bitácora. Después, retirar el token de Swagger con **Authorize → Logout**.

### Ejemplo de CRUD de cursos

Con el token de administrador en la base de demostración, crear un curso temporal con `POST /api/cursos`.

```json
{
  "nombre": "Laboratorio de consultas SQL",
  "descripcion": "Práctica de índices y planes de ejecución",
  "creditos": 3
}
```

| Operación | Solicitud | Resultado esperado |
|---|---|---|
| Crear | `POST /api/cursos` con el JSON anterior | `201` y el `idCurso` generado |
| Consultar | `GET /api/cursos/{idCurso}` | `200` y los datos registrados |
| Actualizar | `PUT /api/cursos/{idCurso}` con el mismo JSON y `creditos` en `4` | `204`. Repetir el GET para confirmar los cuatro créditos. |
| Eliminar | `DELETE /api/cursos/{idCurso}` solo para el curso temporal | `204`. El GET posterior devuelve `404`. |

### Registro y publicación de una reseña

`POST /api/auth/registro` recibe `nombre`, `apellidos`, `correo` y `contrasena`. El correo debe ser único y la contraseña debe tener entre 8 y 100 caracteres. El servidor asigna el rol. No se envía `idRol`. Una respuesta `201` con `"idEstudiante": null` indica que se creó una cuenta sin perfil académico.

Para crear también el perfil, enviar los tres campos académicos juntos. Sustituir el identificador de carrera por uno existente y usar un carné disponible.

```json
{
  "nombre": "Laura",
  "apellidos": "Mora",
  "correo": "laura.demo@vidau.example",
  "contrasena": "EjemploLocal#2026",
  "carnet": "DEMO-2026-01",
  "idCarrera": 1,
  "annoIngreso": 2026
}
```

| Paso | Rol | Solicitud y comprobación |
|---:|---|---|
| 1 | Estudiante con perfil | Comparar `GET /api/lecciones` con `GET /api/resennias/mias`. Elegir una lección que todavía no tenga una reseña propia. |
| 2 | Estudiante | Enviar `idLeccion` y `esAnonima` a `POST /api/resennias/mias`. Guardar el `idResennia` recibido. La API toma el autor del perfil y asigna `EnRevision`. |
| 3 | Estudiante | Enviar `idResennia`, `calificacion` y `comentario` a `POST /api/evaluaciones`. El detalle público de la reseña sigue devolviendo `404`. |
| 4 | Administrador | Consultar `GET /api/resennias/{idResennia}`. En `PUT /api/resennias/{idResennia}`, conservar `idLeccion`, `idEstudiante` y `esAnonima` y cambiar `estado` a `Visible`. Si se omite `fechaResennia`, se conserva la fecha. |
| 5 | Público | Consultar `GET /api/resennias/publicas/{idResennia}` y `GET /api/evaluaciones/publicas?idResennia={idResennia}`. La reseña publicada y sus evaluaciones quedan disponibles. |
| 6 | Administrador | Revisar `GET /api/reportes/reputacion-profesores`. Asignar `Oculta` con el mismo PUT y comprobar el cambio en el reporte, el `404` del detalle público y la entrada en bitácora. |

## Control de acceso

### Usuarios de SQL Server

| Identidad | Permisos de los scripts |
|---|---|
| `app_admin` | Ejecuta procedimientos del esquema `VidaU`. Se deniega la escritura directa en tablas. |
| `app_user` | Ejecuta los 108 procedimientos usados por la API. Los scripts deniegan la escritura directa y no conceden lectura general. |
| `app_readonly` | Ejecuta los dos reportes. Se revoca la lectura general del esquema y se deniegan la lectura de `Usuario.Contrasena` y la escritura directa. |

La API utiliza la conexión `VidaU` para todos los roles. La cuenta de instalación se reserva para la administración de la base. Los procedimientos de cambio de rol y restablecimiento comprueban también la identidad del administrador.

### Roles y rutas HTTP

| Acceso | Operaciones principales |
|---|---|
| Público | Registro, inicio de sesión, lista y detalle de reseñas visibles y evaluaciones públicas. |
| Sesión válida | `GET /api/auth/perfil`, `GET /api/auth/historial?top=20`, `PUT /api/auth/contrasena`, `POST /api/auth/logout` y lectura de catálogos generales. |
| Estudiante con perfil | Matrículas propias, reseñas propias y evaluaciones vinculadas a esas reseñas. El alta personal de matrícula es `POST /api/matriculas/mia` y las modificaciones usan `/api/matriculas/mias/{idMatricula}`. |
| Coordinador y Administrador | Lectura de estudiantes y de sus relaciones con carreras. Reportes de suscripciones y reputación. |
| Administrador | Gestión de roles, usuarios y bitácoras, escritura de catálogos, moderación, cambio de rol y restablecimiento de contraseñas. |

Los reportes aceptan filtros opcionales. Si se omite el identificador, se consultan todas las universidades o todos los profesores.

| Solicitud | Información devuelta |
|---|---|
| `GET /api/reportes/suscripciones?idUniversidad={idUniversidad}` | Universidad, estado institucional y vigencia de la suscripción en la fecha de consulta. |
| `GET /api/reportes/reputacion-profesores?idProfesor={idProfesor}` | Profesor, cantidad de reseñas visibles, total de evaluaciones y promedio de calificaciones. |

### Autenticación y errores

Las operaciones administrativas `PUT /api/auth/usuarios/{idUsuario}/rol` y `PUT /api/auth/usuarios/{idUsuario}/contrasena` reciben en la ruta el identificador de la cuenta que se modifica. La identidad del administrador procede del JWT.

- Los JWT se firman con HS256 y duran hasta ocho horas. La API valida emisor, destinatario, firma y vigencia. Las operaciones personales toman la identidad del token.
- El cierre de sesión se registra en bitácora. El token conserva su validez hasta su vencimiento. Después de un cambio de rol, iniciar sesión de nuevo para obtener un token actualizado.
- Tras cinco fallos de inicio de sesión o de cambio de contraseña en una ventana de 15 minutos, el siguiente intento se bloquea mientras se mantenga el límite. Un inicio de sesión exitoso, un cambio de contraseña o un restablecimiento reinician el conteo.
- Los procedimientos almacenan las contraseñas con `HASHBYTES('SHA2_256', …)` sin sal individual. El [plan de mejora del almacenamiento](database/API/Plan_Hash_Contrasenas.md) describe una migración pendiente.

| HTTP | Interpretación |
|---|---|
| 200, 201, 204 | Consulta correcta, creación o ejecución sin cuerpo |
| 400 | Datos o referencias inválidos |
| 401 | Credenciales incorrectas o token ausente, vencido o inválido |
| 403 | Permiso insuficiente |
| 404 | Recurso inexistente o fuera del alcance de una consulta |
| 409 | Duplicado, relación dependiente o suscripción traslapada |
| 429 | Bloqueo temporal por intentos fallidos |
| 500 | Error interno o configuración incompleta |

## Pruebas funcionales

El [script de datos semilla y pruebas](database/Pruebas/DATOS%20SEMILLA%20Y%20PRUEBAS.sql) permite comprobar en SSMS las relaciones, las consultas y el rechazo de datos inválidos. En la API, la [demostración en Swagger](#demostración-en-swagger) permite repetir las comprobaciones de acceso por rol.

En las pruebas locales de escritura y moderación, los **110 códigos HTTP** coincidieron con los resultados esperados. El conteo incluye la preparación de los datos y su limpieza. Las respuestas `4xx` corresponden a los rechazos previstos en los casos de prueba.

| Grupo | Casos | Solicitudes | Respuestas 2xx | Rechazos esperados 4xx |
|---|---:|---:|---:|---:|
| Matrículas y propiedad de registros | 9 | 50 | 31 | 19 |
| Reseñas, evaluaciones y moderación | 21 | 60 | 47 | 13 |
| **Total** | **30** | **110** | **78** | **32** |

Se comprobó el acceso entre cuentas, la edición de registros propios, la publicación y el ocultamiento de reseñas, el efecto sobre los reportes y la auditoría. Las pruebas se realizaron sobre una instalación existente.

### Diagnóstico rápido

| Síntoma | Qué revisar |
|---|---|
| SQL Server exige `@idRol` en el registro público | Comprobar la instancia de `ConnectionStrings:VidaU` y actualizar [20_Autenticacion.sql](database/Procedimientos%20almacenados/20_Autenticacion.sql) en esa base. La versión actual resuelve el rol por nombre. |
| Error de permisos al ejecutar un procedimiento | Conectarse como instalador y comprobar las verificaciones de los pasos 7 y 8. |
| Swagger responde `401` tras el inicio de sesión | Verificar que **Authorize** contenga solo el valor del token y que siga vigente. |
| Un estudiante recibe `403` en una operación personal | Revisar `idEstudiante` en el perfil. Las operaciones académicas personales requieren un perfil vinculado. |
| `MSB3021` o `MSB3027` al compilar en Windows | Detener la instancia de la API que mantiene abierto el ejecutable y repetir la compilación. |

## Optimización de consultas

El [script de índices](database/Optimizaciones/01_Indices.sql) comprueba el nombre y la tabla antes de crear cada índice. Los ocho índices se distribuyen entre tres operaciones.

| Operación | Índices creados | Uso previsto |
|---|---|---|
| `VidaU.fn_Auth_IntentosFallidos` | `IX_Bitacora_Usuario_Accion_Fecha` | Localizar los eventos de una cuenta por acción y fecha para calcular intentos fallidos. |
| `VidaU.fn_Profesor_Reputacion` | `IX_Leccion_idProfesor`, `IX_Resennia_Visible_idLeccion`, `IX_Evaluacion_idResennia` | Buscar las lecciones del profesor, limitar las reseñas a las visibles y leer sus calificaciones. |
| `VidaU.sp_Auth_ObtenerPerfil` | `IX_Carrera_Estudiante_idEstudiante`, `IX_Sede_Carrera_idCarrera`, `IX_Sede_idUniversidad`, `IX_Suscripcion_Universidad_Estado` | Consultar las carreras y sedes del estudiante y determinar si la universidad tiene cobertura vigente. |

### Qué muestran los planes guardados

Los archivos [Plan_Antes.sqlplan](database/Optimizaciones/Plan_Antes.sqlplan) y [Plan_despues.sqlplan](database/Optimizaciones/Plan_despues.sqlplan) contienen planes reales de SQL Server. La tabla recoge el costo estimado de cada sentencia (`StatementSubTreeCost`) y el tiempo transcurrido (`ElapsedTime`) en milisegundos. El costo es una estimación del optimizador y se expresa en unidades distintas del tiempo.

| Sentencia medida | Costo «Antes» | Costo «Después» | Tiempo «Antes» | Tiempo «Después» |
|---|---:|---:|---:|---:|
| Intentos fallidos, SELECT que invoca la función | 0,000001257 | 0,000001257 | 22 ms | 8 ms |
| Reputación de todos los profesores | 0,0743028 | 2,4978 | 12 ms | 66 ms |
| Perfil, datos del usuario | 0,0131449 | 0,0131449 | 0 ms | 1 ms |
| Perfil, ubicaciones y suscripción | 0,0343699 | 0,0343699 | 3 ms | 0 ms |

**Alcance de la comparación.** El segundo plan muestra el uso del índice filtrado `IX_Resennia_Visible_idLeccion` y del índice `IX_Evaluacion_idResennia` en el reporte de reputación. Las dos ejecuciones tienen condiciones diferentes, por lo que estos tiempos no permiten calcular un porcentaje de mejora atribuible a los índices.

- Ambos planes identifican la base como `VidaUniversitariaDB`. El primero ya utiliza varios de los índices, entre ellos `IX_Leccion_idProfesor` y `IX_Bitacora_Usuario_Accion_Fecha`.
- Las cardinalidades que constan en los planes cambian de 1 a 60 000 reseñas, de 3 a 120 000 evaluaciones y de 10 a 300 000 registros de bitácora.
- El perfil corresponde al usuario 2 en el primer plan y al usuario 1 en el segundo. La consulta de ubicaciones pasa de una fila a ninguna.
- La medición de intentos fallidos usa 30 minutos. El inicio de sesión usa 15. El costo de la fila de intentos corresponde al SELECT exterior. El tiempo interno de la función registrado en `UdfElapsedTime` fue de 21 ms y 8 ms, respectivamente.

### Cómo repetir la medición

> **Usar una base de pruebas.** Los tres archivos SQL de [Optimizaciones](database/Optimizaciones) incluyen `USE VidaUniversitariaDB;`. Esa instrucción cambia la base activa de SSMS. Antes de ejecutar la carga masiva, preparar copias locales de los tres archivos y cambiar en cada una la instrucción a `USE VidaUniversitariaDB_Pruebas;`.

1. Restaurar como `VidaUniversitariaDB_Pruebas` la copia del paso 8 de la instalación. Comprobar en la copia que aún no existan los ocho índices y que las consultas usen esa base.
2. Ejecutar la copia de [01_Carga_Volumen.sql](database/Optimizaciones/01_Carga_Volumen.sql) una vez y revisar los conteos finales. El objetivo conjunto es de **519 999 filas** en cinco tablas.

   | Tabla | Usuario | Estudiante | Resennia | Evaluacion | Bitacora |
   |---|---:|---:|---:|---:|---:|
   | Filas objetivo | 20 000 | 19 999 | 60 000 | 120 000 | 300 000 |

3. En la copia de [02_Medicion.sql](database/Optimizaciones/02_Medicion.sql), fijar los mismos identificadores en ambas ejecuciones. Elegir un usuario con actividad para los intentos fallidos y un estudiante vinculado a una carrera y sede para el perfil. Activar **Incluir plan de ejecución real** con **Ctrl + M**.
4. Ejecutar la medición antes de crear los índices. Guardar los resultados, el plan y la pestaña **Mensajes**. El lote activa `STATISTICS IO` y `STATISTICS TIME`.
5. Ejecutar la copia de [01_Indices.sql](database/Optimizaciones/01_Indices.sql) y confirmar los ocho nombres. Repetir la medición con los mismos datos, parámetros y condiciones, sin volver a cargar el volumen.
6. Confirmar que ambas ejecuciones devuelvan los mismos resultados. Comparar por sentencia las lecturas lógicas, el tiempo de CPU, el tiempo transcurrido, los operadores y el costo estimado. Analizar por separado las dos consultas del perfil.

El [LEEME de optimización](database/Optimizaciones/LEEME.md) detalla el propósito de cada archivo y los volúmenes objetivo.

## Convenciones

- Objetos SQL en el esquema `VidaU`. Los procedimientos siguen `sp_<Entidad>_<Acción>` y la autenticación utiliza `sp_Auth_*`.
- Las restricciones emplean `PK_`, `FK_`, `UQ_`, `CK_` y `DF_`.
- Los nombres técnicos conservan la ortografía del código, por ejemplo `Resennia`, `Contrasena` y `AnnoIngreso`.
- Los identificadores de rutas compuestas mantienen el orden que muestra Swagger. Las respuestas JSON usan `camelCase`.
- Guardar la clave JWT y la conexión de desarrollo en los secretos de usuario. Evitar incluir tokens en los archivos de ejemplo.

## Avance del proyecto

| Etapa | Semana | Entrega técnica |
|---|---:|---|
| R1 | 3 | Diagramas, modelo relacional, esquema y usuarios de SQL Server. |
| R2 | 5 | Procedimientos almacenados y conexión de la API. |
| R3 | 8 | Operaciones CRUD, autenticación y transacciones. |
| R4 | 12 | Perfiles, matrículas, reseñas públicas, propiedad de registros, moderación y reportes. |
| Final | 15 | Scripts de carga y medición, ocho índices, dos planes de ejecución y guía de instalación y pruebas. |

La API compila con .NET 10. En la revisión de [`7c7b06f`](https://github.com/kenmendoza2712-ops/VidaUniversitaria/commit/7c7b06fc17484ecefffae22ac09fd6ddbd76bcbb), NuGet emitió la advertencia `NU1903` para `Microsoft.Bcl.Cryptography` 10.0.2. La actualización de esa dependencia está pendiente. [Aviso de seguridad de Microsoft](https://github.com/advisories/GHSA-jhxf-6qff-p2jg).

## Flujo de trabajo en equipo

Antes de iniciar una tarea, comprobar que la copia local esté limpia y sincronizar `master`.

```powershell
git status --short --branch
git switch master
git pull --ff-only origin master
```

Crear una rama para el cambio, revisar las diferencias y preparar solo los archivos correspondientes. Ejemplo para una actualización del README.

```powershell
git switch -c docs/actualizar-readme
git add -- README.md
git diff --cached --check
git diff --cached --stat
git commit -m "Actualiza la guía de instalación y pruebas"
git push -u origin docs/actualizar-readme
```

Abrir un pull request hacia `master` con el resumen y las verificaciones realizadas. Para cambios en los procedimientos, mantener sincronizados los archivos individuales y el consolidado. Si cambia el contrato SQL, revisar también los DTO, las llamadas de los servicios y los permisos de `app_user`.
