/*
    VIDA UNIVERSITARIA - MEDICION DE CONSULTAS
    Ejecutar este archivo DOS VECES:
      A) antes de ejecutar 01_Indices.sql
      B) despues de ejecutar 01_Indices.sql

    Activar el plan de ejecucion REAL en SSMS con Ctrl+M antes de ejecutar.
    Guardar las salidas de Messages y las capturas de los planes de ejecucion.
    No se incluyen cifras inventadas: los tiempos y lecturas dependen del equipo,
    la version de SQL Server y la cantidad real de datos.
*/

USE VidaUniversitariaDB;
GO

SET NOCOUNT ON;
SET STATISTICS IO ON;
SET STATISTICS TIME ON;
GO

/* CONSULTA 1: funcion utilizada en autenticacion.
   Sustituir @idUsuario por un idUsuario existente que tenga actividad en Bitacora. */
DECLARE @idUsuario INT =
(
    SELECT TOP (1) idUsuario
    FROM VidaU.Bitacora
    GROUP BY idUsuario
    ORDER BY COUNT(*) DESC
);

PRINT 'OPTIMIZACION 1 - INTENTOS FALLIDOS / BITACORA';
SELECT @idUsuario AS UsuarioEvaluado,
       VidaU.fn_Auth_IntentosFallidos(@idUsuario, 30) AS IntentosFallidos;
GO

/* CONSULTA 2: reputacion de profesores.
   Ejecuta el procedimiento real definido en Funciones.sql. */
PRINT 'OPTIMIZACION 2 - REPUTACION DE PROFESORES';
EXEC VidaU.sp_Profesor_ConsultarReputacion;
GO

/* CONSULTA 3: perfil del usuario.
   Se selecciona un usuario que tenga perfil de estudiante.
   El procedimiento devuelve dos conjuntos de resultados. */
DECLARE @idUsuarioPerfil INT =
(
    SELECT TOP (1) u.idUsuario
    FROM VidaU.Usuario AS u
    INNER JOIN VidaU.Estudiante AS e
        ON e.idUsuario = u.idUsuario
    ORDER BY u.idUsuario
);

PRINT 'OPTIMIZACION 3 - PERFIL DEL USUARIO';
IF @idUsuarioPerfil IS NOT NULL
    EXEC VidaU.sp_Auth_ObtenerPerfil @idUsuario = @idUsuarioPerfil;
ELSE
    PRINT 'No hay usuarios con perfil de estudiante. Cargue datos semilla antes de medir.';
GO

SET STATISTICS IO OFF;
SET STATISTICS TIME OFF;
GO

/* CONTEO REAL DE FILAS: copiar estos resultados al informe. */
SELECT 'Bitacora' AS Tabla, COUNT_BIG(*) AS TotalFilas FROM VidaU.Bitacora
UNION ALL SELECT 'Leccion', COUNT_BIG(*) FROM VidaU.Leccion
UNION ALL SELECT 'Resennia', COUNT_BIG(*) FROM VidaU.Resennia
UNION ALL SELECT 'Evaluacion', COUNT_BIG(*) FROM VidaU.Evaluacion
UNION ALL SELECT 'Carrera_Estudiante', COUNT_BIG(*) FROM VidaU.Carrera_Estudiante
UNION ALL SELECT 'Sede_Carrera', COUNT_BIG(*) FROM VidaU.Sede_Carrera
UNION ALL SELECT 'Suscripcion', COUNT_BIG(*) FROM VidaU.Suscripcion;
GO

/* Version del motor para documentar el entorno de pruebas. */
SELECT @@VERSION AS VersionSQLServer;
GO
