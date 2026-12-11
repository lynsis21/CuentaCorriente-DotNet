using System;
using System.Diagnostics;
using System.ServiceModel;
using CuentaCorriente.Wcf;

namespace CuentaCorriente.Wcf.Cliente
{
    /// <summary>
    /// Cliente de consola. Llama al servicio con basicHttpBinding y con netTcpBinding
    /// y mide el tiempo de cada uno (paso 5 de la guia: "anota la diferencia").
    /// Antes, deja corriendo CuentaCorriente.Wcf.Host.
    /// </summary>
    internal class Program
    {
        private const int Repeticiones = 50;
        private const int IdCuentaPrueba = 1;

        private static void Main()
        {
            ProbarEndpoint("basicHttp");
            ProbarEndpoint("netTcp");

            Console.WriteLine();
            Console.WriteLine("Presiona Enter para salir...");
            Console.ReadLine();
        }

        private static void ProbarEndpoint(string nombreEndpoint)
        {
            Console.WriteLine("=== Endpoint: " + nombreEndpoint + " ===");

            var fabrica = new ChannelFactory<ICuentaService>(nombreEndpoint);
            ICuentaService canal = fabrica.CreateChannel();

            try
            {
                Cuenta cuenta = canal.ConsultarSaldo(IdCuentaPrueba);
                Console.WriteLine(cuenta.Numero + " - " + cuenta.Titular + " - saldo: " +
                                  cuenta.Moneda + " " + cuenta.Saldo.ToString("N2"));

                foreach (Movimiento m in canal.ListarMovimientos(IdCuentaPrueba))
                    Console.WriteLine("  {0:yyyy-MM-dd HH:mm} {1,-9} {2,10:N2}", m.Fecha, m.Tipo, m.Monto);

                // Un error controlado: el servicio responde con un FaultException<ErrorServicio>
                try
                {
                    canal.ConsultarSaldo(99999);
                }
                catch (FaultException<ErrorServicio> ex)
                {
                    Console.WriteLine("Error esperado -> codigo " + ex.Detail.Codigo + ": " + ex.Detail.Mensaje);
                }

                // Medicion de tiempo
                canal.ConsultarSaldo(IdCuentaPrueba);   // calentamiento (la primera llamada siempre es mas lenta)
                var reloj = Stopwatch.StartNew();
                for (int i = 0; i < Repeticiones; i++)
                    canal.ConsultarSaldo(IdCuentaPrueba);
                reloj.Stop();

                Console.WriteLine(Repeticiones + " llamadas en " + reloj.ElapsedMilliseconds + " ms");

                ((IClientChannel)canal).Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Fallo: " + ex.Message);
                ((IClientChannel)canal).Abort();   // si el canal fallo, Close() lanzaria otra excepcion
            }

            fabrica.Close();
            Console.WriteLine();
        }
    }
}
