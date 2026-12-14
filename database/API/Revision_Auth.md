# Revisión de los procedimientos sp_Auth_*

Revisión de `20_Autenticacion.sql`. Probado en SSMS: permisos de app_user (6 permitidos, 2 denegados), sin lectura de contraseñas y confirmado que el registro acepta el rol Administrador.

## Qué cumple

| Procedimiento | Validaciones | Resultado | Contraseñas |
|---|---|---|---|
| RegistrarUsuario | Correo, mínimo 8, rol, duplicados, datos de estudiante | idUsuario, idEstudiante | Guarda hash |
| Login | Credenciales y bloqueo (5 fallos / 15 min) | Datos del usuario y rol | No devuelve el hash |
| Logout | Usuario existe | Solo bitácora | No aplica |
| CambiarContrasena | Actual correcta, mínimo 8, distinta, bloqueo | Sin filas | Guarda hash |
| RestablecerContrasena | Rol administrador, mínimo 8, usuario existe | Sin filas | Guarda hash |
| CambiarRol | Rol administrador, usuario y rol existen | Sin filas | No aplica |
| ObtenerPerfil | Usuario existe | Dos conjuntos de resultados | No devuelve el hash |
| ConsultarHistorial | Usuario existe, @Top por defecto 20 | Eventos recientes | No aplica |

## Pendientes

| Prioridad | Hallazgo | Propuesta |
|---|---|---|
| Alta | RegistrarUsuario acepta cualquier @idRol: alguien podría registrarse como Administrador | **Corregido** en la rama feature/registro-rol-publico: el procedimiento ya no recibe el rol y asigna siempre Estudiante. Prueba: `database/API/Prueba_Registro_Rol.sql` |
| Alta | Los procedimientos confían en @idUsuario e @idUsuarioAdmin | La API debe tomarlos del token (JWT pendiente), nunca del cuerpo ni de la URL |
| Media | SHA2_256 sin sal | Usar un hash lento con sal desde la API; requiere cambiar procedimientos y datos |
| Baja | Más de 100 caracteres en la contraseña se truncan sin error | Limitar la longitud en los DTO |
| Baja | RegistrarUsuario no rechaza nombre o apellidos vacíos | Validar en el DTO o en el procedimiento |

## Permisos

Ver `Permisos_Auth.sql`: seis procedimientos para app_user. app_admin ya tiene EXECUTE
sobre todo el esquema desde `Control_Acceso.sql` (permiso previo, no se modificó).

Nota: el README dice que app_readonly tiene SELECT sobre el esquema, pero
`Control_Acceso.sql` ejecuta REVOKE, no GRANT.

## Cambios de la rama feature/registro-rol-publico

- `sp_Auth_RegistrarUsuario` quitó el parámetro `@idRol` y busca el rol `Estudiante` por nombre. Los administradores se crean con `sp_Auth_CambiarRol`.
- Se actualizaron `20_Autenticacion.sql`, `PROCEDIMIENTOS COMPLETOS.sql` y `DATOS SEMILLA Y PRUEBAS.sql` (el primer administrador de la semilla se asciende con un `UPDATE`).
- Sin cambios: identidad autenticada (depende de R4/JWT), algoritmo de contraseñas y validaciones de longitud.
- Estado: probado en SSMS el 12 de diciembre de 2026 a las 16:20. El registro sin rol quedó como Estudiante, enviar @idRol da el error 8145 y no quedaron datos de prueba.

## Cambios posteriores (misma rama)

- `sp_Auth_RegistrarUsuario` rechaza nombre o apellidos nulos, vacíos o solo espacios (error 50037). Prueba 3 de `Prueba_Registro_Rol.sql`.
- `Verificacion_Permisos.sql`: `app_user` no puede insertar, actualizar ni borrar en tablas, y se revisan los permisos de `app_admin`.
- `Plan_Hash_Contrasenas.md`: propuesta del cambio de hash; falta decisión del equipo.
- Pendiente de otros: identidad desde JWT (R4) y validación de longitud máxima de contraseña en los DTO.
- Estado: probado en SSMS el 12 de diciembre de 2026. El nombre vacío se rechaza con el error 50037, app_user recibe 229 al modificar tablas y app_admin no puede leer contraseñas.

Nota: "La API se conecta con autenticación de Windows, no como `app_user`"