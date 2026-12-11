# Proyecto 4: Servicio WCF de Cuenta Corriente

## Qué hace

Un servicio WCF que expone las operaciones del sistema:

- `ConsultarSaldo`
- `RegistrarMovimiento`
- `ListarMovimientos`

Incluye un host de consola y un cliente de consola que lo consume.

## Estructura

- `CuentaCorriente.Wcf` — WCF Service Library: contrato, clases de datos e implementación.
- `CuentaCorriente.Wcf.Host` — consola que hospeda el servicio (self-hosting).
- `CuentaCorriente.Wcf.Cliente` — consola que llama al servicio con dos bindings.
- `Hospedaje-IIS` — `.svc` y `Web.config` para hospedarlo en IIS.

## Cómo ejecutarlo

1. Ejecuta antes los scripts de `02-BaseDatos` (1, 2, 3 y 6).
2. Abre Visual Studio **como Administrador** (HTTP en un puerto necesita permiso).
3. Crea una solución y agrega estos `.csproj`:
   - `Compartido/CuentaCorriente.Datos`
   - los tres de esta carpeta
4. Pon `CuentaCorriente.Wcf.Host` como proyecto de inicio y presiona **Ctrl+F5**. Déjalo abierto.
5. Abre `http://localhost:8733/CuentaService?wsdl` en el navegador: ahí está el WSDL.
6. Clic derecho en `CuentaCorriente.Wcf.Cliente` → *Debug → Start new instance*.

## El ABC de WCF (lo más preguntado)

Cada endpoint se define con tres cosas. Están en `CuentaCorriente.Wcf.Host/App.config`.

| Letra | Significa | En este servicio |
|---|---|---|
| **A** | Address: dónde está | `http://localhost:8733/CuentaService` y `net.tcp://localhost:8734/CuentaService` |
| **B** | Binding: cómo se comunica | `basicHttpBinding` y `netTcpBinding` |
| **C** | Contract: qué ofrece | `ICuentaService` |

Frase para la entrevista: *"Mi Address era `http://localhost:8733/CuentaService`, mi Binding era `basicHttpBinding` y mi Contract era `ICuentaService`."*

## Atributos clave

- `[ServiceContract]` y `[OperationContract]` en `ICuentaService.cs`.
- `[DataContract]` y `[DataMember]` en `Contratos.cs`.
- `[FaultContract]`: el servicio devuelve errores tipados (`ErrorServicio`).
- `[ServiceBehavior(InstanceContextMode.PerCall)]` en `CuentaService.cs`.

## basicHttpBinding contra netTcpBinding

El cliente llama 50 veces con cada uno y muestra el tiempo.

| | basicHttpBinding | netTcpBinding |
|---|---|---|
| Transporte | HTTP | TCP |
| Mensaje | SOAP en texto | SOAP en binario |
| Interoperable (Java, PHP...) | Sí | No, solo .NET |
| Tiempo de 50 llamadas | 40 ms | 22 ms |

netTcpBinding fue más rápido porque envía los datos en binario. La primera ejecución dio 75 ms y 23 ms: la primera llamada siempre es más lenta porque .NET prepara las conexiones.

## Hospedar en IIS

1. En IIS crea una aplicación (por ejemplo `CuentaService`) que apunte a una carpeta.
2. Copia a esa carpeta: `CuentaService.svc` y `Web.config` (de `Hospedaje-IIS`).
3. Crea una subcarpeta `bin` y copia dentro `CuentaCorriente.Wcf.dll` y `CuentaCorriente.Datos.dll`.
4. Abre `http://localhost/CuentaService/CuentaService.svc` y debe mostrar la página del servicio.
5. Si IIS no reconoce `.svc`: *Panel de control → Activar o desactivar características de Windows → .NET Framework 4.8 Advanced Services → WCF Services → HTTP Activation*.
6. El usuario del Application Pool debe tener acceso a SQL Server (en el proyecto 7 lo hospedas también en un Windows Service).

## Agregar el cliente con "Add Service Reference" (alternativa)

El cliente de esta carpeta usa `ChannelFactory` con el contrato compartido. Para ver la otra forma:

1. Con el host corriendo, en un proyecto nuevo: clic derecho en *References* → *Add Service Reference*.
2. Dirección: `http://localhost:8733/CuentaService`.
3. Visual Studio genera un proxy. Compara el código generado con el contrato original.

## Comparar con el ASMX del proyecto 3

Abre ambos WSDL y compara:

- `types` y `portType`: WCF usa `[DataContract]`, ASMX usa el tipo .NET directo.
- Cantidad de bindings: WCF puede exponer varios endpoints; el ASMX uno solo.
- Errores: `FaultContract` contra `SoapException`.

## Conceptos practicados

El ABC, atributos de contrato, bindings, hosting (consola, IIS y, en el proyecto 7, Windows Service).

## Captura de pantalla

Host con los tres endpoints (basicHttp, netTcp y mex):

![Host WCF](../docs/wcf-host.png)

Cliente probando los dos bindings:

![Cliente WCF](../docs/wcf-cliente.png)
