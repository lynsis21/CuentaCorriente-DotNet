using System;

namespace CuentaCorriente.Logica
{
    public enum TipoMovimiento
    {
        Deposito,
        Retiro
    }

    /// <summary>Un movimiento ya registrado en una cuenta. No se modifica después de creado.</summary>
    public class Transaccion
    {
        public DateTime Fecha { get; }
        public TipoMovimiento Tipo { get; }
        public decimal Monto { get; }
        public string Descripcion { get; }
        public decimal SaldoResultante { get; }

        public Transaccion(TipoMovimiento tipo, decimal monto, string descripcion, decimal saldoResultante)
        {
            Fecha = DateTime.Now;
            Tipo = tipo;
            Monto = monto;
            Descripcion = descripcion;
            SaldoResultante = saldoResultante;
        }
    }
}
