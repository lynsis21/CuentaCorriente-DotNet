using System;
using System.Globalization;
using System.Text;
using CuentaCorriente.Logica;

namespace CuentaCorriente.Consola
{
    internal class Program
    {
        private static readonly Banco banco = new Banco();

        private static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            // Datos de ejemplo para no empezar vacío
            banco.CrearCuenta("Job Sis", Moneda.Quetzal, 1000m);

            bool salir = false;
            while (!salir)
            {
                MostrarMenu();
                string opcion = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (opcion)
                    {
                        case "1": CrearCuenta(); break;
                        case "2": Depositar(); break;
                        case "3": Retirar(); break;
                        case "4": VerSaldo(); break;
                        case "5": VerMovimientos(); break;
                        case "6": VerTodasLasCuentas(); break;
                        case "0": salir = true; break;
                        default: Console.WriteLine("Opción no válida."); break;
                    }
                }
                catch (SaldoInsuficienteException ex)
                {
                    Console.WriteLine("No se pudo retirar: " + ex.Message);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("Dato no válido: " + ex.Message);
                }
            }
        }

        private static void MostrarMenu()
        {
            Console.WriteLine();
            Console.WriteLine("=== CUENTA CORRIENTE ===");
            Console.WriteLine("1. Crear cuenta");
            Console.WriteLine("2. Depositar");
            Console.WriteLine("3. Retirar");
            Console.WriteLine("4. Ver saldo");
            Console.WriteLine("5. Ver movimientos");
            Console.WriteLine("6. Ver todas las cuentas");
            Console.WriteLine("0. Salir");
            Console.Write("Opción: ");
        }

        private static void CrearCuenta()
        {
            Console.Write("Titular: ");
            string titular = Console.ReadLine();

            Console.Write("Moneda (GTQ/USD): ");
            string codigo = (Console.ReadLine() ?? "").Trim().ToUpperInvariant();
            Moneda moneda = codigo == "USD" ? Moneda.Dolar : Moneda.Quetzal;

            decimal inicial = LeerDecimal("Saldo inicial: ");

            Cuenta cuenta = banco.CrearCuenta(titular, moneda, inicial);
            Console.WriteLine("Cuenta creada: " + cuenta.Numero);
        }

        private static void Depositar()
        {
            Cuenta cuenta = PedirCuenta();
            if (cuenta == null) return;

            decimal monto = LeerDecimal("Monto a depositar: ");
            cuenta.Depositar(monto, "Depósito en consola");
            Console.WriteLine("Nuevo saldo: " + Formato(cuenta, cuenta.Saldo));
        }

        private static void Retirar()
        {
            Cuenta cuenta = PedirCuenta();
            if (cuenta == null) return;

            decimal monto = LeerDecimal("Monto a retirar: ");
            cuenta.Retirar(monto, "Retiro en consola");
            Console.WriteLine("Nuevo saldo: " + Formato(cuenta, cuenta.Saldo));
        }

        private static void VerSaldo()
        {
            Cuenta cuenta = PedirCuenta();
            if (cuenta == null) return;

            Console.WriteLine(cuenta.Titular + " - saldo: " + Formato(cuenta, cuenta.Saldo));
        }

        private static void VerMovimientos()
        {
            Cuenta cuenta = PedirCuenta();
            if (cuenta == null) return;

            Console.WriteLine("Movimientos de " + cuenta.Numero + " (" + cuenta.Titular + ")");
            foreach (Transaccion t in cuenta.Movimientos)
            {
                Console.WriteLine("{0:yyyy-MM-dd HH:mm}  {1,-9} {2,12:N2}  saldo {3,12:N2}  {4}",
                    t.Fecha, t.Tipo, t.Monto, t.SaldoResultante, t.Descripcion);
            }
        }

            private static void VerTodasLasCuentas()
        {
            Console.WriteLine("Todas las cuentas:");
            foreach (Cuenta c in banco.Cuentas)
            {
                Console.WriteLine("{0}  {1,-20} {2} {3,12:N2}",
                    c.Numero, c.Titular, c.Moneda.Simbolo, c.Saldo);
            }
        }
        

        // ---------- Ayudas ----------

        private static Cuenta PedirCuenta()
        {
            Console.WriteLine("Cuentas existentes:");
            foreach (Cuenta c in banco.Cuentas)
                Console.WriteLine("  " + c.Numero + " - " + c.Titular);

            Console.Write("Número de cuenta: ");
            Cuenta cuenta = banco.Buscar(Console.ReadLine());
            if (cuenta == null)
                Console.WriteLine("Esa cuenta no existe.");
            return cuenta;
        }

        private static decimal LeerDecimal(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                decimal valor;
                if (decimal.TryParse(Console.ReadLine(), NumberStyles.Number, CultureInfo.CurrentCulture, out valor))
                    return valor;
                Console.WriteLine("Escribe un número válido.");
            }
        }

        private static string Formato(Cuenta cuenta, decimal monto)
        {
            return cuenta.Moneda.Simbolo + " " + monto.ToString("N2");
        }
    }
}
