/* =====================================================================
   PROYECTO 7 - Permisos para que el Servicio de Windows entre a SQL Server
   Ejecutar en SSMS. Por defecto el servicio corre como LocalSystem, que en
   SQL Server aparece como "NT AUTHORITY\SYSTEM".
   ===================================================================== */

USE master;
GO

IF NOT EXISTS (SELECT 1 FROM sys.server_principals WHERE name = N'NT AUTHORITY\SYSTEM')
    CREATE LOGIN [NT AUTHORITY\SYSTEM] FROM WINDOWS;
GO

USE CuentaCorriente;
GO

IF NOT EXISTS (SELECT 1 FROM sys.database_principals WHERE name = N'NT AUTHORITY\SYSTEM')
    CREATE USER [NT AUTHORITY\SYSTEM] FOR LOGIN [NT AUTHORITY\SYSTEM];
GO

-- Solo puede EJECUTAR los stored procedures (no leer ni escribir tablas directamente)
GRANT EXECUTE ON SCHEMA::dbo TO [NT AUTHORITY\SYSTEM];
GO

/* ---------- Paso 7 de la guia: cambiar la cuenta de ejecucion ----------
   Si cambias el servicio a "Network Service", crea el mismo acceso para:
       [NT AUTHORITY\NETWORK SERVICE]
   Si usas una cuenta propia (por ejemplo .\ServicioCC), crea el login para esa cuenta.
   Mira que error aparece en el Visor de eventos cuando la cuenta NO tiene permiso. */

/*
USE master;
CREATE LOGIN [NT AUTHORITY\NETWORK SERVICE] FROM WINDOWS;
USE CuentaCorriente;
CREATE USER [NT AUTHORITY\NETWORK SERVICE] FOR LOGIN [NT AUTHORITY\NETWORK SERVICE];
GRANT EXECUTE ON SCHEMA::dbo TO [NT AUTHORITY\NETWORK SERVICE];
*/
GO

PRINT 'Permisos del servicio creados.';
GO
