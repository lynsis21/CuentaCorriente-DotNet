# Proyecto 2: Base de datos CuentaCorriente (SQL Server)

## Qué hace

Es la base de todo lo demás. Los proyectos 3 a 7 leen y escriben aquí.

Parte de tu práctica en Sybase (`wk_moneda`, `wk_tipo`, `wk_causa`, `wk_cuenta`, `wk_transaccion`).
Cambia el nombre (ya sin el prefijo `wk_`) y la sintaxis de T-SQL para SQL Server.

## Cómo ejecutarlo

Abre cada script en **SQL Server Management Studio** y ejecútalos en este orden:

| Script | Contenido |
|---|---|
| `01_crear_base_y_tablas.sql` | Base de datos, tablas con PK y FK, catálogos |
| `02_stored_procedures.sql` | `sp_crear_cuenta`, `sp_registrar_movimiento`, `sp_consultar_saldo` y otros |
| `03_vista_trigger_indices.sql` | Vista de estado de cuenta, bitácora con trigger, índice |
| `06_datos_de_prueba.sql` | Dos cuentas y varios movimientos |
| `04_backup_restore.sql` | Backup y restore (cambia la ruta) |
| `05_seguridad.sql` | Login, usuario y rol de solo lectura (cambia la contraseña) |
| `07_consultas_practica.sql` | JOIN, GROUP BY, HAVING |

Necesitas SQL Server 2016 SP1 o superior. Sirve la edición Express o Developer, ambas gratis.

## Mapa de la guía a los scripts

1. Tablas con llaves primarias y foráneas → script 1.
2. Stored procedures → script 2.
3. `BEGIN TRAN`, `COMMIT`, `ROLLBACK`, `TRY...CATCH` → dentro de `sp_registrar_movimiento`.
4. Vista del estado de cuenta → `vw_estado_cuenta`.
5. Trigger de bitácora → `trg_cuenta_bitacora`.
6. Índice y plan de ejecución → `IX_transaccion_cuenta_fecha` (instrucciones en el script 3).
7. Backup y restore → script 4.
8. Login, usuario y rol de solo lectura → script 5.

## Probar la transacción

```sql
-- Debe fallar con "Saldo insuficiente." y NO cambiar el saldo
EXEC dbo.sp_registrar_movimiento 1, 2, 1, 999999, N'Retiro imposible';
SELECT saldo FROM dbo.cuenta WHERE id_cuenta = 1;
```

## Conceptos practicados

T-SQL, JOINs, GROUP BY y HAVING, stored procedures, vistas, triggers, índices clustered y non-clustered,
transacciones, manejo de errores, backups y seguridad.

## Notas

- Los mensajes de error no llevan tildes a propósito, para evitar problemas de codificación.
- `UPDLOCK` en `sp_registrar_movimiento` evita que dos retiros simultáneos dejen la cuenta en negativo.
- La cadena de conexión que usan los otros proyectos está en cada `App.config` o `Web.config`.

## Captura de pantalla

Agrega aquí una captura del plan de ejecución antes y después del índice: `docs/plan-antes.png` y `docs/plan-despues.png`
