using System.ComponentModel;
using System.Configuration.Install;
using System.ServiceProcess;

namespace CuentaCorriente.ServicioCierre
{
    /// <summary>
    /// Le dice a InstallUtil como registrar el servicio en Windows.
    /// InstallUtil tambien crea el "origen" del Visor de eventos con el nombre del servicio.
    /// </summary>
    [RunInstaller(true)]
    public class InstaladorServicio : Installer
    {
        public InstaladorServicio()
        {
            var proceso = new ServiceProcessInstaller();
            proceso.Account = ServiceAccount.LocalSystem;     // paso 7: prueba tambien NetworkService o una cuenta propia

            var servicio = new ServiceInstaller();
            servicio.ServiceName = ServicioDeCierre.Nombre;
            servicio.DisplayName = "Cuenta Corriente - Cierre diario y WCF";
            servicio.Description = "Ejecuta el cierre diario de saldos y hospeda el servicio WCF CuentaService.";
            servicio.StartType = ServiceStartMode.Automatic;  // paso 6: prueba Manual y Disabled

            Installers.Add(proceso);
            Installers.Add(servicio);
        }
    }
}
