using System;
using System.Runtime.Serialization;

namespace CuentaCorriente.Wcf
{
    // [DataContract] y [DataMember] indican que datos viajan entre cliente y servicio.
    // Lo que no lleva [DataMember] NO se envia.

    [DataContract(Namespace = "http://cuentacorriente.local/wcf")]
    public class Cuenta
    {
        [DataMember] public int IdCuenta { get; set; }
        [DataMember] public string Numero { get; set; }
        [DataMember] public string Titular { get; set; }
        [DataMember] public string Moneda { get; set; }
        [DataMember] public decimal Saldo { get; set; }
    }

    [DataContract(Namespace = "http://cuentacorriente.local/wcf")]
    public class Movimiento
    {
        [DataMember] public long IdTransaccion { get; set; }
        [DataMember] public DateTime Fecha { get; set; }
        [DataMember] public string Tipo { get; set; }
        [DataMember] public string Causa { get; set; }
        [DataMember] public decimal Monto { get; set; }
        [DataMember] public decimal SaldoResultante { get; set; }
        [DataMember] public string Descripcion { get; set; }
    }

    /// <summary>Detalle del error que el servicio manda al cliente (FaultContract).</summary>
    [DataContract(Namespace = "http://cuentacorriente.local/wcf")]
    public class ErrorServicio
    {
        [DataMember] public int Codigo { get; set; }
        [DataMember] public string Mensaje { get; set; }
    }
}
