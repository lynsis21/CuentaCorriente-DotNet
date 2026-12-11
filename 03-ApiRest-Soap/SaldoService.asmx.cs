using System.Web.Services;
using System.Web.Services.Protocols;
using CuentaCorriente.Datos;

namespace CuentaCorriente.Api
{
    /// <summary>
    /// Servicio SOAP (ASMX) que consulta el saldo de una cuenta.
    /// Abre /SaldoService.asmx?WSDL en el navegador para leer el contrato.
    /// </summary>
    [WebService(Namespace = "http://cuentacorriente.local/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    public class SaldoService : WebService
    {
        private readonly RepositorioCuentas _repo = new RepositorioCuentas();

        [WebMethod(Description = "Devuelve el saldo actual de una cuenta.")]
        public decimal ConsultarSaldo(int idCuenta)
        {
            CuentaInfo cuenta = _repo.ObtenerCuenta(idCuenta);

            if (cuenta == null)
            {
                // Esto viaja como <soap:Fault> en la respuesta. ClientFaultCode = "el error es del cliente".
                throw new SoapException(
                    "La cuenta " + idCuenta + " no existe.",
                    SoapException.ClientFaultCode);
            }

            return cuenta.Saldo;
        }
    }
}
