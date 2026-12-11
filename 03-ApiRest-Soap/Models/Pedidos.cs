using System.ComponentModel.DataAnnotations;

namespace CuentaCorriente.Api.Models
{
    // Estas clases definen el JSON que recibe la API. Los atributos [Required], [Range]...
    // hacen que ModelState.IsValid sea false si el cliente manda datos incorrectos (-> 400).

    public class NuevaCuentaRequest
    {
        [Required, StringLength(20)]
        public string Numero { get; set; }

        [Required, StringLength(100)]
        public string Titular { get; set; }

        [Required, StringLength(3, MinimumLength = 3)]
        public string Moneda { get; set; }          // "GTQ" o "USD"

        [Range(0, 999999999)]
        public decimal SaldoInicial { get; set; }
    }

    public class NuevoMovimientoRequest
    {
        [Required]
        public string Tipo { get; set; }            // "deposito" o "retiro"

        [Range(1, 5)]
        public int IdCausa { get; set; }            // 1 Efectivo, 2 Transferencia, 3 Cheque, 4 Pago de servicio, 5 Ajuste

        [Range(0.01, 999999999)]
        public decimal Monto { get; set; }

        [StringLength(200)]
        public string Descripcion { get; set; }
    }

    public class ActualizarCuentaRequest
    {
        [Required, StringLength(100)]
        public string Titular { get; set; }
    }
}
