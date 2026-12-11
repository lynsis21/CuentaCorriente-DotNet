/* =====================================================================
   PROYECTO 2 - Script 3: vista, bitacora con trigger e indice
   ===================================================================== */

USE CuentaCorriente;
GO

/* ---------- Vista: estado de cuenta (JOIN de cuenta, transaccion y moneda) ---------- */
CREATE OR ALTER VIEW dbo.vw_estado_cuenta
AS
SELECT c.id_cuenta,
       c.numero,
       c.titular,
       m.codigo        AS moneda,
       t.id_transaccion,
       t.fecha,
       ti.nombre       AS tipo,
       ca.descripcion  AS causa,
       t.monto,
       t.saldo_resultante,
       t.descripcion
FROM dbo.cuenta c
INNER JOIN dbo.moneda      m  ON m.id_moneda  = c.id_moneda
INNER JOIN dbo.transaccion t  ON t.id_cuenta  = c.id_cuenta
INNER JOIN dbo.tipo        ti ON ti.id_tipo   = t.id_tipo
INNER JOIN dbo.causa       ca ON ca.id_causa  = t.id_causa;
GO

/* ---------- Bitacora de cambios + trigger ---------- */
CREATE TABLE dbo.bitacora_cuenta (
    id_bitacora    INT IDENTITY(1,1) CONSTRAINT PK_bitacora_cuenta PRIMARY KEY,
    id_cuenta      INT            NOT NULL,
    saldo_anterior DECIMAL(18,2)  NOT NULL,
    saldo_nuevo    DECIMAL(18,2)  NOT NULL,
    activa_anterior BIT           NOT NULL,
    activa_nueva   BIT            NOT NULL,
    usuario_bd     SYSNAME        NOT NULL CONSTRAINT DF_bitacora_usuario DEFAULT (SUSER_SNAME()),
    fecha          DATETIME2(0)   NOT NULL CONSTRAINT DF_bitacora_fecha DEFAULT (SYSDATETIME())
);
GO

-- Se dispara despues de cada UPDATE sobre cuenta. Puede afectar varias filas,
-- por eso se trabaja con las tablas especiales "inserted" (nuevo) y "deleted" (anterior).
CREATE OR ALTER TRIGGER dbo.trg_cuenta_bitacora
ON dbo.cuenta
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.bitacora_cuenta (id_cuenta, saldo_anterior, saldo_nuevo, activa_anterior, activa_nueva)
    SELECT i.id_cuenta, d.saldo, i.saldo, d.activa, i.activa
    FROM inserted i
    INNER JOIN deleted d ON d.id_cuenta = i.id_cuenta
    WHERE i.saldo <> d.saldo OR i.activa <> d.activa;   -- solo si algo importante cambio
END
GO

/* ---------- Indice: transaccion por cuenta y fecha ---------- */
-- Para comparar el plan de ejecucion:
--   1) Ejecuta primero el bloque de "PRUEBA" SIN el indice (descomenta el DROP) y mira el plan (Ctrl+M).
--   2) Crea el indice y ejecuta la prueba otra vez. Compara "lecturas logicas" y el operador (Scan vs Seek).
-- IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_transaccion_cuenta_fecha')
--     DROP INDEX IX_transaccion_cuenta_fecha ON dbo.transaccion;

CREATE NONCLUSTERED INDEX IX_transaccion_cuenta_fecha
ON dbo.transaccion (id_cuenta, fecha)
INCLUDE (id_tipo, id_causa, monto, saldo_resultante);
GO

/* ---------- PRUEBA del indice (ejecutar con el plan de ejecucion activado) ---------- */
/*
SET STATISTICS IO ON;

SELECT fecha, monto, saldo_resultante
FROM dbo.transaccion
WHERE id_cuenta = 1
  AND fecha >= '2026-01-01' AND fecha < '2027-01-01';

SET STATISTICS IO OFF;
*/

PRINT 'Script 3 terminado: vista, bitacora, trigger e indice creados.';
GO
