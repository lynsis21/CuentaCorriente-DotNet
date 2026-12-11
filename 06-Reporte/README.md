# Proyecto 6: Estado de cuenta en Reporting Services (SSRS)

## Qué hace

Un reporte de estado de cuenta con parámetros de fecha, publicado en el servidor de reportes.

`EstadoCuenta.rdl` ya trae lo de los pasos 2 a 5 de la guía:

- **Data Source** `CuentaCorriente`.
- **Dataset** `EstadoCuenta`, que llama al stored procedure `sp_estado_cuenta` con cuenta, fecha inicial y fecha final.
- **Dataset** `Cuentas`, que llena la lista desplegable del parámetro de cuenta.
- **Tablix** con fecha, causa, descripción, débito, crédito y saldo, más una fila de totales al pie.
- **Parámetros**: `IdCuenta` (lista desplegable), `FechaInicio` (por defecto, el primer día del mes) y `FechaFin` (por defecto, hoy).
- Pie de página con fecha de generación y número de página.

## Cómo usarlo

1. Ejecuta antes los scripts de `02-BaseDatos` (1, 2, 3 y 6).
2. Instala **SQL Server Reporting Services** y **Report Builder** (o la extensión *Reporting Services Projects* de Visual Studio).
   - Sirve la edición Developer de SQL Server, que es gratis.
3. Abre `EstadoCuenta.rdl` en Report Builder o Visual Studio.
4. Revisa el Data Source: el reporte usa `localhost\SQLEXPRESS`. Si tu SQL Server es otro, cambia la cadena de conexión.
5. Presiona **Run** (o **Vista previa**). Elige una cuenta y el rango de fechas.
   - Para ver movimientos, usa un rango que incluya la fecha en que ejecutaste el script `06_datos_de_prueba.sql`.

## Publicar en el Report Server (paso 7)

1. Abre el portal web: `http://localhost:8080/Reports` (en mi PC uso el puerto 8080 porque el 80 lo ocupa otro programa; con la configuración por defecto es `http://localhost/Reports`).
2. Crea una carpeta `CuentaCorriente`.
3. Dentro de la carpeta: **Upload file** → `EstadoCuenta.rdl`.
4. Abre el reporte y revisa que funcione.
   - Si el reporte pide credenciales del Data Source: *Manage → Data sources* y configura el acceso (usuario y contraseña, o Windows).
5. Desde Report Builder también puedes publicar con **File → Save As** y escribir la dirección del servidor.

## Exportar (paso 8)

En el visor del reporte, usa el botón **Export** y compara PDF, Excel y Word.
Anota qué cambia en cada uno:

| Formato | Cómo se ve | Para qué sirve |
|---|---|---|
| PDF | Idéntico a la pantalla, no se puede editar | Entregar o imprimir el estado de cuenta |
| Excel | Cada dato en su celda | Filtrar, sumar y hacer cálculos |
| Word | Texto y tabla editables | Ajustar o agregar texto antes de enviarlo |

## Suscripción por correo (paso 9)

1. En el portal, abre el menú del reporte → **Manage → Subscriptions → New subscription**.
2. Elige **Email**, destinatario, formato (PDF) y horario.
3. Debes configurar antes el correo del servidor en *Reporting Services Configuration Manager → E-Mail Settings*.
4. Para probar sin servidor de correo, usa una suscripción **Windows File Share** que guarde el PDF en una carpeta.

## Mostrar el reporte en la página WebForms (paso 10)

La carpeta `WebForms-ReportViewer` trae una página lista para el proyecto 5.

1. En `CuentaCorriente.Web` instala el paquete NuGet `Microsoft.ReportingServices.ReportViewerControl.WebForms`.
2. Copia `Reporte.aspx`, `Reporte.aspx.cs` y `Reporte.aspx.designer.cs` al proyecto.
3. Agrega el contenido de `appSettings.ejemplo.xml` al `Web.config`.
   - `ReportServerUrl` es la dirección del servicio (`http://localhost:8080/ReportServer`), no la del portal.
4. Agrega un enlace en el menú de `Site.Master`: `<a href="Reporte.aspx">Estado de cuenta</a>`.
5. Si el `Version=15.0.0.0` del `<%@ Register %>` no coincide con tu paquete, mira la versión en *Referencias* y corrígela.

## Pendiente (te lo dejo para practicar)

El paso 6 de la guía pide también un **segundo Tablix de tipo matriz** (movimientos por mes y tipo). Este reporte trae el Tablix de detalle con totales, pero la matriz no.

Para hacerlo:

1. Crea un stored procedure `sp_resumen_mensual` que devuelva año-mes, tipo y total por cuenta.
2. Agrega un dataset nuevo en Report Builder.
3. Inserta una **Matrix**: filas = mes, columnas = tipo, datos = suma del total.

## Conceptos practicados

Archivos `.rdl`, Data Source y Dataset, parámetros, Tablix, Report Server, suscripciones y exportación.

## Captura de pantalla

Reporte en la vista previa de Visual Studio:

![Reporte](../docs/reporte.png)

Reporte publicado en el servidor (`localhost:8080/Reports`):

![Reporte en el servidor](../docs/reporte-servidor.png)

Reporte exportado: [PDF](../docs/reporte-pdf.pdf), [Excel](../docs/reporte-excel.xlsx) y [Word](../docs/reporte-word.docx).
