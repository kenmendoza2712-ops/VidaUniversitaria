USE VidaUniversitariaDB;
GO

/* ============================================================
   Verificación de permisos efectivos (sección 4 de la guía)
   - Ejecutar con una cuenta administradora, después de Control_Acceso.sql,
     20_Autenticacion.sql, Permisos_API.sql y Permisos_Auth.sql.
   - No modifica datos: las sentencias de la prueba 2 usan WHERE 1 = 0.
   ============================================================ */

/* PRUEBA 1: app_user NO puede modificar tablas directamente. ESPERADO: Error 229 en las tres */
EXECUTE AS USER = 'app_user';

BEGIN TRY
    INSERT INTO VidaU.Usuario (idRol, Nombre, Apellidos, Correo, Contrasena)
    SELECT 1, 'x', 'x', 'x@x.com', 0x00 WHERE 1 = 0;
    SELECT 'INSERT permitido (NO ESPERADO)' AS Prueba, 0 AS Error;
END TRY
BEGIN CATCH SELECT 'INSERT' AS Prueba, ERROR_NUMBER() AS Error; END CATCH;

BEGIN TRY
    UPDATE VidaU.Usuario SET Nombre = Nombre WHERE 1 = 0;
    SELECT 'UPDATE permitido (NO ESPERADO)' AS Prueba, 0 AS Error;
END TRY
BEGIN CATCH SELECT 'UPDATE' AS Prueba, ERROR_NUMBER() AS Error; END CATCH;

BEGIN TRY
    DELETE FROM VidaU.Usuario WHERE 1 = 0;
    SELECT 'DELETE permitido (NO ESPERADO)' AS Prueba, 0 AS Error;
END TRY
BEGIN CATCH SELECT 'DELETE' AS Prueba, ERROR_NUMBER() AS Error; END CATCH;

REVERT;
GO

/* PRUEBA 2: permisos efectivos de app_admin. ESPERADO: 1 en los ocho procedimientos */
EXECUTE AS USER = 'app_admin';

SELECT p.name AS Procedimiento,
       HAS_PERMS_BY_NAME('VidaU.' + p.name, 'OBJECT', 'EXECUTE') AS PuedeEjecutar
FROM (VALUES ('sp_Auth_RegistrarUsuario'), ('sp_Auth_Login'), ('sp_Auth_Logout'),
             ('sp_Auth_CambiarContrasena'), ('sp_Auth_ObtenerPerfil'),
             ('sp_Auth_ConsultarHistorial'), ('sp_Auth_CambiarRol'),
             ('sp_Auth_RestablecerContrasena')) AS p(name);

/* app_admin tampoco debe leer contraseñas. ESPERADO: 0 */
SELECT HAS_PERMS_BY_NAME('VidaU.Usuario', 'OBJECT', 'SELECT', 'Contrasena', 'COLUMN') AS AdminPuedeLeerContrasena;

REVERT;
GO
