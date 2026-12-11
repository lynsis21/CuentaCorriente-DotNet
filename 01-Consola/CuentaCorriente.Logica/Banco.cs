using System;
using System.Collections.Generic;
using System.Linq;

namespace CuentaCorriente.Logica
{
    /// <summary>Guarda las cuentas en memoria. En el proyecto 2 esto pasa a SQL Server.</summary>
    public class Banco
    {
        private readonly Dictionary<string, Cuenta> _cuentas =
            new Dictionary<string, Cuenta>(StringComparer.OrdinalIgnoreCase);

        private int _siguiente = 1;

        public IEnumerable<Cuenta> Cuentas
        {
            get { return _cuentas.Values.OrderBy(c => c.Numero); }
        }

        public Cuenta CrearCuenta(string titular, Moneda moneda, decimal saldoInicial = 0m)
        {
            string numero = "CC-" + _siguiente.ToString("0000");

            // Si los datos son malos, aquí se lanza el error y NO se gasta el número
            var cuenta = new Cuenta(numero, titular, moneda, saldoInicial);

            _cuentas.Add(numero, cuenta);
            _siguiente++;
            return cuenta;
        }

        /// <summary>Devuelve la cuenta o null si no existe.</summary>
        public Cuenta Buscar(string numero)
        {
            Cuenta cuenta;
            return _cuentas.TryGetValue((numero ?? "").Trim(), out cuenta) ? cuenta : null;
        }
    }
}
