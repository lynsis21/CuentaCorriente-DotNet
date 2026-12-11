# CuentaCorriente

Un solo sistema de **cuenta corriente** construido en siete etapas, para practicar .NET y SQL Server.

Cada carpeta agrega una pieza al sistema. Al final tienes un proyecto completo, no siete ejercicios sueltos.

## Las siete piezas

| Orden | Carpeta | Tema | Pieza que agrega |
|---|---|---|---|
| 1 | [`01-Consola`](01-Consola) | .NET y C# | Lógica de cuentas en una app de consola |
| 2 | [`02-BaseDatos`](02-BaseDatos) | SQL Server | Base de datos con stored procedures y transacciones |
| 3 | [`03-ApiRest-Soap`](03-ApiRest-Soap) | Web Services | API REST y un servicio SOAP de consulta de saldo |
| 4 | [`04-Wcf`](04-Wcf) | WCF | Servicio con Address, Binding y Contract |
| 5 | [`05-WebForms`](05-WebForms) | WebForms | Pantalla web con GridView para ver movimientos |
| 6 | [`06-Reporte`](06-Reporte) | Reporting Services | Estado de cuenta con parámetro de fecha |
| 7 | [`07-ServicioWindows`](07-ServicioWindows) | Servicios de Windows | Proceso en segundo plano que hace el cierre diario |

`Compartido/CuentaCorriente.Datos` es la capa de acceso a datos que usan los proyectos 3, 4, 5 y 7.

## Requisitos

- Windows 10 u 11.
- Visual Studio 2019 o 2022, con estas cargas de trabajo:
  - **ASP.NET y desarrollo web**
  - **Desarrollo de escritorio con .NET**
- .NET Framework 4.8.
- SQL Server 2016 SP1 o superior y SQL Server Management Studio (la edición Developer o Express es gratis).
- Para el proyecto 6: SQL Server Reporting Services y Report Builder.
- Postman (proyecto 3).

## Cómo empezar

1. Ejecuta los scripts de [`02-BaseDatos`](02-BaseDatos) en el orden que indica su README.
2. Si tu SQL Server no es `localhost`, cambia la cadena de conexión `CuentaCorriente` en cada `App.config` o `Web.config`.
3. Sigue las carpetas en orden. Termina una antes de pasar a la siguiente.
4. En cada carpeta: lee su `README.md`, ejecútala y agrega la captura de pantalla.

## Cómo subirlo a GitHub

Crea un repositorio vacío llamado `CuentaCorriente` en GitHub y luego, en esta carpeta:

```bash
git init
git branch -M main
git remote add origin https://github.com/TU_USUARIO/CuentaCorriente.git
```

Haz un commit por proyecto, para que se vea tu avance real:

```bash
git add .gitignore README.md Compartido 01-Consola
git commit -m "Proyecto 1: consola de cuenta corriente en C#"

git add 02-BaseDatos
git commit -m "Proyecto 2: base de datos con stored procedures, vista, trigger e indice"

git add 03-ApiRest-Soap
git commit -m "Proyecto 3: API REST y servicio SOAP"

git add 04-Wcf
git commit -m "Proyecto 4: servicio WCF con dos bindings"

git add 05-WebForms
git commit -m "Proyecto 5: portal WebForms"

git add 06-Reporte
git commit -m "Proyecto 6: reporte de estado de cuenta en SSRS"

git add 07-ServicioWindows
git commit -m "Proyecto 7: servicio de Windows con cierre diario"

git push -u origin main
```

## Antes de poner cada tecnología en el CV

Agrega la tecnología a tu CV **solo después de ejecutarla y entenderla**.

Para cada proyecto, comprueba que puedes:

1. Ejecutarlo en tu computadora.
2. Explicar en un minuto qué problema resuelve.
3. Explicar con tus palabras el código principal (por ejemplo, `sp_registrar_movimiento` o el ABC de WCF).
4. Mostrar la captura de pantalla en su README.

El texto sugerido para el CV está en [`CV_texto.md`](CV_texto.md).

## Seguridad

- No subas contraseñas reales. El script `02-BaseDatos/05_seguridad.sql` trae una contraseña de ejemplo: cámbiala.
- Las cadenas de conexión usan la autenticación de Windows, así que no llevan contraseña.
