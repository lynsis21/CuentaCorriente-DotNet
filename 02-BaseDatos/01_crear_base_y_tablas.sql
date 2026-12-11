/* =====================================================================
   PROYECTO 2 - Base de datos CuentaCorriente (SQL Server)
   Script 1: base de datos, tablas y datos iniciales
   Ejecutar en SQL Server Management Studio (SSMS).
   ===================================================================== */

USE master;
GO

IF DB_ID(N'CuentaCorriente') IS NULL
    CREATE DATABASE CuentaCorriente;
GO

USE CuentaCorriente;
GO

/* ---------- Catalogos ---------- */

CREATE TABLE dbo.moneda (
    id_moneda   INT IDENTITY(1,1) CONSTRAINT PK_moneda PRIMARY KEY,
    codigo      CHAR(3)       NOT NULL CONSTRAINT UQ_moneda_codigo UNIQUE,
    nombre      NVARCHAR(50)  NOT NULL,
    simbolo     NVARCHAR(5)   NOT NULL
);
GO

CREATE TABLE dbo.tipo (
    id_tipo     INT IDENTITY(1,1) CONSTRAINT PK_tipo PRIMARY KEY,
    nombre      NVARCHAR(30)  NOT NULL CONSTRAINT UQ_tipo_nombre UNIQUE,
    signo       SMALLINT      NOT NULL CONSTRAINT CK_tipo_signo CHECK (signo IN (-1, 1))
);
GO

CREATE TABLE dbo.causa (
    id_causa    INT IDENTITY(1,1) CONSTRAINT PK_causa PRIMARY KEY,
    descripcion NVARCHAR(60)  NOT NULL CONSTRAINT UQ_causa_desc UNIQUE
);
GO

/* ---------- Cuenta ---------- */

CREATE TABLE dbo.cuenta (
    id_cuenta       INT IDENTITY(1,1) CONSTRAINT PK_cuenta PRIMARY KEY,
    numero          VARCHAR(20)    NOT NULL CONSTRAINT UQ_cuenta_numero UNIQUE,
    titular         NVARCHAR(100)  NOT NULL,
    id_moneda       INT            NOT NULL
                    CONSTRAINT FK_cuenta_moneda REFERENCES dbo.moneda (id_moneda),
    saldo           DECIMAL(18,2)  NOT NULL CONSTRAINT DF_cuenta_saldo DEFAULT (0)
                    CONSTRAINT CK_cuenta_saldo CHECK (saldo >= 0),
    activa          BIT            NOT NULL CONSTRAINT DF_cuenta_activa DEFAULT (1),
    fecha_creacion  DATETIME2(0)   NOT NULL CONSTRAINT DF_cuenta_fecha DEFAULT (SYSDATETIME())
);
GO

/* ---------- Transaccion ---------- */

CREATE TABLE dbo.transaccion (
    id_transaccion   BIGINT IDENTITY(1,1) CONSTRAINT PK_transaccion PRIMARY KEY,
    id_cuenta        INT            NOT NULL
                     CONSTRAINT FK_transaccion_cuenta REFERENCES dbo.cuenta (id_cuenta),
    id_tipo          INT            NOT NULL
                     CONSTRAINT FK_transaccion_tipo REFERENCES dbo.tipo (id_tipo),
    id_causa         INT            NOT NULL
                     CONSTRAINT FK_transaccion_causa REFERENCES dbo.causa (id_causa),
    monto            DECIMAL(18,2)  NOT NULL CONSTRAINT CK_transaccion_monto CHECK (monto > 0),
    saldo_resultante DECIMAL(18,2)  NOT NULL,
    fecha            DATETIME2(0)   NOT NULL CONSTRAINT DF_transaccion_fecha DEFAULT (SYSDATETIME()),
    descripcion      NVARCHAR(200)  NULL
);
GO

/* ---------- Cierre diario (lo usa el Servicio de Windows, proyecto 7) ---------- */

CREATE TABLE dbo.cierre_diario (
    id_cierre    INT IDENTITY(1,1) CONSTRAINT PK_cierre_diario PRIMARY KEY,
    fecha        DATE           NOT NULL,
    id_cuenta    INT            NOT NULL
                 CONSTRAINT FK_cierre_cuenta REFERENCES dbo.cuenta (id_cuenta),
    saldo_cierre DECIMAL(18,2)  NOT NULL,
    creado       DATETIME2(0)   NOT NULL CONSTRAINT DF_cierre_creado DEFAULT (SYSDATETIME()),
    CONSTRAINT UQ_cierre_fecha_cuenta UNIQUE (fecha, id_cuenta)
);
GO

/* ---------- Datos iniciales ---------- */

INSERT INTO dbo.moneda (codigo, nombre, simbolo) VALUES
    ('GTQ', N'Quetzal', N'Q'),
    ('USD', N'Dolar estadounidense', N'$');

-- IMPORTANTE: el orden de estos INSERT define los id (1 = Deposito, 2 = Retiro)
INSERT INTO dbo.tipo (nombre, signo) VALUES
    (N'Deposito',  1),
    (N'Retiro',   -1);

INSERT INTO dbo.causa (descripcion) VALUES
    (N'Efectivo'),
    (N'Transferencia'),
    (N'Cheque'),
    (N'Pago de servicio'),
    (N'Ajuste');
GO

PRINT 'Script 1 terminado: tablas y catalogos creados.';
GO
