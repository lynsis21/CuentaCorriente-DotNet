# Sistema de Cuenta Corriente en .NET

Sistema de **cuenta corriente bancaria** construido en siete proyectos encadenados con C# y SQL Server. Cada proyecto agrega una pieza, y todos trabajan sobre la misma base de datos.

Es un proyecto de práctica. Los datos son ficticios.

## Tecnologías

| Área | Tecnología |
|------|------------|
| Lenguaje | C# |
| Plataforma | .NET Framework 4.8 |
| Base de datos | SQL Server, T-SQL, stored procedures, transacciones, vistas, triggers, índices |
| Servicios web | ASP.NET Web API (REST), ASMX (SOAP), WCF |
| Web | ASP.NET WebForms |
| Reportes | SQL Server Reporting Services (SSRS) |
| Segundo plano | Servicio de Windows, Visor de eventos |
| Pruebas de API | Postman |

## Los siete proyectos

| # | Proyecto | Resumen |
|---|----------|---------|
| 1 | [Consola](#1-consola-en-c) | Lógica de cuentas en una aplicación de consola |
| 2 | [Base de datos](#2-base-de-datos-en-sql-server) | Tablas, procedimientos, vista, trigger e índices |
| 3 | [API REST y SOAP](#3-api-rest-y-servicio-soap) | La misma consulta de dos formas distintas |
| 4 | [WCF](#4-servicio-wcf) | Servicio con host y cliente, y dos bindings |
| 5 | [WebForms](#5-portal-web-con-webforms) | Portal para ver cuentas y registrar movimientos |
| 6 | [Reporte SSRS](#6-reporte-de-estado-de-cuenta-en-ssrs) | Estado de cuenta con parámetros de fecha |
| 7 | [Servicio de Windows](#7-servicio-de-windows) | Cierre diario de saldos en segundo plano |

La carpeta [`Compartido/CuentaCorriente.Datos`](Compartido/CuentaCorriente.Datos) es la capa de acceso a datos que usan los proyectos 3, 4, 5 y 7.

---

### 1. Consola en C#

Carpeta: [`01-Consola`](01-Consola)

Aplicación de consola en .NET Framework 4.8 que crea cuentas, registra depósitos y retiros, y muestra el saldo y los movimientos. Los datos viven en memoria.

**Lo que practiqué:** CLR, MSIL y JIT, assemblies (`.dll` y `.exe`), clases de la BCL (`List<T>`, `Dictionary<K,V>`, `Exception`) y reglas de negocio, como no permitir retiros mayores al saldo.

### 2. Base de datos en SQL Server

Carpeta: [`02-BaseDatos`](02-BaseDatos)

Siete scripts que crean la base de datos `CuentaCorriente`: tablas con llaves primarias y foráneas, procedimientos almacenados, una vista de estado de cuenta, un trigger de bitácora, un índice, datos de prueba, respaldo y restauración, y seguridad con login, usuario y rol de solo lectura.

El procedimiento `sp_registrar_movimiento` registra el movimiento dentro de una transacción: valida el saldo y, si algo falla, hace rollback.

**Lo que practiqué:** T-SQL, JOIN, GROUP BY y HAVING, stored procedures, vistas, triggers, índices, transacciones, manejo de errores, backups y seguridad.

### 3. API REST y servicio SOAP

Carpeta: [`03-ApiRest-Soap`](03-ApiRest-Soap)

Dos formas de consultar la misma cuenta: una **API REST** con ASP.NET Web API (JSON) y un **servicio SOAP** con ASMX (XML). Incluye la colección de Postman con las pruebas.

| Verbo | Ruta | Qué hace |
|-------|------|----------|
| GET | `/api/cuentas` | Lista las cuentas |
| GET | `/api/cuentas/{id}` | Devuelve una cuenta |
| POST | `/api/cuentas` | Crea una cuenta |
| POST | `/api/cuentas/{id}/movimientos` | Registra depósito o retiro |
| PUT | `/api/cuentas/{id}` | Cambia el titular |
| DELETE | `/api/cuentas/{id}` | Desactiva la cuenta |

**Lo que practiqué:** verbos HTTP, códigos de estado (200, 201, 204, 400, 404), servicios sin estado, la estructura de un mensaje SOAP (Envelope, Body, Fault), WSDL y la comparación entre REST y SOAP.

### 4. Servicio WCF

Carpeta: [`04-Wcf`](04-Wcf)

Un servicio WCF con las operaciones `ConsultarSaldo`, `RegistrarMovimiento` y `ListarMovimientos`, un **host** de consola y un **cliente** de consola que lo consume. Se expone con dos bindings, `basicHttpBinding` y `netTcpBinding`, y se midió la diferencia de tiempo entre ellos.

**Lo que practiqué:** el ABC de WCF (Address, Binding, Contract), atributos de contrato, hosting en consola e IIS, y la diferencia entre un binding HTTP y uno TCP.

### 5. Portal web con WebForms

Carpeta: [`05-WebForms`](05-WebForms)

Sitio ASP.NET WebForms donde se ven las cuentas y sus movimientos, y se puede registrar un depósito o un retiro. Todo pasa por los stored procedures del proyecto 2.

**Lo que practiqué:** Master Pages, ciclo de vida de la página, `ViewState` y PostBack, `Session` y `Cache`, controles de servidor (`GridView`, `Repeater`, `DropDownList`), validadores y `web.config`.

### 6. Reporte de estado de cuenta en SSRS

Carpeta: [`06-Reporte`](06-Reporte)

Un reporte `.rdl` que llama al procedimiento `sp_estado_cuenta` con la cuenta y un rango de fechas. Muestra fecha, causa, descripción, débito, crédito y saldo, con una fila de totales. Se publicó en un servidor de Reporting Services y se exportó a PDF, Excel y Word.

**Lo que practiqué:** Data Source y Dataset, parámetros, Tablix, publicación en el Report Server y exportación.

Reportes exportados: [PDF](docs/reporte-pdf.pdf) · [Excel](docs/reporte-excel.xlsx) · [Word](docs/reporte-word.docx)

### 7. Servicio de Windows

Carpeta: [`07-ServicioWindows`](07-ServicioWindows)

Un servicio de Windows que corre en segundo plano. Cada minuto ejecuta el **cierre diario**: guarda el saldo de cada cuenta activa en la tabla `cierre_diario`, sin duplicar filas si se ejecuta varias veces el mismo día. También hospeda el servicio WCF del proyecto 4 y escribe cada ejecución y cada error en el **Visor de eventos**.

**Lo que practiqué:** `ServiceBase`, instalación con `InstallUtil`, el Service Control Manager, tipos de inicio, cuenta de ejecución y permisos en SQL Server, y lectura de logs.

---

## Cómo ejecutarlo

**Requisitos**

- Windows 10 u 11.
- Visual Studio 2019 o superior, con las cargas de trabajo **Desarrollo de ASP.NET y web** y **Desarrollo de escritorio de .NET**, y los componentes de .NET Framework 4.8 y WCF.
- SQL Server (Developer o Express) y SQL Server Management Studio.
- Para el proyecto 6: SQL Server Reporting Services y Report Builder.
- Postman para probar el proyecto 3.

**Pasos**

1. Ejecuta los scripts de [`02-BaseDatos`](02-BaseDatos) en el orden que indica su README.
2. Si tu SQL Server no es `localhost`, cambia la cadena de conexión `CuentaCorriente` en cada `App.config` o `Web.config`. Con SQL Server Express suele ser `localhost\SQLEXPRESS`.
3. Abre cada proyecto en Visual Studio y ejecútalo. Cada carpeta explica cómo.
