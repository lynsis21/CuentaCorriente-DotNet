/* =====================================================================
   PROYECTO 2 - Script 6: datos de prueba
   Ejecutar despues de los scripts 1 a 3.
   ===================================================================== */

USE CuentaCorriente;
GO

DECLARE @c1 INT, @c2 INT;

EXEC dbo.sp_crear_cuenta @numero = 'CC-0001', @titular = N'Job Sis',
     @codigo_moneda = 'GTQ', @saldo_inicial = 1000, @id_cuenta = @c1 OUTPUT;

EXEC dbo.sp_crear_cuenta @numero = 'CC-0002', @titular = N'Cuenta de ejemplo',
     @codigo_moneda = 'USD', @saldo_inicial = 500, @id_cuenta = @c2 OUTPUT;

-- Depositos (tipo 1) y retiros (tipo 2). Causas: 1 Efectivo, 2 Transferencia, 3 Cheque, 4 Pago de servicio
EXEC dbo.sp_registrar_movimiento @c1, 1, 2, 350.00, N'Transferencia recibida';
EXEC dbo.sp_registrar_movimiento @c1, 2, 4, 120.50, N'Pago de energia';
EXEC dbo.sp_registrar_movimiento @c1, 2, 1, 200.00, N'Retiro en ventanilla';
EXEC dbo.sp_registrar_movimiento @c2, 1, 3, 250.00, N'Cheque depositado';
EXEC dbo.sp_registrar_movimiento @c2, 2, 2, 75.25,  N'Transferencia enviada';
GO

-- Para probar el error de saldo insuficiente (debe fallar con el mensaje "Saldo insuficiente."):
-- EXEC dbo.sp_registrar_movimiento 1, 2, 1, 999999, N'Retiro imposible';

SELECT * FROM dbo.vw_estado_cuenta ORDER BY id_cuenta, fecha;
SELECT * FROM dbo.bitacora_cuenta  ORDER BY id_bitacora;
GO
