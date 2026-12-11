using System;
using System.ServiceModel;
using System.ServiceModel.Description;
using CuentaCorriente.Wcf;

namespace CuentaCorriente.Wcf.Host
{
    /// <summary>
    /// Hospeda el servicio en una consola (self-hosting).
    /// Todo el ABC (Address, Binding, Contract) esta en App.config.
    /// IMPORTANTE: ejecuta Visual Studio como Administrador, o reserva la direccion con:
    ///   netsh http add urlacl url=http://+:8733/CuentaService user=TU_USUARIO
    /// </summary>
    internal class Program
    {
        private static void Main()
        {
            using (var host = new ServiceHost(typeof(CuentaService)))
            {
                host.Open();

                Console.WriteLine("Servicio WCF CuentaService iniciado.");
                Console.WriteLine();
                foreach (ServiceEndpoint ep in host.Description.Endpoints)
                {
                    Console.WriteLine("Address : " + ep.Address.Uri);
                    Console.WriteLine("Binding : " + ep.Binding.Name);
                    Console.WriteLine("Contract: " + ep.Contract.Name);
                    Console.WriteLine();
                }

                Console.WriteLine("WSDL en: http://localhost:8733/CuentaService?wsdl");
                Console.WriteLine("Presiona Enter para detener el servicio...");
                Console.ReadLine();

                host.Close();
            }
        }
    }
}
