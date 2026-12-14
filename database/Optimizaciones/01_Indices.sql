/*
    VIDA UNIVERSITARIA - OPTIMIZACION DE CONSULTAS
  
      - VidaU.fn_Auth_IntentosFallidos
      - VidaU.fn_Profesor_Reputacion
      - VidaU.sp_Auth_ObtenerPerfil
*/

USE VidaUniversitariaDB;
GO

/* 1. LOGIN: busqueda de eventos por usuario, accion y fecha.
   La funcion fn_Auth_IntentosFallidos consulta Bitacora por idUsuario,
   filtra por Accion y utiliza FechaHora para MAX / COUNT. */
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Bitacora_Usuario_Accion_Fecha'
      AND object_id = OBJECT_ID('VidaU.Bitacora')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Bitacora_Usuario_Accion_Fecha
    ON VidaU.Bitacora (idUsuario, Accion, FechaHora);
END;
GO

/* 2. REPUTACION: localiza las lecciones de cada profesor. */
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Leccion_idProfesor'
      AND object_id = OBJECT_ID('VidaU.Leccion')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Leccion_idProfesor
    ON VidaU.Leccion (idProfesor);
END;
GO

/* 3. REPUTACION: solo se indexan las reseñas visibles, que son las
   consideradas por fn_Profesor_Reputacion. */
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Resennia_Visible_idLeccion'
      AND object_id = OBJECT_ID('VidaU.Resennia')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Resennia_Visible_idLeccion
    ON VidaU.Resennia (idLeccion)
    WHERE Estado = 'Visible';
END;
GO

/* 4. REPUTACION: permite relacionar evaluaciones y obtener Calificacion
   desde el propio índice, reduciendo lecturas adicionales de la tabla. */
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Evaluacion_idResennia'
      AND object_id = OBJECT_ID('VidaU.Evaluacion')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Evaluacion_idResennia
    ON VidaU.Evaluacion (idResennia)
    INCLUDE (Calificacion);
END;
GO

/* 5. PERFIL: la PK de Carrera_Estudiante empieza por idCarrera.
   Este índice permite buscar directamente por idEstudiante. */
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Carrera_Estudiante_idEstudiante'
      AND object_id = OBJECT_ID('VidaU.Carrera_Estudiante')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Carrera_Estudiante_idEstudiante
    ON VidaU.Carrera_Estudiante (idEstudiante)
    INCLUDE (idCarrera);
END;
GO

/* 6. PERFIL: la PK de Sede_Carrera empieza por idSede.
   Este índice permite buscar las sedes a partir de idCarrera. */
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Sede_Carrera_idCarrera'
      AND object_id = OBJECT_ID('VidaU.Sede_Carrera')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Sede_Carrera_idCarrera
    ON VidaU.Sede_Carrera (idCarrera)
    INCLUDE (idSede);
END;
GO

/* 7. PERFIL: facilita la relación de Sede con Universidad. */
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Sede_idUniversidad'
      AND object_id = OBJECT_ID('VidaU.Sede')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Sede_idUniversidad
    ON VidaU.Sede (idUniversidad)
    INCLUDE (idSede, Nombre);
END;
GO

/* 8. PERFIL / VIGENCIA: filtra suscripciones por universidad y estado.
   INCLUDE cubre las columnas de fechas utilizadas en la validación. */
IF NOT EXISTS (
    SELECT 1 FROM sys.indexes
    WHERE name = 'IX_Suscripcion_Universidad_Estado'
      AND object_id = OBJECT_ID('VidaU.Suscripcion')
)
BEGIN
    CREATE NONCLUSTERED INDEX IX_Suscripcion_Universidad_Estado
    ON VidaU.Suscripcion (idUniversidad, Estado)
    INCLUDE (FechaInicio, FechaFin);
END;
GO

/* Verificacion: deben aparecer los ocho indices anteriores. */
SELECT
    OBJECT_SCHEMA_NAME(i.object_id) AS Esquema,
    OBJECT_NAME(i.object_id) AS Tabla,
    i.name AS Indice,
    i.type_desc AS Tipo
FROM sys.indexes AS i
WHERE i.name IN (
    'IX_Bitacora_Usuario_Accion_Fecha',
    'IX_Leccion_idProfesor',
    'IX_Resennia_Visible_idLeccion',
    'IX_Evaluacion_idResennia',
    'IX_Carrera_Estudiante_idEstudiante',
    'IX_Sede_Carrera_idCarrera',
    'IX_Sede_idUniversidad',
    'IX_Suscripcion_Universidad_Estado'
)
ORDER BY Tabla, Indice;
GO
