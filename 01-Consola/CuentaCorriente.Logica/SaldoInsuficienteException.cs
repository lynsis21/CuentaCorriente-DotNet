using System;

namespace CuentaCorriente.Logica
{
    /// <summary>Se lanza cuando se intenta retirar más de lo que hay en la cuenta.</summary>
    public class SaldoInsuficienteException : Exception
    {
        public decimal SaldoActual { get; }
        public decimal MontoSolicitado { get; }

        public SaldoInsuficienteException(decimal saldoActual, decimal montoSolicitado)
            : base("Saldo insuficiente. Saldo actual: " + saldoActual.ToString("N2") +
                   ", monto solicitado: " + montoSolicitado.ToString("N2"))
        {
            SaldoActual = saldoActual;
            MontoSolicitado = montoSolicitado;
        }
    }
}
