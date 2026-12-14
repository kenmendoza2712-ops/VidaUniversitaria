# Optimizaciones - Vida Universitaria

Este paquete contiene los índices de optimización aplicados a la base de datos del proyecto (`VidaUniversitariaDB`), junto con los scripts de carga y medición utilizados para validar su rendimiento en un entorno aislado (`VidaUniversitariaDB_Pruebas`).

## Archivos incluidos
- `01_Indices.sql`: crea de forma idempotente los ocho índices propuestos para las consultas críticas (`fn_Auth_IntentosFallidos`, `fn_Profesor_Reputacion` y `sp_Auth_ObtenerPerfil`) en `VidaUniversitariaDB`.
- `01_Carga_Volumen.sql`: script idempotente de carga masiva controlado por transacción (`SET XACT_ABORT ON`) que genera datos sintéticos coherentes en el esquema `VidaU` para pruebas de volumen, respetando llaves primarias, foráneas, restricciones `UNIQUE` (correo, carné y `(idEstudiante, idLeccion)` en `Resennia`) y reglas `CHECK`. **Uso exclusivo en `VidaUniversitariaDB_Pruebas`.**
- `02_Medicion.sql`: ejecuta las consultas críticas existentes activando `STATISTICS IO` y `STATISTICS TIME`, y devuelve el conteo real de filas junto con la versión de SQL Server.

## 1. Aplicación en la base de datos original (`VidaUniversitariaDB`)
1. Abrir `01_Indices.sql` en SQL Server Management Studio (SSMS).
2. Verificar que el contexto apunte a `VidaUniversitariaDB` (`USE VidaUniversitariaDB;`).
3. Ejecutar el script y confirmar que los ocho índices aparezcan en la consulta de verificación final.
4. **Importante:** No ejecutar `01_Carga_Volumen.sql` sobre `VidaUniversitariaDB`.

## 2. Reproducción de pruebas de rendimiento (`VidaUniversitariaDB_Pruebas`)
Si se desea reproducir la comparativa de rendimiento con alto volumen de datos:

| Tabla (`VidaU`) | Registros objetivo | Detalle de integridad |
| :--- | :---: | :--- |
| `Usuario` | 20,000 | Correos únicos y contraseñas hasheadas con `SHA2_256`. |
| `Estudiante` | 19,999 | Relación 1:1 con `Usuario` (reservando el usuario administrador semilla) y carnés únicos (`VU-xxxxxxx`). |
| `Resennia` | 60,000 | Pares únicos `(idEstudiante, idLeccion)` y estados válidos (`Visible`, `EnRevision`, `Oculta`). |
| `Evaluacion` | 120,000 | Asociadas a `Resennia` existente con calificaciones válidas entre `1` y `5`. |
| `Bitacora` | 300,000 | Asociadas a `Usuario` existente con acciones, tablas afectadas y marcas de tiempo coherentes. |
| **Total** | **519,999** | **Carga relacional completa sin registros huérfanos.** |

### Pasos de medición en entorno aislado
1. **Crear entorno aislado:** Realizar un respaldo completo (`.bak`) de `VidaUniversitariaDB` y restaurarlo como `VidaUniversitariaDB_Pruebas`.
2. **Poblar volumen de prueba:** Ejecutar `01_Carga_Volumen.sql` sobre `VidaUniversitariaDB_Pruebas` y verificar el conteo final (`519,999` filas).
3. **Medición línea base (antes de índices):** Ejecutar `02_Medicion.sql` en `VidaUniversitariaDB_Pruebas` con el plan de ejecución real activo (`Ctrl + M`) y guardar planes y estadísticas de mensajes.
4. **Aplicar índices en pruebas:** Ejecutar `01_Indices.sql` sobre `VidaUniversitariaDB_Pruebas`.
5. **Medición post-optimización:** Volver a ejecutar `02_Medicion.sql` con `Ctrl + M` activo y comparar lecturas lógicas (*logical reads*), CPU, tiempo transcurrido (*elapsed time*) y operadores del plan.

## Importante
- **Sin datos inventados:** Todas las métricas documentadas en el manual técnico deben corresponder exclusivamente a los valores reales arrojados por SSMS sobre `VidaUniversitariaDB_Pruebas`.
- **Compatibilidad de esquema:** Los nombres de tablas, columnas y restricciones corresponden al esquema real `VidaU` (`Resennia`, `Evaluacion`, `Bitacora`, etc.).