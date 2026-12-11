/* =====================================================================
   PROYECTO 2 - Script 4: backup y restore
   Cambia la ruta por una carpeta que exista en tu computadora y a la
   que SQL Server tenga permiso de escritura.
   ===================================================================== */

USE master;
GO

/* ---------- BACKUP completo ---------- */
BACKUP DATABASE CuentaCorriente
TO DISK = N'C:\Respaldos\CuentaCorriente.bak'
WITH INIT, CHECKSUM, NAME = N'CuentaCorriente - respaldo completo';
-- Si tu edicion lo permite (Standard, Developer, Enterprise) puedes agregar COMPRESSION a la lista WITH.
GO

/* ---------- Verificar que el archivo se puede restaurar ---------- */
RESTORE VERIFYONLY
FROM DISK = N'C:\Respaldos\CuentaCorriente.bak'
WITH CHECKSUM;
GO

/* ---------- RESTORE como una base nueva (no pisa la original) ----------
   1) Mira los nombres logicos de los archivos:
        RESTORE FILELISTONLY FROM DISK = N'C:\Respaldos\CuentaCorriente.bak';
   2) Ajusta los nombres logicos y las rutas fisicas en MOVE.

RESTORE DATABASE CuentaCorriente_Copia
FROM DISK = N'C:\Respaldos\CuentaCorriente.bak'
WITH MOVE N'CuentaCorriente'     TO N'C:\Respaldos\CuentaCorriente_Copia.mdf',
     MOVE N'CuentaCorriente_log' TO N'C:\Respaldos\CuentaCorriente_Copia_log.ldf',
     RECOVERY;
GO
*/
