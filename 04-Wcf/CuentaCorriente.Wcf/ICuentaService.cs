using System.Collections.Generic;
using System.ServiceModel;

namespace CuentaCorriente.Wcf
{
    /// <summary>
    /// CONTRACT (la "C" del ABC): que operaciones ofrece el servicio.
    /// </summary>
    [ServiceContract(Namespace = "http://cuentacorriente.local/wcf")]
    public interface ICuentaService
    {
        [OperationContract]
        [FaultContract(typeof(ErrorServicio))]
        Cuenta ConsultarSaldo(int idCuenta);

        /// <param name="tipo">"deposito" o "retiro"</param>
        /// <returns>El saldo resultante.</returns>
        [OperationContract]
        [FaultContract(typeof(ErrorServicio))]
        decimal RegistrarMovimiento(int idCuenta, string tipo, int idCausa, decimal monto, string descripcion);

        [OperationContract]
        [FaultContract(typeof(ErrorServicio))]
        List<Movimiento> ListarMovimientos(int idCuenta);
    }
}
