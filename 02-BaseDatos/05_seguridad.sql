/* =====================================================================
   PROYECTO 2 - Script 5: login, usuario y rol de solo lectura
   CAMBIA la contrasena antes de ejecutar. No subas contrasenas reales a GitHub.
   ===================================================================== */

USE master;
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'lector_cc')
    CREATE LOGIN lector_cc WITH PASSWORD = N'CambiaEstaClave#2026', CHECK_POLICY = ON;
GO

USE CuentaCorriente;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'lector_cc')
    CREATE USER lector_cc FOR LOGIN lector_cc;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'rol_lectura_cc' AND type = 'R')
    CREATE ROLE rol_lectura_cc;
GO

-- Solo puede LEER: la vista y los procedimientos de consulta
GRANT SELECT  ON dbo.vw_estado_cuenta   TO rol_lectura_cc;
GRANT EXECUTE ON dbo.sp_consultar_saldo TO rol_lectura_cc;
GRANT EXECUTE ON dbo.sp_listar_cuentas  TO rol_lectura_cc;
GRANT EXECUTE ON dbo.sp_listar_movimientos TO rol_lectura_cc;
GRANT EXECUTE ON dbo.sp_estado_cuenta   TO rol_lectura_cc;
GO

ALTER ROLE rol_lectura_cc ADD MEMBER lector_cc;
GO

/* ---------- Prueba: debe funcionar la lectura y fallar la escritura ---------- */
/*
EXECUTE AS USER = 'lector_cc';
    SELECT TOP 5 * FROM dbo.vw_estado_cuenta;                         -- OK
    EXEC dbo.sp_registrar_movimiento 1, 1, 1, 100, N'prueba';         -- ERROR: sin permiso
REVERT;
*/

PRINT 'Script 5 terminado: login, usuario y rol creados.';
GO
