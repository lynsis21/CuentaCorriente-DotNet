# Proyecto 5: Portal WebForms de movimientos

## Qué hace

Un sitio ASP.NET WebForms donde:

- Se ven las cuentas y sus movimientos.
- Se puede registrar un depósito o retiro.

Todo pasa por los stored procedures del proyecto 2.

## Páginas

| Página | Qué muestra | Conceptos |
|---|---|---|
| `Site.Master` | Encabezado y menú compartido, usuario de la sesión | Master Page, `Session` |
| `Default.aspx` | Guarda el usuario | `Session`, validadores |
| `Cuentas.aspx` | `GridView` de cuentas, filtro de moneda y `Repeater` con resumen de saldos | `GridView`, `Repeater`, `Cache` |
| `Movimientos.aspx` | Lista desplegable de cuentas y `GridView` de movimientos | Ciclo de vida, `ViewState`, `Trace` |
| `NuevoMovimiento.aspx` | `TextBox`, `DropDownList` y botón que llama a `sp_registrar_movimiento` | Controles de servidor, validadores |
| `CatalogoCache.cs` | Guarda monedas, tipos y causas en `Cache` por 10 minutos | `Cache` |

## Cómo armar el proyecto en Visual Studio

1. Ejecuta antes los scripts de `02-BaseDatos` (1, 2, 3 y 6).
2. **Crear proyecto → ASP.NET Web Application (.NET Framework)** → plantilla **Empty** y marca **Web Forms**.
   - Nómbralo `CuentaCorriente.Web` (el namespace de los archivos es `CuentaCorriente.Web`).
3. Agrega `Compartido/CuentaCorriente.Datos/CuentaCorriente.Datos.csproj` a la solución y referéncialo desde el proyecto web.
4. Copia a la carpeta del proyecto estos archivos y, en Visual Studio, agrégalos con *Add → Existing Item* **seleccionándolos todos a la vez** (así quedan anidados el `.aspx`, su `.cs` y su `.designer.cs`):
   - `Site.Master`, `Site.Master.cs`, `Site.Master.designer.cs`
   - `Default.aspx` y sus dos `.cs`
   - `Cuentas.aspx`, `Movimientos.aspx`, `NuevoMovimiento.aspx` y sus dos `.cs` cada uno
   - `CatalogoCache.cs`
5. Mezcla `Web.config.ejemplo` con tu `Web.config` (cadena de conexión y sesión).
6. Pon `Default.aspx` como página de inicio y presiona **F5**.

Si la plantilla ya creó un `Site.Master` o un `Default.aspx`, reemplázalos por estos.

Si Visual Studio se queja de los `.designer.cs`, bórralos: se regeneran solos al abrir cada `.aspx` en la vista Diseño y guardar.

## Seguridad

Todas las consultas usan **parámetros** (los hace `CuentaCorriente.Datos`). Nunca se concatena texto del usuario dentro del SQL.

## Ejercicios de la guía

### Ciclo de vida

1. Abre `Movimientos.aspx`. Al final de la página aparece la tabla **Trace Information**.
2. Busca la categoría "Ciclo de vida": Init → Load → PreRender.
3. Cambia de cuenta (PostBack) y mira cómo cambia: aparece el evento de control entre Load y PreRender.
4. El Unload solo se ve en la ventana **Output** de Visual Studio (modo Debug).

### ViewState

1. En `Movimientos.aspx` marca y desmarca "Guardar la grilla en ViewState".
2. Mira la línea "Tamaño de la petición recibida" después de cambiar de cuenta.
3. Con `ViewState` activo, el POST es más grande porque lleva todo el contenido de la grilla.
4. Anota los dos tamaños:
   - Con ViewState: _____ bytes
   - Sin ViewState: _____ bytes
5. También puedes ver el `__VIEWSTATE` en *Ver código fuente* del navegador.

### Session y Cache

- `Session`: es de **un usuario**. Se llena en `Default.aspx` y se lee en la Master.
- `Cache`: es **compartida por todos**. Guarda las monedas, tipos y causas.
- Prueba: cambia una moneda en la base y mira que la lista tarda hasta 10 minutos en actualizarse.

## Conceptos practicados

Ciclo de vida, ViewState, PostBack, code-behind, controles de servidor, Master Pages, formas de guardar estado y `web.config`.

## Captura de pantalla

Agrega aquí capturas de `Cuentas.aspx` y de `Movimientos.aspx` con el Trace: `docs/webforms-cuentas.png` y `docs/webforms-trace.png`
