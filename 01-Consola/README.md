# Proyecto 1: Consola de Cuenta Corriente (.NET y C#)

## Qué hace

App de consola en **.NET Framework 4.8** que:

- Crea cuentas.
- Registra depósitos y retiros.
- Muestra el saldo y los movimientos.

Los datos viven en memoria (clase `Banco`). En el proyecto 2 pasan a SQL Server.

## Estructura

- `CuentaCorriente.Logica` — Class Library (genera `CuentaCorriente.Logica.dll`). Aquí está toda la lógica.
  - `Moneda`, `Cuenta`, `Transaccion`, `Banco`, `SaldoInsuficienteException`.
- `CuentaCorriente.Consola` — el menú (genera `CuentaCorriente.Consola.exe`).

## Cómo ejecutarlo

1. Abre Visual Studio 2019 o 2022 (con la carga de trabajo ".NET desktop development").
2. Crea una solución vacía en esta carpeta y agrega los dos `.csproj`.
   - O desde una terminal: `dotnet new sln -n CuentaCorriente.Consola` y luego `dotnet sln add` para cada `.csproj`.
3. Marca `CuentaCorriente.Consola` como proyecto de inicio y presiona **F5**.

## Regla de negocio

No se puede retirar más del saldo. `Cuenta.Retirar` lanza `SaldoInsuficienteException`.

## Ver el MSIL (paso 5 de la guía)

1. Compila el proyecto.
2. Abre **Developer Command Prompt** de Visual Studio.
3. Ejecuta: `ildasm CuentaCorriente.Logica\bin\Debug\net48\CuentaCorriente.Logica.dll`
4. Abre `Cuenta` y haz doble clic en `Retirar` para ver el MSIL.
   - Alternativa gratuita: dotPeek (JetBrains) o ILSpy.

## Conceptos practicados

- **CLR**: ejecuta tu programa y administra la memoria.
- **MSIL**: el lenguaje intermedio que ves en ildasm.
- **JIT**: convierte el MSIL a código de máquina al ejecutar.
- **Assembly**: `.dll` (librería) y `.exe` (programa).
- **BCL**: `List<T>`, `Dictionary<K,V>`, `Console`, `Exception`.

## Reto extra: pasarlo a .NET 8

1. Crea los mismos dos proyectos con `dotnet new classlib` y `dotnet new console` usando `net8.0`.
2. Copia los `.cs`.
3. Anota qué cambia. Pistas:
   - Ya no hay `Console.OutputEncoding` obligatorio para tildes.
   - El `.csproj` y el modelo de ejecución.
   - Nullable reference types.
   - Funciona en Linux y macOS.

## Captura de pantalla

Agrega aquí una captura de la consola funcionando: `docs/consola.png`
