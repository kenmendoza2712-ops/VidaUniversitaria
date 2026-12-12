USE VidaUniversitariaDB;
GO

/* ============================================================
   Prueba: el registro público ya no permite elegir el rol
   - Antes de ejecutar: volver a ejecutar 20_Autenticacion.sql en la base local.
   - Ejecutar con una cuenta administradora. No deja datos: todo termina en ROLLBACK.
   ============================================================ */

/* PRUEBA 1 (POSITIVA): app_user registra una cuenta sin indicar rol -> debe quedar como Estudiante */
BEGIN TRANSACTION;

DECLARE @nuevo TABLE (idUsuario INT, idEstudiante INT);

EXECUTE AS USER = 'app_user';
INSERT INTO @nuevo
EXEC VidaU.sp_Auth_RegistrarUsuario
    @Nombre = 'Prueba', @Apellidos = 'Registro',
    @Correo = 'prueba.registro@prueba.com', @Contrasena = N'ClavePrueba123';
REVERT;

SELECT u.idUsuario, r.Nombre AS RolAsignado   -- ESPERADO: Estudiante
FROM VidaU.Usuario u
INNER JOIN VidaU.Rol r ON r.idRol = u.idRol
WHERE u.idUsuario = (SELECT idUsuario FROM @nuevo);

IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
GO

/* PRUEBA 2 (NEGATIVA): app_user intenta pasar @idRol -> el procedimiento ya no lo acepta */
EXECUTE AS USER = 'app_user';

BEGIN TRY
    EXEC VidaU.sp_Auth_RegistrarUsuario
        @idRol = 1, @Nombre = 'Prueba', @Apellidos = 'Admin',
        @Correo = 'prueba.admin@prueba.com', @Contrasena = N'ClavePrueba123';
    SELECT 'ERROR: el procedimiento aceptó @idRol' AS Resultado;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER() AS Error, ERROR_MESSAGE() AS Mensaje;  -- ESPERADO: 8145 (@idRol no es un parámetro)
END CATCH;

REVERT;
GO

/* PRUEBA 3 (NEGATIVA): nombre vacío o solo espacios -> debe rechazarse */
EXECUTE AS USER = 'app_user';

BEGIN TRY
    EXEC VidaU.sp_Auth_RegistrarUsuario
        @Nombre = '   ', @Apellidos = 'Temporal',
        @Correo = 'prueba.vacio@prueba.com', @Contrasena = N'ClavePrueba123';
    SELECT 'ERROR: aceptó un nombre vacío' AS Resultado;
END TRY
BEGIN CATCH
    SELECT ERROR_NUMBER() AS Error, ERROR_MESSAGE() AS Mensaje;  -- ESPERADO: 50037
END CATCH;

REVERT;
GO

/* PRUEBA 4: confirmar que no quedaron datos de prueba. ESPERADO: 0 */
SELECT COUNT(*) AS UsuariosDePrueba
FROM VidaU.Usuario
WHERE Correo IN ('prueba.registro@prueba.com', 'prueba.admin@prueba.com', 'prueba.vacio@prueba.com');
GO
