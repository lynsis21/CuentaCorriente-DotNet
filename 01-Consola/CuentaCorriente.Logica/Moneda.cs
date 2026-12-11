using System;

namespace CuentaCorriente.Logica
{
    /// <summary>Moneda en la que se maneja una cuenta (GTQ, USD...).</summary>
    public class Moneda
    {
        public string Codigo { get; }
        public string Nombre { get; }
        public string Simbolo { get; }

        public Moneda(string codigo, string nombre, string simbolo)
        {
            if (string.IsNullOrWhiteSpace(codigo))
                throw new ArgumentException("El código de la moneda es obligatorio.", nameof(codigo));

            Codigo = codigo.Trim().ToUpperInvariant();
            Nombre = nombre;
            Simbolo = simbolo;
        }

        // Monedas listas para usar
        public static readonly Moneda Quetzal = new Moneda("GTQ", "Quetzal", "Q");
        public static readonly Moneda Dolar = new Moneda("USD", "Dólar estadounidense", "$");

        public override string ToString()
        {
            return Codigo;
        }
    }
}
