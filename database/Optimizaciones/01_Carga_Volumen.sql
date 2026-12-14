USE VidaUniversitariaDB;
GO

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- 0. Asegurar al menos 4 lecciones válidas (Cupo > 0) para cubrir 60,000 pares únicos (Estudiante, Leccion)
    DECLARE @IdCurso INT = (SELECT TOP 1 idCurso FROM VidaU.Curso ORDER BY idCurso);
    DECLARE @IdProfesor INT = (SELECT TOP 1 idProfesor FROM VidaU.Profesor ORDER BY idProfesor);

    IF (SELECT COUNT(*) FROM VidaU.Leccion) < 4 AND @IdCurso IS NOT NULL AND @IdProfesor IS NOT NULL
    BEGIN
        INSERT INTO VidaU.Leccion (idCurso, idProfesor, Horario, Aula, Cupo)
        SELECT TOP (4 - (SELECT COUNT(*) FROM VidaU.Leccion))
            @IdCurso,
            @IdProfesor,
            'Lun-Mie 08:00-10:00',
            'Aula 101',
            35
        FROM sys.all_objects;
    END;

    -- Tomar un rol existente (priorizando rol de estudiante si existe, o el primero disponible)
    DECLARE @IdRol INT = COALESCE(
        (SELECT TOP 1 idRol FROM VidaU.Rol WHERE Nombre LIKE '%Estud%' ORDER BY idRol),
        (SELECT TOP 1 idRol FROM VidaU.Rol ORDER BY idRol)
    );

    -- 1. Usuario -> Objetivo total: 20,000 filas
    DECLARE @ObjUsuario INT = 20000;
    DECLARE @ActualUsuario INT = (SELECT COUNT(*) FROM VidaU.Usuario);
    IF @ActualUsuario < @ObjUsuario
    BEGIN
        DECLARE @FaltanUsuario INT = @ObjUsuario - @ActualUsuario;
        DECLARE @BaseNumUsuario INT = (SELECT ISNULL(MAX(idUsuario), 0) FROM VidaU.Usuario) + 1;

        ;WITH N AS (
            SELECT TOP (@FaltanUsuario)
                ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS rn
            FROM sys.all_objects a
            CROSS JOIN sys.all_objects b
        )
        INSERT INTO VidaU.Usuario (idRol, Nombre, Apellidos, Correo, Contrasena)
        SELECT
            @IdRol,
            CONCAT('Usuario', @BaseNumUsuario + rn - 1),
            CONCAT('Prueba', @BaseNumUsuario + rn - 1),
            CONCAT('carga_usr_', @BaseNumUsuario + rn - 1, '@vidauniversitaria.edu'),
            HASHBYTES('SHA2_256', CONCAT('ClaveVolumen#', @BaseNumUsuario + rn - 1))
        FROM N;
    END;

    -- 2. Estudiante -> Objetivo total: 19,999 filas (relación 1:1 con Usuario y Carnet único)
    DECLARE @ObjEstudiante INT = 19999;
    DECLARE @ActualEstudiante INT = (SELECT COUNT(*) FROM VidaU.Estudiante);
    IF @ActualEstudiante < @ObjEstudiante
    BEGIN
        DECLARE @FaltanEstudiante INT = @ObjEstudiante - @ActualEstudiante;
        DECLARE @MaxCarnetNum INT = (
            SELECT ISNULL(MAX(TRY_CAST(REPLACE(Carnet, 'VU-', '') AS BIGINT)), 100000)
            FROM VidaU.Estudiante
            WHERE Carnet LIKE 'VU-%'
        );

        ;WITH UsuariosDisponibles AS (
            SELECT TOP (@FaltanEstudiante)
                u.idUsuario,
                ROW_NUMBER() OVER (ORDER BY u.idUsuario) AS rn
            FROM VidaU.Usuario u
            WHERE NOT EXISTS (
                SELECT 1 FROM VidaU.Estudiante e WHERE e.idUsuario = u.idUsuario
            )
            ORDER BY u.idUsuario
        )
        INSERT INTO VidaU.Estudiante (idUsuario, Carnet, Carrera, AnnoIngreso)
        SELECT
            ud.idUsuario,
            CONCAT('VU-', RIGHT(CONCAT('0000000', @MaxCarnetNum + ud.rn), 7)),
            'Ingenieria en Sistemas',
            2020 + (ud.rn % 6)
        FROM UsuariosDisponibles ud;
    END;

    -- 3. Resennia -> Objetivo total: 60,000 filas (respetando UQ_Resennia_Estudiante_Leccion y CK_Resennia_Estado)
    DECLARE @ObjResennia INT = 60000;
    DECLARE @ActualResennia INT = (SELECT COUNT(*) FROM VidaU.Resennia);
    IF @ActualResennia < @ObjResennia
    BEGIN
        DECLARE @FaltanResennia INT = @ObjResennia - @ActualResennia;

        ;WITH ParesDisponibles AS (
            SELECT TOP (@FaltanResennia)
                e.idEstudiante,
                l.idLeccion,
                c.Nombre AS NombreCurso,
                LTRIM(RTRIM(CONCAT(p.Nombre, ' ', p.Apellido))) AS NombreProfesor,
                ROW_NUMBER() OVER (ORDER BY l.idLeccion, e.idEstudiante) AS rn
            FROM VidaU.Estudiante e
            CROSS JOIN VidaU.Leccion l
            INNER JOIN VidaU.Curso c ON l.idCurso = c.idCurso
            INNER JOIN VidaU.Profesor p ON l.idProfesor = p.idProfesor
            WHERE NOT EXISTS (
                SELECT 1
                FROM VidaU.Resennia r
                WHERE r.idEstudiante = e.idEstudiante
                  AND r.idLeccion = l.idLeccion
            )
            ORDER BY l.idLeccion, e.idEstudiante
        )
        INSERT INTO VidaU.Resennia (idLeccion, idEstudiante, Estado, EsAnonima, NombreCurso, FechaResennia, NombreProfesor)
        SELECT
            idLeccion,
            idEstudiante,
            CASE (rn % 3)
                WHEN 0 THEN 'Visible'
                WHEN 1 THEN 'EnRevision'
                ELSE 'Oculta'
            END,
            CAST((rn % 2) AS BIT),
            LEFT(NombreCurso, 150),
            DATEADD(MINUTE, -(rn % 100000), GETDATE()),
            LEFT(NombreProfesor, 200)
        FROM ParesDisponibles;
    END;

    -- 4. Evaluacion -> Objetivo total: 120,000 filas (Calificacion entre 1 y 5, FK a Resennia)
    DECLARE @ObjEvaluacion INT = 120000;
    DECLARE @ActualEvaluacion INT = (SELECT COUNT(*) FROM VidaU.Evaluacion);
    IF @ActualEvaluacion < @ObjEvaluacion
    BEGIN
        DECLARE @FaltanEvaluacion INT = @ObjEvaluacion - @ActualEvaluacion;

        ;WITH EvalGenerar AS (
            SELECT TOP (@FaltanEvaluacion)
                r.idResennia,
                ROW_NUMBER() OVER (ORDER BY r.idResennia, v.n) AS rn
            FROM VidaU.Resennia r
            CROSS JOIN (VALUES (1), (2), (3)) AS v(n)
            ORDER BY r.idResennia, v.n
        )
        INSERT INTO VidaU.Evaluacion (idResennia, Calificacion, Comentario)
        SELECT
            idResennia,
            CAST(1 + (rn % 5) AS DECIMAL(4,2)),
            CONCAT('Evaluacion de volumen #', rn)
        FROM EvalGenerar;
    END;

    -- 5. Bitacora -> Objetivo total: 300,000 filas (FK a Usuario)
    DECLARE @ObjBitacora INT = 300000;
    DECLARE @ActualBitacora INT = (SELECT COUNT(*) FROM VidaU.Bitacora);
    IF @ActualBitacora < @ObjBitacora
    BEGIN
        DECLARE @FaltanBitacora INT = @ObjBitacora - @ActualBitacora;

        ;WITH UsuariosBase AS (
            SELECT idUsuario, ROW_NUMBER() OVER (ORDER BY idUsuario) AS u_idx
            FROM VidaU.Usuario
        ),
        TotalUsr AS (
            SELECT COUNT(*) AS cnt FROM UsuariosBase
        ),
        GenBitacora AS (
            SELECT TOP (@FaltanBitacora)
                ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS rn
            FROM sys.all_objects a
            CROSS JOIN sys.all_objects b
        )
        INSERT INTO VidaU.Bitacora (idUsuario, Accion, TablaAfectada, FechaHora, Descripcion)
        SELECT
            ub.idUsuario,
            CASE (g.rn % 3)
                WHEN 0 THEN 'INSERT'
                WHEN 1 THEN 'UPDATE'
                ELSE 'SELECT'
            END,
            CASE (g.rn % 4)
                WHEN 0 THEN 'Resennia'
                WHEN 1 THEN 'Evaluacion'
                WHEN 2 THEN 'Estudiante'
                ELSE 'Usuario'
            END,
            DATEADD(SECOND, -g.rn, GETDATE()),
            CONCAT('Registro de bitacora de prueba #', g.rn)
        FROM GenBitacora g
        CROSS JOIN TotalUsr t
        INNER JOIN UsuariosBase ub
            ON ub.u_idx = ((g.rn - 1) % t.cnt) + 1;
    END;

    COMMIT TRANSACTION;

    -- Verificación final de conteos
    SELECT 'Usuario' AS Tabla, COUNT(*) AS TotalFilas FROM VidaU.Usuario
    UNION ALL SELECT 'Estudiante', COUNT(*) FROM VidaU.Estudiante
    UNION ALL SELECT 'Resennia', COUNT(*) FROM VidaU.Resennia
    UNION ALL SELECT 'Evaluacion', COUNT(*) FROM VidaU.Evaluacion
    UNION ALL SELECT 'Bitacora', COUNT(*) FROM VidaU.Bitacora
    UNION ALL SELECT 'TOTAL_OBJETIVO',
        (SELECT COUNT(*) FROM VidaU.Usuario) +
        (SELECT COUNT(*) FROM VidaU.Estudiante) +
        (SELECT COUNT(*) FROM VidaU.Resennia) +
        (SELECT COUNT(*) FROM VidaU.Evaluacion) +
        (SELECT COUNT(*) FROM VidaU.Bitacora);
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO