/* =====================================================================
   PROYECTO 2 - Script 7: consultas de practica (JOIN, GROUP BY, HAVING)
   ===================================================================== */

USE CuentaCorriente;
GO

-- 1) INNER JOIN: movimientos con nombre de tipo y causa
SELECT c.numero, t.fecha, ti.nombre AS tipo, ca.descripcion AS causa, t.monto
FROM dbo.transaccion t
INNER JOIN dbo.cuenta c  ON c.id_cuenta = t.id_cuenta
INNER JOIN dbo.tipo   ti ON ti.id_tipo  = t.id_tipo
INNER JOIN dbo.causa  ca ON ca.id_causa = t.id_causa
ORDER BY c.numero, t.fecha;

-- 2) LEFT JOIN: todas las cuentas, tengan o no movimientos
SELECT c.numero, c.titular, COUNT(t.id_transaccion) AS cantidad_movimientos
FROM dbo.cuenta c
LEFT JOIN dbo.transaccion t ON t.id_cuenta = c.id_cuenta
GROUP BY c.numero, c.titular;

-- 3) GROUP BY: total depositado y retirado por cuenta
SELECT c.numero,
       SUM(CASE WHEN ti.signo =  1 THEN t.monto ELSE 0 END) AS total_depositos,
       SUM(CASE WHEN ti.signo = -1 THEN t.monto ELSE 0 END) AS total_retiros
FROM dbo.transaccion t
INNER JOIN dbo.cuenta c ON c.id_cuenta = t.id_cuenta
INNER JOIN dbo.tipo  ti ON ti.id_tipo  = t.id_tipo
GROUP BY c.numero;

-- 4) HAVING: cuentas con mas de 2 movimientos
SELECT c.numero, COUNT(*) AS movimientos
FROM dbo.transaccion t
INNER JOIN dbo.cuenta c ON c.id_cuenta = t.id_cuenta
GROUP BY c.numero
HAVING COUNT(*) > 2;

-- 5) Diferencia WHERE vs HAVING:
--    WHERE filtra filas ANTES de agrupar; HAVING filtra grupos DESPUES de agrupar.
SELECT c.numero, SUM(t.monto) AS total_retiros_mayores_a_100
FROM dbo.transaccion t
INNER JOIN dbo.cuenta c ON c.id_cuenta = t.id_cuenta
INNER JOIN dbo.tipo  ti ON ti.id_tipo  = t.id_tipo
WHERE ti.signo = -1 AND t.monto > 100        -- filtro por fila
GROUP BY c.numero
HAVING SUM(t.monto) > 150;                   -- filtro por grupo

-- 6) Saldo total por moneda
SELECT m.codigo, COUNT(*) AS cuentas, SUM(c.saldo) AS saldo_total
FROM dbo.cuenta c
INNER JOIN dbo.moneda m ON m.id_moneda = c.id_moneda
GROUP BY m.codigo;
GO
