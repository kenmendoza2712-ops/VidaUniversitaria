USE VidaUniversitariaDB;
GO

/* ============================================================
   Permisos mínimos de autenticación para la cuenta de la API (app_user)
   - Solo EXECUTE, procedimiento por procedimiento.
   - No hace falta SELECT sobre las tablas: los procedimientos y las tablas
     comparten el esquema VidaU (cadena de propiedad).
   - La API puede invocar los procedimientos administrativos porque sus
     endpoints exigen JWT de Administrador. La API obtiene idUsuarioAdmin
     del claim sub validado y el procedimiento comprueba que ese usuario
     tenga el rol Administrador.
   ============================================================ */

-- ACCESO SIN SESION
GRANT EXECUTE ON OBJECT::VidaU.sp_Auth_RegistrarUsuario TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Auth_Login TO app_user;

-- ACCIONES DEL PROPIO USUARIO (LA API DEBE TOMAR @idUsuario DE LA SESION)
GRANT EXECUTE ON OBJECT::VidaU.sp_Auth_Logout TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Auth_CambiarContrasena TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Auth_ObtenerPerfil TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Auth_ConsultarHistorial TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Auth_CambiarRol TO app_user;
GRANT EXECUTE ON OBJECT::VidaU.sp_Auth_RestablecerContrasena TO app_user;
GO

/* VERIFICACION: 1 = PERMITIDO, 0 = NO PERMITIDO */
EXECUTE AS USER = 'app_user';

SELECT p.name AS Procedimiento,
       HAS_PERMS_BY_NAME('VidaU.' + p.name, 'OBJECT', 'EXECUTE') AS PuedeEjecutar
FROM (VALUES ('sp_Auth_RegistrarUsuario'), ('sp_Auth_Login'), ('sp_Auth_Logout'),
             ('sp_Auth_CambiarContrasena'), ('sp_Auth_ObtenerPerfil'),
             ('sp_Auth_ConsultarHistorial'), ('sp_Auth_CambiarRol'),
             ('sp_Auth_RestablecerContrasena')) AS p(name);
-- ESPERADO: 1 EN LOS OCHO PROCEDIMIENTOS (la autorización HTTP limita los administrativos)

SELECT HAS_PERMS_BY_NAME('VidaU.Usuario', 'OBJECT', 'SELECT', 'Contrasena', 'COLUMN') AS PuedeLeerContrasena;
-- ESPERADO: 0

REVERT;
GO
