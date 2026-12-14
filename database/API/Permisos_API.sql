USE VidaUniversitariaDB;
GO

/*
  Permisos para la identidad técnica de la API (app_user).
  Los 95 procedimientos CRUD de esta lista son los que invocan los servicios del API.
  Se concede EXECUTE por objeto, sin SELECT ni DML directo sobre tablas.
  Los roles JWT y el acceso a cada endpoint se validan en la API.
  Si un servicio agrega otro procedimiento, agregar su GRANT explícito aquí.
*/

GRANT EXECUTE ON OBJECT::VidaU.sp_Bitacora_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Bitacora_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Bitacora_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Bitacora_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Bitacora_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Curso_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Curso_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Curso_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Curso_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Curso_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Estudiante_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Estudiante_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Estudiante_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Estudiante_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Carrera_Estudiante_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Curso_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Curso_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Curso_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Curso_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Curso_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Estudiante_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Estudiante_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Estudiante_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Estudiante_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Estudiante_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Evaluacion_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Evaluacion_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Evaluacion_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Evaluacion_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Evaluacion_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Leccion_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Leccion_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Leccion_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Leccion_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Leccion_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Matricula_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Matricula_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Matricula_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Matricula_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Matricula_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Plan_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Plan_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Plan_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Plan_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Plan_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Profesor_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Profesor_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Profesor_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Profesor_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Profesor_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Resennia_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Resennia_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Resennia_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Resennia_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Resennia_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Rol_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Rol_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Rol_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Rol_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Rol_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_Carrera_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_Carrera_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_Carrera_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_Carrera_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_Carrera_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Sede_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Suscripcion_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Suscripcion_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Suscripcion_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Suscripcion_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Suscripcion_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_Profesor_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_Profesor_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_Profesor_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_Profesor_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Universidad_Profesor_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Usuario_Actualizar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Usuario_Agregar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Usuario_Consultar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Usuario_ConsultarPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Usuario_Eliminar TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Resennia_ConsultarPublicas TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Resennia_ConsultarPublicaPorId TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Evaluacion_ConsultarPublicas TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Suscripcion_ConsultarVigencia TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Profesor_ConsultarReputacion TO app_user;
GO

-- app_readonly conserva únicamente los procedimientos de consulta autorizados.
GRANT EXECUTE ON OBJECT::VidaU.sp_Suscripcion_ConsultarVigencia TO app_readonly;
GRANT EXECUTE ON OBJECT::VidaU.sp_Profesor_ConsultarReputacion TO app_readonly;
GO

-- Verificación de los permisos efectivos de app_user sobre los 95 procedimientos CRUD.
EXECUTE AS USER = 'app_user';
SELECT COUNT(*) AS TotalProcedimientosApi,
       SUM(CASE WHEN HAS_PERMS_BY_NAME('VidaU.' + p.name, 'OBJECT', 'EXECUTE') = 1 THEN 1 ELSE 0 END) AS PuedeEjecutar
FROM (VALUES
    ('sp_Bitacora_Actualizar'),
    ('sp_Bitacora_Agregar'),
    ('sp_Bitacora_Consultar'),
    ('sp_Bitacora_ConsultarPorId'),
    ('sp_Bitacora_Eliminar'),
    ('sp_Carrera_Actualizar'),
    ('sp_Carrera_Agregar'),
    ('sp_Carrera_Consultar'),
    ('sp_Carrera_ConsultarPorId'),
    ('sp_Carrera_Curso_Actualizar'),
    ('sp_Carrera_Curso_Agregar'),
    ('sp_Carrera_Curso_Consultar'),
    ('sp_Carrera_Curso_ConsultarPorId'),
    ('sp_Carrera_Curso_Eliminar'),
    ('sp_Carrera_Eliminar'),
    ('sp_Carrera_Estudiante_Actualizar'),
    ('sp_Carrera_Estudiante_Agregar'),
    ('sp_Carrera_Estudiante_Consultar'),
    ('sp_Carrera_Estudiante_ConsultarPorId'),
    ('sp_Carrera_Estudiante_Eliminar'),
    ('sp_Curso_Actualizar'),
    ('sp_Curso_Agregar'),
    ('sp_Curso_Consultar'),
    ('sp_Curso_ConsultarPorId'),
    ('sp_Curso_Eliminar'),
    ('sp_Estudiante_Actualizar'),
    ('sp_Estudiante_Agregar'),
    ('sp_Estudiante_Consultar'),
    ('sp_Estudiante_ConsultarPorId'),
    ('sp_Estudiante_Eliminar'),
    ('sp_Evaluacion_Actualizar'),
    ('sp_Evaluacion_Agregar'),
    ('sp_Evaluacion_Consultar'),
    ('sp_Evaluacion_ConsultarPorId'),
    ('sp_Evaluacion_Eliminar'),
    ('sp_Leccion_Actualizar'),
    ('sp_Leccion_Agregar'),
    ('sp_Leccion_Consultar'),
    ('sp_Leccion_ConsultarPorId'),
    ('sp_Leccion_Eliminar'),
    ('sp_Matricula_Actualizar'),
    ('sp_Matricula_Agregar'),
    ('sp_Matricula_Consultar'),
    ('sp_Matricula_ConsultarPorId'),
    ('sp_Matricula_Eliminar'),
    ('sp_Plan_Actualizar'),
    ('sp_Plan_Agregar'),
    ('sp_Plan_Consultar'),
    ('sp_Plan_ConsultarPorId'),
    ('sp_Plan_Eliminar'),
    ('sp_Profesor_Actualizar'),
    ('sp_Profesor_Agregar'),
    ('sp_Profesor_Consultar'),
    ('sp_Profesor_ConsultarPorId'),
    ('sp_Profesor_Eliminar'),
    ('sp_Resennia_Actualizar'),
    ('sp_Resennia_Agregar'),
    ('sp_Resennia_Consultar'),
    ('sp_Resennia_ConsultarPorId'),
    ('sp_Resennia_Eliminar'),
    ('sp_Rol_Actualizar'),
    ('sp_Rol_Agregar'),
    ('sp_Rol_Consultar'),
    ('sp_Rol_ConsultarPorId'),
    ('sp_Rol_Eliminar'),
    ('sp_Sede_Actualizar'),
    ('sp_Sede_Agregar'),
    ('sp_Sede_Carrera_Actualizar'),
    ('sp_Sede_Carrera_Agregar'),
    ('sp_Sede_Carrera_Consultar'),
    ('sp_Sede_Carrera_ConsultarPorId'),
    ('sp_Sede_Carrera_Eliminar'),
    ('sp_Sede_Consultar'),
    ('sp_Sede_ConsultarPorId'),
    ('sp_Sede_Eliminar'),
    ('sp_Suscripcion_Actualizar'),
    ('sp_Suscripcion_Agregar'),
    ('sp_Suscripcion_Consultar'),
    ('sp_Suscripcion_ConsultarPorId'),
    ('sp_Suscripcion_Eliminar'),
    ('sp_Universidad_Actualizar'),
    ('sp_Universidad_Agregar'),
    ('sp_Universidad_Consultar'),
    ('sp_Universidad_ConsultarPorId'),
    ('sp_Universidad_Eliminar'),
    ('sp_Universidad_Profesor_Actualizar'),
    ('sp_Universidad_Profesor_Agregar'),
    ('sp_Universidad_Profesor_Consultar'),
    ('sp_Universidad_Profesor_ConsultarPorId'),
    ('sp_Universidad_Profesor_Eliminar'),
    ('sp_Usuario_Actualizar'),
    ('sp_Usuario_Agregar'),
    ('sp_Usuario_Consultar'),
    ('sp_Usuario_ConsultarPorId'),
    ('sp_Usuario_Eliminar')
) AS p(name);
-- Resultado esperado: TotalProcedimientosApi = 95 y PuedeEjecutar = 95.
SELECT p.name AS Procedimiento,
       HAS_PERMS_BY_NAME('VidaU.' + p.name, 'OBJECT', 'EXECUTE') AS PuedeEjecutar
FROM (VALUES ('sp_Resennia_ConsultarPublicas'),
             ('sp_Resennia_ConsultarPublicaPorId'),
             ('sp_Evaluacion_ConsultarPublicas'),
             ('sp_Suscripcion_ConsultarVigencia'),
             ('sp_Profesor_ConsultarReputacion')) AS p(name);
-- Resultado esperado: 1 en los cinco procedimientos.
SELECT HAS_PERMS_BY_NAME('VidaU.Usuario', 'OBJECT', 'INSERT') AS PuedeInsertarTabla,
       HAS_PERMS_BY_NAME('VidaU.Usuario', 'OBJECT', 'UPDATE') AS PuedeActualizarTabla,
       HAS_PERMS_BY_NAME('VidaU.Usuario', 'OBJECT', 'DELETE') AS PuedeEliminarTabla;
-- Resultado esperado: 0 en las tres columnas.
REVERT;
GO
