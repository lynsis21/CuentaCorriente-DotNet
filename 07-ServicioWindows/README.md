# Proyecto 7: Servicio de Windows de cierre y respaldo

## Qué hace

Un servicio de Windows que corre en segundo plano:

- Cada minuto ejecuta el **cierre diario**: guarda el saldo de cada cuenta activa en la tabla `cierre_diario`.
- Es seguro ejecutarlo muchas veces el mismo día: no duplica filas.
- **Hospeda el servicio WCF** del proyecto 4, dentro del mismo proceso.
- Escribe cada ejecución y cada error en el **Visor de eventos**.

## Archivos

- `Program.cs` — punto de entrada. Con F5 corre en modo consola; instalado, lo inicia el SCM.
- `ServicioDeCierre.cs` — hereda de `ServiceBase`: `OnStart`, `OnStop`, `Timer`, WCF y logs.
- `InstaladorServicio.cs` — cómo se registra en Windows (cuenta, tipo de inicio, nombre).
- `App.config` — intervalo, cadena de conexión y el ABC del WCF.
- `permisos_servicio.sql` — permisos en SQL Server para la cuenta del servicio.

## Cuidado

Prueba en **tu propia computadora**, nunca en un servidor de trabajo.

## Preparación

1. Ejecuta los scripts de `02-BaseDatos` (1, 2, 3 y 6).
2. Ejecuta `permisos_servicio.sql` **completo** (sin seleccionar nada): sin eso el servicio no puede entrar a SQL Server.
   - Si lo olvidas, el Visor de eventos muestra cada minuto `Login failed for user 'NT AUTHORITY\SYSTEM'`.
3. Cierra el Host de consola del proyecto 4 si está abierto (usan los mismos puertos).
4. Agrega a tu solución `Compartido/CuentaCorriente.Datos`, `04-Wcf/CuentaCorriente.Wcf` y este `.csproj`.

## Probarlo en modo consola (sin instalar)

1. Ejecuta Visual Studio **como Administrador**.
2. Presiona **F5**. Verás los mensajes del cierre en la consola.
3. Revisa en SSMS: `SELECT * FROM dbo.cierre_diario;`

## Instalarlo (paso 5)

1. Compila en **Release**.
2. Copia la carpeta `bin\Release\net48` a una ruta corta fuera de OneDrive, por ejemplo `C:\ServicioCierre\net48`.
   - Un servicio no debe vivir dentro de OneDrive: la ruta es larga y la carpeta se sincroniza.
3. Abre **Símbolo del sistema como Administrador**.
4. Instala con una de estas dos formas:

```bat
:: Forma 1: InstallUtil (tambien crea el origen del Visor de eventos)
"%windir%\Microsoft.NET\Framework64\v4.0.30319\InstallUtil.exe" C:\ServicioCierre\net48\CuentaCorriente.ServicioCierre.exe

:: Forma 2: sc create (ojo: el espacio despues del "=" es obligatorio)
sc create CuentaCorrienteCierre binPath= "C:\ruta\completa\CuentaCorriente.ServicioCierre.exe" start= auto
```

5. Ábrelo en `services.msc` o con la línea de comandos:

```bat
net start CuentaCorrienteCierre
net stop CuentaCorrienteCierre
```

6. Para desinstalar: `InstallUtil.exe /u C:\ServicioCierre\net48\CuentaCorriente.ServicioCierre.exe` o `sc delete CuentaCorrienteCierre`.

## Ver los logs (paso 4)

1. Abre el **Visor de eventos** (`eventvwr.msc`).
2. *Registros de Windows → Aplicación*.
3. Filtra por origen `CuentaCorrienteCierre`.

## Ejercicios de la guía

### Tipos de inicio (paso 6)

```bat
sc config CuentaCorrienteCierre start= auto
sc config CuentaCorrienteCierre start= demand
sc config CuentaCorrienteCierre start= disabled
```

- **Automático**: arranca con Windows.
- **Manual** (`demand`): solo si alguien lo inicia.
- **Deshabilitado**: no se puede iniciar. Prueba `net start` y mira el error.

Reinicia la computadora para ver la diferencia entre automático y manual.

### Cuenta de ejecución (paso 7)

1. En `services.msc` → clic derecho en el servicio → *Propiedades → Iniciar sesión*.
2. Cambia entre **Sistema local**, **Servicio de red** y una cuenta propia.
3. Reinicia el servicio y mira el Visor de eventos.
4. Si la nueva cuenta no tiene acceso a SQL Server, aparece un error de inicio de sesión. Es lo que debes observar.
   - Solución: crea el login para esa cuenta (hay un ejemplo en `permisos_servicio.sql`).

### Recuperación (paso 8)

1. En `App.config` pon `ProvocarFallo` en `true` y vuelve a compilar e instalar.
2. Configura la recuperación:

```bat
sc failure CuentaCorrienteCierre reset= 86400 actions= restart/5000/restart/5000/restart/5000
```

3. Inicia el servicio. En el primer cierre se cae a propósito.
4. Cinco segundos después Windows lo reinicia solo. Verás el aviso y el reinicio en el Visor de eventos.
5. Vuelve a poner `ProvocarFallo` en `false`.

### Dependencia con SQL Server (paso 9)

```bat
:: Instancia por defecto
sc config CuentaCorrienteCierre depend= MSSQLSERVER

:: Instancia SQL Express
sc config CuentaCorrienteCierre depend= MSSQL$SQLEXPRESS
```

Así Windows inicia SQL Server antes que este servicio. Mira la pestaña *Dependencias* en `services.msc`.

### WCF dentro del servicio (paso 10)

1. Con el servicio corriendo, abre `http://localhost:8733/CuentaService?wsdl`.
2. Ejecuta el cliente del proyecto 4: ahora habla con este servicio, no con el Host de consola.

## Conceptos practicados

`ServiceBase`, SCM (Service Control Manager), tipos de inicio, cuenta de ejecución, recuperación, dependencias y logs.

## Captura de pantalla

Servicio en `services.msc`:

![Servicio](../docs/servicio.png)

Visor de eventos con los mensajes del cierre:

![Visor de eventos](../docs/visor-eventos.png)
