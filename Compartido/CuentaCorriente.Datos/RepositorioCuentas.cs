using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace CuentaCorriente.Datos
{
    /// <summary>
    /// Acceso a la base CuentaCorriente. Todo pasa por stored procedures
    /// y con parametros: nunca se concatena texto del usuario dentro del SQL.
    /// </summary>
    public class RepositorioCuentas
    {
        // Ids de los catalogos (ver 02-BaseDatos/01_crear_base_y_tablas.sql)
        public const int TipoDeposito = 1;
        public const int TipoRetiro = 2;

        private readonly string _cadenaConexion;

        /// <summary>
        /// Sin argumentos usa la cadena "CuentaCorriente" del App.config / Web.config del programa que lo llama.
        /// </summary>
        public RepositorioCuentas(string cadenaConexion = null)
        {
            if (string.IsNullOrWhiteSpace(cadenaConexion))
            {
                ConnectionStringSettings cs = ConfigurationManager.ConnectionStrings["CuentaCorriente"];
                if (cs == null)
                    throw new InvalidOperationException(
                        "Falta la cadena de conexion 'CuentaCorriente' en el archivo de configuracion.");
                cadenaConexion = cs.ConnectionString;
            }
            _cadenaConexion = cadenaConexion;
        }

        // ---------- Consultas ----------

        public List<CuentaInfo> ListarCuentas()
        {
            var lista = new List<CuentaInfo>();
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = Comando(cn, "dbo.sp_listar_cuentas"))
            {
                cn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        lista.Add(LeerCuenta(rd));
                }
            }
            return lista;
        }

        /// <summary>Devuelve la cuenta, o null si no existe.</summary>
        public CuentaInfo ObtenerCuenta(int idCuenta)
        {
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = Comando(cn, "dbo.sp_consultar_saldo"))
            {
                cmd.Parameters.Add("@id_cuenta", SqlDbType.Int).Value = idCuenta;
                cn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    if (!rd.Read()) return null;
                    return LeerCuenta(rd);
                }
            }
        }

        public List<MovimientoInfo> ListarMovimientos(int idCuenta, int maximo = 200)
        {
            var lista = new List<MovimientoInfo>();
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = Comando(cn, "dbo.sp_listar_movimientos"))
            {
                cmd.Parameters.Add("@id_cuenta", SqlDbType.Int).Value = idCuenta;
                cmd.Parameters.Add("@maximo", SqlDbType.Int).Value = maximo;
                cn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        lista.Add(new MovimientoInfo
                        {
                            IdTransaccion = rd.GetInt64(rd.GetOrdinal("id_transaccion")),
                            Fecha = rd.GetDateTime(rd.GetOrdinal("fecha")),
                            Tipo = rd.GetString(rd.GetOrdinal("tipo")),
                            Causa = rd.GetString(rd.GetOrdinal("causa")),
                            Monto = rd.GetDecimal(rd.GetOrdinal("monto")),
                            SaldoResultante = rd.GetDecimal(rd.GetOrdinal("saldo_resultante")),
                            Descripcion = rd.IsDBNull(rd.GetOrdinal("descripcion"))
                                ? "" : rd.GetString(rd.GetOrdinal("descripcion"))
                        });
                    }
                }
            }
            return lista;
        }

        /// <summary>Lista para llenar un DropDownList. catalogo = "moneda", "tipo" o "causa".</summary>
        public List<ItemCatalogo> ListarCatalogo(string catalogo)
        {
            var lista = new List<ItemCatalogo>();
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = Comando(cn, "dbo.sp_listar_catalogo"))
            {
                cmd.Parameters.Add("@catalogo", SqlDbType.VarChar, 20).Value = catalogo;
                cn.Open();
                using (SqlDataReader rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                        lista.Add(new ItemCatalogo { Id = rd.GetInt32(0), Nombre = rd.GetString(1) });
                }
            }
            return lista;
        }

        // ---------- Cambios ----------

        /// <summary>Crea la cuenta y devuelve su id.</summary>
        public int CrearCuenta(string numero, string titular, string codigoMoneda, decimal saldoInicial)
        {
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = Comando(cn, "dbo.sp_crear_cuenta"))
            {
                cmd.Parameters.Add("@numero", SqlDbType.VarChar, 20).Value = numero;
                cmd.Parameters.Add("@titular", SqlDbType.NVarChar, 100).Value = titular;
                cmd.Parameters.Add("@codigo_moneda", SqlDbType.Char, 3).Value = codigoMoneda;

                SqlParameter pSaldo = cmd.Parameters.Add("@saldo_inicial", SqlDbType.Decimal);
                pSaldo.Precision = 18; pSaldo.Scale = 2; pSaldo.Value = saldoInicial;

                SqlParameter pId = cmd.Parameters.Add("@id_cuenta", SqlDbType.Int);
                pId.Direction = ParameterDirection.Output;

                cn.Open();
                cmd.ExecuteNonQuery();
                return (int)pId.Value;
            }
        }

        /// <summary>Registra un deposito o retiro y devuelve el saldo resultante.</summary>
        public decimal RegistrarMovimiento(int idCuenta, int idTipo, int idCausa, decimal monto, string descripcion)
        {
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = Comando(cn, "dbo.sp_registrar_movimiento"))
            {
                cmd.Parameters.Add("@id_cuenta", SqlDbType.Int).Value = idCuenta;
                cmd.Parameters.Add("@id_tipo", SqlDbType.Int).Value = idTipo;
                cmd.Parameters.Add("@id_causa", SqlDbType.Int).Value = idCausa;

                SqlParameter pMonto = cmd.Parameters.Add("@monto", SqlDbType.Decimal);
                pMonto.Precision = 18; pMonto.Scale = 2; pMonto.Value = monto;

                cmd.Parameters.Add("@descripcion", SqlDbType.NVarChar, 200).Value =
                    (object)descripcion ?? DBNull.Value;

                cn.Open();
                return (decimal)cmd.ExecuteScalar();
            }
        }

        /// <summary>Cambia el titular. Devuelve false si la cuenta no existe.</summary>
        public bool ActualizarTitular(int idCuenta, string titular)
        {
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = Comando(cn, "dbo.sp_actualizar_cuenta"))
            {
                cmd.Parameters.Add("@id_cuenta", SqlDbType.Int).Value = idCuenta;
                cmd.Parameters.Add("@titular", SqlDbType.NVarChar, 100).Value = titular;
                cn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /// <summary>Desactiva la cuenta (no se borra, para conservar el historial).</summary>
        public bool DesactivarCuenta(int idCuenta)
        {
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = Comando(cn, "dbo.sp_desactivar_cuenta"))
            {
                cmd.Parameters.Add("@id_cuenta", SqlDbType.Int).Value = idCuenta;
                cn.Open();
                return (int)cmd.ExecuteScalar() > 0;
            }
        }

        /// <summary>Ejecuta el cierre diario y devuelve cuantas cuentas se procesaron.</summary>
        public int CierreDiario()
        {
            using (SqlConnection cn = new SqlConnection(_cadenaConexion))
            using (SqlCommand cmd = Comando(cn, "dbo.sp_cierre_diario"))
            {
                cn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // ---------- Ayudas ----------

        private static SqlCommand Comando(SqlConnection cn, string procedimiento)
        {
            return new SqlCommand(procedimiento, cn) { CommandType = CommandType.StoredProcedure };
        }

        private static CuentaInfo LeerCuenta(SqlDataReader rd)
        {
            return new CuentaInfo
            {
                IdCuenta = rd.GetInt32(rd.GetOrdinal("id_cuenta")),
                Numero = rd.GetString(rd.GetOrdinal("numero")),
                Titular = rd.GetString(rd.GetOrdinal("titular")),
                Moneda = rd.GetString(rd.GetOrdinal("moneda")).Trim(),
                Saldo = rd.GetDecimal(rd.GetOrdinal("saldo")),
                Activa = rd.GetBoolean(rd.GetOrdinal("activa"))
            };
        }
    }
}
