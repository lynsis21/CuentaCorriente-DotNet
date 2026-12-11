using System;
using System.ServiceProcess;

namespace CuentaCorriente.ServicioCierre
{
    internal static class Program
    {
        private static void Main()
        {
            var servicio = new ServicioDeCierre();

            if (Environment.UserInteractive)
            {
                // Se ejecuto con F5 o doble clic: modo consola, para depurar sin instalar nada.
                Console.WriteLine("Modo consola (depuracion). Presiona Enter para detener.");
                servicio.IniciarManual();
                Console.ReadLine();
                servicio.DetenerManual();
            }
            else
            {
                // Lo inicio el Administrador de control de servicios (SCM) de Windows.
                ServiceBase.Run(servicio);
            }
        }
    }
}
