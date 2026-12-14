# Plan: almacenamiento de contraseñas (propuesta, sin implementar)

Estado actual: las ocho rutinas usan `HASHBYTES('SHA2_256', contraseña)` sin sal. SQL Server no trae un hash lento con sal (bcrypt, PBKDF2, Argon2), así que la decisión es dónde calcularlo.

## Opciones

| Opción | Cómo funciona | Ventajas | Desventajas |
|---|---|---|---|
| A. En la API (recomendada) | La API calcula y verifica el hash (BCrypt o PBKDF2 con sal y factor de trabajo). La base guarda el hash como texto | Hash realmente lento; la contraseña nunca llega a la base | Los procedimientos cambian de firma; hace falta un procedimiento que entregue el hash a la API para verificarlo |
| B. En la base | Sal única por usuario más SHA2_256 repetido muchas veces en T-SQL | No cambia la arquitectura | Lento y limitado; sigue siendo más débil que la opción A |

## Qué cubre cualquiera de las dos

| Elemento | Cambio |
|---|---|
| Tabla `Usuario` | Columna para el hash en formato propio (con sal y algoritmo) y, si aplica, un indicador de versión |
| Las ocho rutinas | Registro, login, cambio y restablecimiento deben usar el mismo formato; el bloqueo por intentos fallidos se conserva |
| Datos semilla | Recrear las cuentas de ejemplo con el formato nuevo |
| Cuentas existentes | Migrar al iniciar sesión (verificar con el formato viejo y guardar con el nuevo) o forzar restablecimiento |
| Permisos | Con la opción A, un procedimiento nuevo que devuelva el hash solo a la cuenta de la API; sin SELECT directo sobre la columna |

## Criterios de aceptación

- No se puede recuperar la contraseña original desde la base.
- Dos cuentas con la misma contraseña no guardan el mismo hash.
- Login, cambio y restablecimiento funcionan con el formato nuevo.
- Migración y datos semilla documentados.

## Decisión pendiente del equipo

Elegir opción (A o B) y si el cambio se hace ahora o en una etapa posterior. No se modificó ningún procedimiento.
