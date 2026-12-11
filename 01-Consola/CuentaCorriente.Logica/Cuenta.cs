using System;
using System.Collections.Generic;

namespace CuentaCorriente.Logica
{
    /// <summary>Cuenta corriente con su saldo y su historial de movimientos.</summary>
    public class Cuenta
    {
        private readonly List<Transaccion> _movimientos = new List<Transaccion>();

        public string Numero { get; }
        public string Titular { get; }
        public Moneda Moneda { get; }

        // private set: solo la propia cuenta puede cambiar su saldo
        public decimal Saldo { get; private set; }

        public IReadOnlyList<Transaccion> Movimientos
        {
            get { return _movimientos.AsReadOnly(); }
        }

        public Cuenta(string numero, string titular, Moneda moneda, decimal saldoInicial = 0m)
        {
            if (string.IsNullOrWhiteSpace(numero))
                throw new ArgumentException("El número de cuenta es obligatorio.", nameof(numero));
            if (string.IsNullOrWhiteSpace(titular))
                throw new ArgumentException("El titular es obligatorio.", nameof(titular));
            if (moneda == null)
                throw new ArgumentNullException(nameof(moneda));
            if (saldoInicial < 0)
                throw new ArgumentException("El saldo inicial no puede ser negativo.", nameof(saldoInicial));

            Numero = numero;
            Titular = titular.Trim();
            Moneda = moneda;

            if (saldoInicial > 0)
                Depositar(saldoInicial, "Saldo inicial");
        }

        public void Depositar(decimal monto, string descripcion = "")
        {
            ValidarMonto(monto);
            Saldo += monto;
            _movimientos.Add(new Transaccion(TipoMovimiento.Deposito, monto, descripcion, Saldo));
        }

        public void Retirar(decimal monto, string descripcion = "")
        {
            ValidarMonto(monto);

            // Regla de negocio: no se puede retirar más del saldo
            if (monto > Saldo)
                throw new SaldoInsuficienteException(Saldo, monto);

            Saldo -= monto;
            _movimientos.Add(new Transaccion(TipoMovimiento.Retiro, monto, descripcion, Saldo));
        }

        private static void ValidarMonto(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto debe ser mayor a cero.", nameof(monto));
        }
    }
}
