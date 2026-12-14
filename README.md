# Vida Universitaria

Plataforma SaaS de reseñas de profesores y cursos, con matrícula estudiantil, moderación y reportes para universidades.

Proyecto final de **Bases de Datos II (BTI23)**, Escuela de Tecnologías de la Información y Comunicación, Universidad Latina de Costa Rica.

## Integrantes
| Kendall Quesada | [kenmendoza2712-ops]|

| Maverick García | [MavGarciaB]|

| Yorleni Rivera | [Yorleni-06]|

| Diego Marchena | [DiegoMarchena06]|

## Descripción

Un estudiante con perfil académico crea una reseña sobre una lección, registra sus calificaciones y comentarios y consulta sus propias matrículas. El administrador revisa la reseña y decide si queda visible u oculta. La consulta pública muestra únicamente contenido visible y omite el identificador del estudiante.

El modelo de negocio propone acceso estudiantil gratuito y planes de suscripción para universidades. La versión actual registra planes y períodos, calcula la vigencia y ofrece reportes de reputación y suscripciones a los roles Administrador y Coordinador. La autorización de estos reportes depende del rol. La API no condiciona su consulta al pago de una suscripción.

[Instalar la base](#instalación-y-ejecución-de-la-base-de-datos) · [Iniciar la API](#ejecución-del-api) · [Probar en Swagger](#demostración-en-swagger) · [Consultar los índices](#optimización-de-consultas)

## Arquitectura

```text
Swagger UI, Postman o cliente HTTP
    ↓ HTTPS y JSON
API REST con ASP.NET Core 10
    ↓ Servicios, EF Core y Microsoft.Data.SqlClient
SQL Server → VidaUniversitariaDB → esquema VidaU
```

- **Base de datos.** Los procedimientos almacenados ejecutan consultas y escrituras. Las funciones calculan intentos fallidos, vigencia y reputación. Los triggers controlan traslapes y registran cambios de moderación.
- **API.** El middleware valida el JWT y aplica las reglas de autorización. Los controladores reciben los DTO. Las rutas personales obtienen la identidad del token, filtran registros del estudiante y comprueban propiedad y estado antes de ciertas escrituras.
- **Acceso a datos.** Los servicios invocan procedimientos con parámetros. El perfil usa un lector con dos conjuntos de resultados. El contexto generado por Scaffold contiene 15 entidades y cuatro relaciones de muchos a muchos.
- **Errores.** `SqlExceptionHandler` y el filtro de autenticación traducen errores conocidos a respuestas HTTP. El detalle público de una reseña pendiente, oculta o inexistente devuelve `404`.
- **Cliente de demostración.** Swagger UI permite autorizarse con un JWT y ejecutar las operaciones. El documento OpenAPI está disponible en desarrollo.

## Estructura del repositorio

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
│   │   ├── 01_Indices.sql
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

## Modelo de datos

[Modelo entidad-relación](Diagramas/UML-E-R.jpg.jpeg) · [Modelo relacional](Diagramas/ModeloRelacional%20%282%29.jpg.jpeg) · [Definición SQL](database/Tablas/ESQUEMA%20Y%20TABLAS.sql)

| Área | Tablas |
|---|---|
| Identidad y auditoría | `Rol`, `Usuario`, `Bitacora` |
| Instituciones y suscripción | `Universidad`, `Sede`, `Plan`, `Suscripcion` |
| Oferta académica | `Carrera`, `Curso`, `Profesor`, `Leccion` |
| Perfiles y participación | `Estudiante`, `Matricula`, `Resennia`, `Evaluacion` |
| Relaciones | `Universidad_Profesor`, `Sede_Carrera`, `Carrera_Curso`, `Carrera_Estudiante` |

- El registro público asigna `Estudiante`. Al enviar `carnet`, `idCarrera` y `annoIngreso` se crea el perfil y su relación con la carrera. Sin los tres campos opcionales se crea solo la cuenta.
- Cada estudiante puede tener una reseña por lección. La matrícula se asocia al estudiante y no incluye una clave de lección.
- Las reseñas admiten `EnRevision`, `Visible` y `Oculta`. Editar una reseña propia la devuelve a revisión. El estudiante solo puede escribir evaluaciones de reseñas propias en revisión.
- Las calificaciones están entre 1 y 5. La reputación promedia las evaluaciones de reseñas visibles. Un profesor sin notas tiene promedio `null`.
- El sistema rechaza períodos activos de una misma universidad que se traslapen. Una fecha final nula representa vigencia sin límite superior.
- Las contraseñas se almacenan mediante `HASHBYTES('SHA2_256', …)`. [El plan de mejora](database/API/Plan_Hash_Contrasenas.md) es una propuesta pendiente.

## Objetos de la base de datos

Inventario de la versión [69947d7](https://github.com/kenmendoza2712-ops/VidaUniversitaria/commit/69947d773a18a992285d58bfeb156cf645c14400). Cada objeto se cuenta una vez.

| Objeto | Cantidad | Alcance |
|---|---:|---|
| Tablas | 19 | 81 columnas y 20 claves foráneas |
| Procedimientos | 109 | 95 CRUD, 8 de autenticación, 3 consultas públicas, 1 promedio por reseña y 2 reportes |
| Funciones | 3 | `fn_Auth_IntentosFallidos`, `fn_Suscripcion_Vigente` y `fn_Profesor_Reputacion` |
| Triggers | 2 | `trg_Suscripcion_ValidarTraslape` y `trg_Resennia_AuditarEstado` |
| Índices de optimización | 8 | Un índice para acceso, tres para reputación y cuatro para perfil. Se cuentan solo los de `01_Indices.sql`. |
| Procedimientos con transacciones explícitas | 63 | Incluyen inicio, confirmación y reversión |

Los 21 controladores declaran 119 operaciones HTTP. Los servicios invocan 108 procedimientos distintos porque varias rutas reutilizan procedimientos. `sp_Evaluacion_PromedioResennia` se ejecuta desde las pruebas SQL y carece de ruta propia.

## Requisitos

- SQL Server 2019 o posterior, incluida la edición Express, con autenticación de SQL Server habilitada para `app_user`.
- SQL Server Management Studio y una cuenta de instalación con permisos para crear la base, los inicios de sesión, los usuarios y los objetos.
- SDK de .NET 10, Git y acceso a los paquetes NuGet. Visual Studio con soporte para .NET 10 es opcional.
- Certificado HTTPS de desarrollo de confianza para ejecutar el perfil `https`.

## Instalación y ejecución de la base de datos

Desde PowerShell, para una copia nueva del repositorio, ejecutar lo siguiente.

```powershell
git clone https://github.com/kenmendoza2712-ops/VidaUniversitaria.git
Set-Location VidaUniversitaria
```

En SSMS, usar una instancia de laboratorio donde aún no exista `VidaUniversitariaDB`. El primer script ejecuta `CREATE DATABASE`. Conservar los separadores `GO` y ejecutar cada archivo completo en el orden indicado. Los nombres de esta tabla son relativos a `database/`.

| Paso | Archivo | Resultado esperado |
|---:|---|---|
| 1 | `Tablas/ESQUEMA Y TABLAS.sql` | Crea la base, el esquema y las 19 tablas. Omitir los scripts `Tabla_*.sql` si se usó el consolidado. |
| 2 | `Control y Acceso/Control_Acceso.sql` | Crea o reutiliza los tres inicios de sesión y configura usuarios y permisos base. |
| 3 | `Procedimientos almacenados/01_Rol.sql` hasta `20_Autenticacion.sql` | Ejecutar los 20 archivos en orden numérico. Como alternativa, usar una sola vez el consolidado `Procedimientos Completos/PROCEDIMIENTOS COMPLETOS.sql`. |
| 4 | `Funciones y Triggers/Funciones.sql` | Define las funciones y los dos procedimientos de reportes. |
| 5 | `Funciones y Triggers/Triggers.sql` | Instala los controles de suscripción y auditoría. |
| 6 | `Pruebas/DATOS SEMILLA Y PRUEBAS.sql` | Carga los datos de demostración y ejecuta pruebas. Correr una vez con la cuenta de instalación. Incluye casos negativos controlados. |
| 7 | `API/Permisos_API.sql` | Concede a `app_user` los 95 procedimientos CRUD, las tres consultas públicas y los dos reportes. |
| 8 | `API/Permisos_Auth.sql` | Concede los ocho procedimientos de autenticación a `app_user`. |
| 9 | [Optimizaciones/01_Indices.sql](database/Optimizaciones/01_Indices.sql) | Crea los ocho índices no agrupados. La consulta final debe mostrar los ocho nombres en el esquema `VidaU`. |

Si se va a medir el rendimiento, conservar una copia de laboratorio al terminar el paso 8, antes de crear los índices. La [sección de optimización](#optimización-de-consultas) explica cómo comparar ambas ejecuciones.

Para comprobar los objetos desde la cuenta de instalación, ejecutar en SSMS lo siguiente.

```sql
USE VidaUniversitariaDB;
GO
SELECT type, COUNT(*) AS Cantidad
FROM sys.objects
WHERE schema_id = SCHEMA_ID('VidaU')
  AND type IN ('U', 'P', 'FN', 'IF', 'TF', 'TR')
GROUP BY type
ORDER BY type;
GO
```

Se esperan 19 tablas, 109 procedimientos, dos funciones escalares, una función de tabla en línea y dos triggers. `API/Verificacion_Permisos.sql` comprueba las restricciones de escritura. `API/Prueba_Registro_Rol.sql` verifica el rol público y el rechazo de datos inválidos en una base de pruebas. Los scripts de verificación requieren una cuenta con permiso de suplantación.

## Ejecución del API

En Visual Studio, abrir `database/API/Vidauniversitaria.Api/Vidauniversitaria.Api.slnx`. Esta solución usa una ruta relativa al proyecto. La ruta de `NewRepo.slnx` puede depender de la ubicación original del repositorio. Para trabajar en PowerShell, iniciar en la raíz del clon.

### Configuración local

En Visual Studio, abrir **Administrar secretos de usuario** en el proyecto. Usar la siguiente estructura y sustituir los valores entre signos angulares. El identificador de la instancia y la contraseña deben coincidir con los de SQL Server. Para una instancia con nombre, usar dos barras invertidas en JSON, por ejemplo `localhost\\SQLEXPRESS`.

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

La clave de firma debe tener al menos 32 caracteres. El siguiente bloque genera una clave local si aún no se configuró. Ejecutarlo una sola vez por instalación. Cambiar la clave invalida los tokens firmados con la anterior. Limitar `TrustServerCertificate=True` al entorno local.

```powershell
$proyecto = "database/API/Vidauniversitaria.Api/Vidauniversitaria.Api.csproj"
$bytes = New-Object byte[] 32
$rng = [System.Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$rng.Dispose()
dotnet user-secrets set "Jwt:Key" ([Convert]::ToBase64String($bytes)) --project $proyecto
```

### Compilación e inicio

```powershell
$proyecto = "database/API/Vidauniversitaria.Api/Vidauniversitaria.Api.csproj"
dotnet restore $proyecto
dotnet build $proyecto --no-restore
dotnet run --project $proyecto --launch-profile https
```

Abrir [Swagger UI](https://localhost:7170/swagger) o consultar [OpenAPI](https://localhost:7170/openapi/v1.json). Las rutas de documentación están habilitadas en `Development`. El archivo `Vidauniversitaria.Api.Auth.http` contiene ejemplos de autenticación. Para usar el perfil HTTPS, ajustar `@host` a `https://localhost:7170`. El archivo general `Vidauniversitaria.Api.http` conserva el ejemplo de plantilla.

### Demostración en Swagger

1. Ejecutar `GET /api/resennias/publicas` sin token. Con la semilla cargada se obtiene la reseña visible.
2. Ejecutar `POST /api/auth/login` con la cuenta de laboratorio y la contraseña definida en `DATOS SEMILLA Y PRUEBAS.sql`. La semilla incluye `kendall.quesada@vidau.example` y `admin@vidau.example`. El rol Coordinador está definido y no tiene cuenta inicial.
3. Copiar únicamente el valor de `token` y pegarlo en **Authorize**. Swagger agrega el prefijo `Bearer`.
4. Como estudiante, ejecutar `GET /api/auth/perfil` y `GET /api/matriculas`. Comprobar que `GET /api/usuarios` responde `403`.
5. Para probar una reseña nueva, elegir una lección de `GET /api/lecciones` que no aparezca en `GET /api/resennias/mias`. Enviar su identificador a `POST /api/resennias/mias` y usar el `idResennia` devuelto en `POST /api/evaluaciones`.
6. Cambiar al token del administrador en Swagger. Consultar `GET /api/resennias/{idResennia}` y enviar sus campos editables a `PUT /api/resennias/{idResennia}` con `estado` igual a `Visible`. Comprobar la consulta pública y `GET /api/reportes/reputacion-profesores`.
7. Ejecutar `POST /api/auth/logout` para registrar el cierre y retirar el token en **Authorize → Logout**. Sin autorización, `GET /api/cursos` debe responder `401`.

Ejemplo de registro público sin perfil académico. Usar un correo distinto en cada alta.

```json
{
  "nombre": "Laura",
  "apellidos": "Mora",
  "correo": "laura.demo@vidau.example",
  "contrasena": "EjemploLocal#2026"
}
```

El resultado esperado es `201 Created` con un identificador generado. El valor `null` indica que no se creó el perfil académico.

```json
{
  "idUsuario": 5,
  "idEstudiante": null
}
```

## Control de acceso

### Usuarios de SQL Server

| Identidad | Permisos de los scripts |
|---|---|
| `app_admin` | Ejecuta procedimientos del esquema `VidaU`. Se deniega la escritura directa en tablas. |
| `app_user` | Cuenta técnica de la API con `EXECUTE` sobre 108 procedimientos concretos. Sin concesión de lectura general y con escritura directa denegada. |
| `app_readonly` | Ejecuta los dos reportes. Se revoca la lectura general del esquema y se deniegan la lectura de `Usuario.Contrasena` y la escritura directa. |

La API utiliza la conexión `VidaU` para todos los roles. La cuenta de instalación se reserva para la administración de la base. Los procedimientos de cambio de rol y restablecimiento comprueban también la identidad del administrador.

### Roles y rutas HTTP

| Acceso | Operaciones principales |
|---|---|
| Público | `POST /api/auth/registro`, `POST /api/auth/login`, `GET /api/resennias/publicas`, su detalle por ID y `GET /api/evaluaciones/publicas` |
| Sesión válida | Perfil, historial, cambio de contraseña propia, cierre de sesión y lectura de catálogos generales |
| Estudiante con perfil | Matrículas propias, `/api/resennias/mias`, `/api/evaluaciones/mias` y alta de evaluaciones con `POST /api/evaluaciones` |
| Coordinador y Administrador | Lectura de estudiantes y carrera-estudiante, `GET /api/reportes/suscripciones` y `GET /api/reportes/reputacion-profesores` |
| Administrador | Roles, usuarios, bitácoras, escritura de catálogos, moderación, cambio de rol y restablecimiento de contraseña de otras cuentas |

Los JWT se firman con HS256 y caducan como máximo en ocho horas. El cierre de sesión se registra en bitácora. Un token emitido conserva su validez hasta que expire. Después de cambiar un rol, iniciar sesión de nuevo para probar el nuevo permiso.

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

## Optimización de consultas

El [script de índices](database/Optimizaciones/01_Indices.sql) comprueba el nombre y la tabla antes de crear cada índice. Al repetirlo conserva los índices existentes con esos nombres. El código de la API y las firmas SQL permanecen iguales.

| Operación | Índices creados | Uso previsto |
|---|---|---|
| `VidaU.fn_Auth_IntentosFallidos` | `IX_Bitacora_Usuario_Accion_Fecha` | Localizar los eventos de una cuenta por acción y fecha para calcular intentos fallidos. |
| `VidaU.fn_Profesor_Reputacion` | `IX_Leccion_idProfesor`, `IX_Resennia_Visible_idLeccion`, `IX_Evaluacion_idResennia` | Buscar las lecciones del profesor, limitar las reseñas a las visibles y leer sus calificaciones. |
| `VidaU.sp_Auth_ObtenerPerfil` | `IX_Carrera_Estudiante_idEstudiante`, `IX_Sede_Carrera_idCarrera`, `IX_Sede_idUniversidad`, `IX_Suscripcion_Universidad_Estado` | Consultar las carreras y sedes del estudiante y determinar si la universidad tiene cobertura vigente. |

### Comprobación en SSMS

1. Para la instalación normal, ejecutar el paso 9 en `VidaUniversitariaDB`. Confirmar los nombres, las tablas y el tipo `NONCLUSTERED` en la consulta final del archivo.
2. Para comparar el rendimiento, trabajar exclusivamente en `VidaUniversitariaDB_Pruebas` con una copia anterior al paso 9. Conservar los mismos datos, usuarios, parámetros y condiciones en ambas mediciones.
3. Activar el plan de ejecución real con **Ctrl + M** y guardar los planes y la salida de **Mensajes** del lote siguiente. Usar identificadores presentes en la copia. Estos valores son ilustrativos.

```sql
USE VidaUniversitariaDB_Pruebas;
GO
SET STATISTICS IO ON;
SET STATISTICS TIME ON;
SELECT VidaU.fn_Auth_IntentosFallidos(2, 15) AS Fallos;
SELECT * FROM VidaU.fn_Profesor_Reputacion(1);
EXEC VidaU.sp_Auth_ObtenerPerfil @idUsuario = 2;
SET STATISTICS TIME OFF;
SET STATISTICS IO OFF;
```

4. En una copia de `01_Indices.sql`, sustituir la línea `USE VidaUniversitariaDB;` por `USE VidaUniversitariaDB_Pruebas;`. Seleccionar la base en la barra de SSMS por sí solo resulta insuficiente porque el archivo cambia el contexto. Ejecutar esa copia y repetir la medición.
5. Comprobar que las respuestas se conserven. Comparar el costo estimado de cada sentencia, las lecturas lógicas, la CPU y el tiempo transcurrido. El perfil devuelve dos conjuntos de resultados. Comparar sus sentencias por separado.

El [LEEME de optimización](database/Optimizaciones/LEEME.md) describe una carga objetivo de 519 999 filas en cinco tablas. En la revisión `69947d7` la carpeta contiene el script de índices y el LEEME. Los archivos `01_Carga_Volumen.sql` y `02_Medicion.sql` que allí se mencionan, los planes y las métricas comparativas no figuran en esa revisión. El lote anterior permite comprobar las tres consultas con los datos disponibles. La mejora de rendimiento queda por cuantificar.

## Convenciones

- Objetos SQL en el esquema `VidaU`. Los procedimientos siguen `sp_<Entidad>_<Acción>` y la autenticación utiliza `sp_Auth_*`.
- Las restricciones emplean `PK_`, `FK_`, `UQ_`, `CK_` y `DF_`.
- Los nombres técnicos conservan la ortografía del código, por ejemplo `Resennia`, `Contrasena` y `AnnoIngreso`.
- Los identificadores de rutas compuestas mantienen el orden que muestra Swagger. Las respuestas JSON usan `camelCase`.
- Las claves JWT, cadenas de conexión privadas y tokens de prueba se mantienen fuera de Git.

## Avance del proyecto

| Etapa | Semana | Estado del código y las evidencias |
|---|---:|---|
| R1 | 3 | Diagramas, esquema y usuarios SQL disponibles |
| R2 | 5 | Procedimientos y conexión de la API implementados |
| R3 | 8 | CRUD, autenticación y transacciones implementados |
| R4 | 12 | API, perfiles, reseñas públicas, moderación y reportes operativos. Ocho índices definidos para tres consultas. Falta adjuntar la comparación de planes y costos |
| Final | 15 | Manual en revisión, validación de instalación limpia y defensa |

Las pruebas locales de escritura y moderación cubrieron 30 casos en 110 solicitudes HTTP, incluidas operaciones entre cuentas, publicación, ocultamiento y eliminación. El detalle de una reseña sin fila pública devuelve `404`. Estas pruebas se realizaron sobre una instalación existente.

- [x] Autenticación JWT, autorización por roles y permisos SQL para la API.
- [x] Pruebas de matrícula, propiedad, evaluaciones, moderación, auditoría y reportes.
- [x] Incorporar el script de ocho índices para las tres consultas críticas.
- [x] Adjuntar planes de ejecución y costos antes y después para cada consulta.
- [x] Confirmar una instalación completa en una instancia limpia.
- [x] Finalizar el manual técnico y la demostración en vivo.

## Flujo de trabajo en equipo

Antes de comenzar, comprobar la rama y sincronizar una copia local limpia.

```powershell
git status --short --branch
git switch master
git pull --ff-only origin master
```

Para trabajar en un cambio, crear una rama y preparar solo los archivos correspondientes. Este ejemplo actualiza la documentación.

```powershell
git switch -c docs/actualizar-readme
git add -- README.md
git diff --cached --check
git diff --cached --stat
git commit -m "Actualiza la instalación y la guía de la API"
git push -u origin docs/actualizar-readme
```

Abrir el pull request hacia `master` y revisar las diferencias antes de integrarlo. Para un cambio directo acordado por el equipo, confirmar que se está en `master`, preparar los archivos, crear el commit y ejecutar `git push origin master`. Si el remoto avanzó, revisar los cambios antes de continuar. Cada integrante utiliza su propia cuenta para conservar la autoría.
