using System.Collections.Generic;
using System.Data.SqlClient;
using System.ServiceModel;
using CuentaCorriente.Datos;

namespace CuentaCorriente.Wcf
{
    /// <summary>
    /// Implementacion del servicio. PerCall = una instancia nueva por cada llamada
    /// (el servicio no guarda estado entre llamadas).
    /// </summary>
    [ServiceBehavior(InstanceContextMode = InstanceContextMode.PerCall,
                     Namespace = "http://cuentacorriente.local/wcf")]
    public class CuentaService : ICuentaService
    {
        private readonly RepositorioCuentas _repo = new RepositorioCuentas();

        public Cuenta ConsultarSaldo(int idCuenta)
        {
            try
            {
                CuentaInfo c = _repo.ObtenerCuenta(idCuenta);
                if (c == null)
                    throw Falla(404, "La cuenta " + idCuenta + " no existe.");

                return new Cuenta
                {
                    IdCuenta = c.IdCuenta,
                    Numero = c.Numero,
                    Titular = c.Titular,
                    Moneda = c.Moneda,
                    Saldo = c.Saldo
                };
            }
            catch (SqlException ex)
            {
                throw Falla(ex.Number, ex.Message);
            }
        }

        public decimal RegistrarMovimiento(int idCuenta, string tipo, int idCausa, decimal monto, string descripcion)
        {
            int idTipo = (tipo ?? "").Trim().ToLowerInvariant() == "retiro"
                ? RepositorioCuentas.TipoRetiro
                : RepositorioCuentas.TipoDeposito;

            try
            {
                return _repo.RegistrarMovimiento(idCuenta, idTipo, idCausa, monto, descripcion);
            }
            catch (SqlException ex)
            {
                // Por ejemplo 50005 = "Saldo insuficiente."
                throw Falla(ex.Number, ex.Message);
            }
        }

        public List<Movimiento> ListarMovimientos(int idCuenta)
        {
            try
            {
                var lista = new List<Movimiento>();
                foreach (MovimientoInfo m in _repo.ListarMovimientos(idCuenta))
                {
                    lista.Add(new Movimiento
                    {
                        IdTransaccion = m.IdTransaccion,
                        Fecha = m.Fecha,
                        Tipo = m.Tipo,
                        Causa = m.Causa,
                        Monto = m.Monto,
                        SaldoResultante = m.SaldoResultante,
                        Descripcion = m.Descripcion
                    });
                }
                return lista;
            }
            catch (SqlException ex)
            {
                throw Falla(ex.Number, ex.Message);
            }
        }

        // Construye el error que viaja al cliente como SOAP Fault
        private static FaultException<ErrorServicio> Falla(int codigo, string mensaje)
        {
            return new FaultException<ErrorServicio>(
                new ErrorServicio { Codigo = codigo, Mensaje = mensaje },
                new FaultReason(mensaje));
        }
    }
}
