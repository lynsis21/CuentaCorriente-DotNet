/* =====================================================================
   PROYECTO 2 - Script 2: stored procedures
   Requiere SQL Server 2016 SP1 o superior (usa CREATE OR ALTER).
   Los mensajes de error no llevan tildes a proposito, para evitar
   problemas de codificacion al ejecutar el script.
   ===================================================================== */

USE CuentaCorriente;
GO

/* ---------- Crear cuenta ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_crear_cuenta
    @numero         VARCHAR(20),
    @titular        NVARCHAR(100),
    @codigo_moneda  CHAR(3),
    @saldo_inicial  DECIMAL(18,2) = 0,
    @id_cuenta      INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        DECLARE @id_moneda INT;
        SELECT @id_moneda = id_moneda FROM dbo.moneda WHERE codigo = @codigo_moneda;

        IF @id_moneda IS NULL      THROW 50010, 'La moneda no existe.', 1;
        IF @saldo_inicial < 0      THROW 50011, 'El saldo inicial no puede ser negativo.', 1;
        IF EXISTS (SELECT 1 FROM dbo.cuenta WHERE numero = @numero)
                                   THROW 50012, 'Ya existe una cuenta con ese numero.', 1;

        BEGIN TRAN;

            INSERT INTO dbo.cuenta (numero, titular, id_moneda, saldo)
            VALUES (@numero, @titular, @id_moneda, 0);

            SET @id_cuenta = SCOPE_IDENTITY();

            -- El saldo inicial entra como un deposito normal, para que quede en el historial
            IF @saldo_inicial > 0
                EXEC dbo.sp_registrar_movimiento
                     @id_cuenta = @id_cuenta, @id_tipo = 1, @id_causa = 1,
                     @monto = @saldo_inicial, @descripcion = N'Saldo inicial';

        COMMIT TRAN;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

/* ---------- Registrar movimiento (deposito o retiro) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_registrar_movimiento
    @id_cuenta    INT,
    @id_tipo      INT,
    @id_causa     INT,
    @monto        DECIMAL(18,2),
    @descripcion  NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    DECLARE @saldo DECIMAL(18,2), @activa BIT, @signo SMALLINT, @nuevo DECIMAL(18,2);

    BEGIN TRY
        IF @monto IS NULL OR @monto <= 0
            THROW 50001, 'El monto debe ser mayor a cero.', 1;

        -- Si ya hay una transaccion abierta (p. ej. sp_crear_cuenta) la reutilizamos
        DECLARE @propia BIT = CASE WHEN @@TRANCOUNT = 0 THEN 1 ELSE 0 END;
        IF @propia = 1 BEGIN TRAN;

            -- UPDLOCK: bloquea la fila para que dos retiros a la vez no se pisen
            SELECT @saldo = saldo, @activa = activa
            FROM dbo.cuenta WITH (UPDLOCK, ROWLOCK)
            WHERE id_cuenta = @id_cuenta;

            IF @saldo IS NULL  THROW 50002, 'La cuenta no existe.', 1;
            IF @activa = 0     THROW 50003, 'La cuenta esta inactiva.', 1;

            SELECT @signo = signo FROM dbo.tipo WHERE id_tipo = @id_tipo;
            IF @signo IS NULL  THROW 50004, 'El tipo de movimiento no existe.', 1;

            IF NOT EXISTS (SELECT 1 FROM dbo.causa WHERE id_causa = @id_causa)
                               THROW 50006, 'La causa no existe.', 1;

            SET @nuevo = @saldo + (@signo * @monto);
            IF @nuevo < 0      THROW 50005, 'Saldo insuficiente.', 1;

            INSERT INTO dbo.transaccion (id_cuenta, id_tipo, id_causa, monto, saldo_resultante, descripcion)
            VALUES (@id_cuenta, @id_tipo, @id_causa, @monto, @nuevo, @descripcion);

            UPDATE dbo.cuenta SET saldo = @nuevo WHERE id_cuenta = @id_cuenta;

        IF @propia = 1 COMMIT TRAN;

        SELECT @nuevo AS saldo_resultante;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 AND XACT_STATE() <> 0 ROLLBACK TRAN;
        THROW;
    END CATCH
END
GO

/* ---------- Consultar saldo ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_consultar_saldo
    @id_cuenta INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.id_cuenta, c.numero, c.titular, m.codigo AS moneda, c.saldo, c.activa
    FROM dbo.cuenta c
    INNER JOIN dbo.moneda m ON m.id_moneda = c.id_moneda
    WHERE c.id_cuenta = @id_cuenta;
END
GO

/* ---------- Listar cuentas ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_listar_cuentas
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.id_cuenta, c.numero, c.titular, m.codigo AS moneda, c.saldo, c.activa
    FROM dbo.cuenta c
    INNER JOIN dbo.moneda m ON m.id_moneda = c.id_moneda
    ORDER BY c.numero;
END
GO

/* ---------- Listar movimientos de una cuenta ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_listar_movimientos
    @id_cuenta INT,
    @maximo    INT = 200
AS
BEGIN
    SET NOCOUNT ON;

    SELECT TOP (@maximo)
           t.id_transaccion, t.fecha, ti.nombre AS tipo, ca.descripcion AS causa,
           t.monto, t.saldo_resultante, t.descripcion
    FROM dbo.transaccion t
    INNER JOIN dbo.tipo  ti ON ti.id_tipo  = t.id_tipo
    INNER JOIN dbo.causa ca ON ca.id_causa = t.id_causa
    WHERE t.id_cuenta = @id_cuenta
    ORDER BY t.fecha DESC, t.id_transaccion DESC;
END
GO

/* ---------- Estado de cuenta por rango de fechas (lo usa SSRS, proyecto 6) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_estado_cuenta
    @id_cuenta    INT,
    @fecha_inicio DATE,
    @fecha_fin    DATE
AS
BEGIN
    SET NOCOUNT ON;

    SELECT c.numero, c.titular, m.codigo AS moneda,
           t.fecha,
           ca.descripcion AS causa,
           t.descripcion,
           CASE WHEN ti.signo = -1 THEN t.monto ELSE 0 END AS debito,   -- retiros
           CASE WHEN ti.signo =  1 THEN t.monto ELSE 0 END AS credito,  -- depositos
           t.saldo_resultante
    FROM dbo.transaccion t
    INNER JOIN dbo.cuenta c  ON c.id_cuenta = t.id_cuenta
    INNER JOIN dbo.moneda m  ON m.id_moneda = c.id_moneda
    INNER JOIN dbo.tipo  ti  ON ti.id_tipo  = t.id_tipo
    INNER JOIN dbo.causa ca  ON ca.id_causa = t.id_causa
    WHERE t.id_cuenta = @id_cuenta
      AND t.fecha >= @fecha_inicio
      AND t.fecha <  DATEADD(DAY, 1, @fecha_fin)   -- incluye todo el ultimo dia
    ORDER BY t.fecha, t.id_transaccion;
END
GO

/* ---------- Actualizar y desactivar cuenta (API REST, proyecto 3) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_actualizar_cuenta
    @id_cuenta INT,
    @titular   NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.cuenta SET titular = @titular WHERE id_cuenta = @id_cuenta;
    SELECT @@ROWCOUNT AS filas_afectadas;
END
GO

CREATE OR ALTER PROCEDURE dbo.sp_desactivar_cuenta
    @id_cuenta INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.cuenta SET activa = 0 WHERE id_cuenta = @id_cuenta;
    SELECT @@ROWCOUNT AS filas_afectadas;
END
GO

/* ---------- Catalogos para listas desplegables (WebForms, proyecto 5) ---------- */
CREATE OR ALTER PROCEDURE dbo.sp_listar_catalogo
    @catalogo VARCHAR(20)   -- 'moneda', 'tipo' o 'causa'
AS
BEGIN
    SET NOCOUNT ON;

    IF @catalogo = 'moneda'
        SELECT id_moneda AS id, codigo + N' - ' + nombre AS nombre FROM dbo.moneda ORDER BY codigo;
    ELSE IF @catalogo = 'tipo'
        SELECT id_tipo AS id, nombre FROM dbo.tipo ORDER BY id_tipo;
    ELSE IF @catalogo = 'causa'
        SELECT id_causa AS id, descripcion AS nombre FROM dbo.causa ORDER BY descripcion;
    ELSE
        THROW 50020, 'Catalogo desconocido. Use moneda, tipo o causa.', 1;
END
GO

/* ---------- Cierre diario (Servicio de Windows, proyecto 7) ---------- */
-- Guarda el saldo de cada cuenta activa para el dia de hoy.
-- Se puede ejecutar muchas veces el mismo dia: no duplica filas.
CREATE OR ALTER PROCEDURE dbo.sp_cierre_diario
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @hoy DATE = CAST(SYSDATETIME() AS DATE);

    INSERT INTO dbo.cierre_diario (fecha, id_cuenta, saldo_cierre)
    SELECT @hoy, c.id_cuenta, c.saldo
    FROM dbo.cuenta c
    WHERE c.activa = 1
      AND NOT EXISTS (SELECT 1 FROM dbo.cierre_diario d
                      WHERE d.fecha = @hoy AND d.id_cuenta = c.id_cuenta);

    SELECT @@ROWCOUNT AS cuentas_procesadas;
END
GO

PRINT 'Script 2 terminado: stored procedures creados.';
GO
