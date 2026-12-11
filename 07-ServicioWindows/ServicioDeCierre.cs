using System;
using System.Configuration;
using System.Diagnostics;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceProcess;
using System.Threading;
using System.Timers;
using CuentaCorriente.Datos;
using CuentaCorriente.Wcf;

namespace CuentaCorriente.ServicioCierre
{
    /// <summary>
    /// Servicio de Windows que:
    ///  1) Cada cierto tiempo ejecuta el cierre diario de saldos (sp_cierre_diario).
    ///  2) Hospeda el servicio WCF CuentaService (proyecto 4).
    /// Hereda de ServiceBase: el SCM llama a OnStart y OnStop.
    /// </summary>
    public class ServicioDeCierre : ServiceBase
    {
        public const string Nombre = "CuentaCorrienteCierre";

        private System.Timers.Timer _timer;
        private ServiceHost _hostWcf;
        private RepositorioCuentas _repo;
        private int _ejecutando;          // 0 = libre, 1 = ocupado (evita que dos ejecuciones se solapen)
        private bool _yaProvocoFallo;

        public ServicioDeCierre()
        {
            ServiceName = Nombre;
            CanStop = true;
            CanPauseAndContinue = false;
            AutoLog = true;               // permite escribir en el Visor de eventos con this.EventLog
        }

        // ---------- Metodos que llama el SCM ----------

        protected override void OnStart(string[] args)
        {
            Registrar("Servicio iniciando...");

            _repo = new RepositorioCuentas();

            IniciarWcf();
            IniciarTimer();

            Registrar("Servicio iniciado. Cierre diario cada " + LeerIntervaloSegundos() + " segundos.");
        }

        protected override void OnStop()
        {
            Registrar("Servicio deteniendo...");

            if (_timer != null)
            {
                _timer.Stop();
                _timer.Dispose();
                _timer = null;
            }

            DetenerWcf();

            Registrar("Servicio detenido.");
        }

        // ---------- Para depurar en modo consola (F5) ----------

        public void IniciarManual() { OnStart(null); }
        public void DetenerManual() { OnStop(); }

        // ---------- Timer: se ejecuta cada N segundos ----------

        private void IniciarTimer()
        {
            _timer = new System.Timers.Timer(LeerIntervaloSegundos() * 1000.0);
            _timer.AutoReset = true;
            _timer.Elapsed += AlPasarElTiempo;
            _timer.Start();
        }

        private void AlPasarElTiempo(object sender, ElapsedEventArgs e)
        {
            // Si la ejecucion anterior sigue corriendo, se salta esta
            if (Interlocked.Exchange(ref _ejecutando, 1) == 1)
                return;

            try
            {
                int cuentas = _repo.CierreDiario();
                Registrar("Cierre diario ejecutado. Cuentas nuevas procesadas hoy: " + cuentas + ".");

                ProvocarFalloSiSeIndico();
            }
            catch (Exception ex)
            {
                // Cada error queda en el Visor de eventos. El servicio NO se cae por un error de base de datos.
                Registrar("Error en el cierre diario: " + ex.Message, EventLogEntryType.Error);
            }
            finally
            {
                Interlocked.Exchange(ref _ejecutando, 0);
            }
        }

        // ---------- Alojar el servicio WCF dentro de este servicio (paso 10) ----------

        private void IniciarWcf()
        {
            try
            {
                _hostWcf = new ServiceHost(typeof(CuentaService));
                _hostWcf.Open();

                foreach (ServiceEndpoint ep in _hostWcf.Description.Endpoints)
                    Registrar("WCF escuchando en " + ep.Address.Uri + " (" + ep.Binding.Name + ")");
            }
            catch (Exception ex)
            {
                // Si el puerto esta ocupado (por ejemplo el Host de consola del proyecto 4), el cierre diario sigue funcionando
                Registrar("No se pudo iniciar el servicio WCF: " + ex.Message, EventLogEntryType.Warning);
                _hostWcf = null;
            }
        }

        private void DetenerWcf()
        {
            if (_hostWcf == null) return;

            try
            {
                _hostWcf.Close();
            }
            catch
            {
                _hostWcf.Abort();
            }
            _hostWcf = null;
        }

        // ---------- Fallo a proposito, para probar la recuperacion (paso 8) ----------

        private void ProvocarFalloSiSeIndico()
        {
            bool provocar = string.Equals(ConfigurationManager.AppSettings["ProvocarFallo"], "true",
                                          StringComparison.OrdinalIgnoreCase);
            if (!provocar || _yaProvocoFallo) return;

            _yaProvocoFallo = true;
            Registrar("Provocando una caida a proposito para probar la recuperacion.", EventLogEntryType.Warning);

            // Cierra el proceso de golpe, como un fallo real. El SCM lo detecta y aplica la accion de recuperacion.
            Environment.FailFast("Fallo provocado a proposito (ProvocarFallo = true).");
        }

        // ---------- Ayudas ----------

        private static int LeerIntervaloSegundos()
        {
            int segundos;
            return int.TryParse(ConfigurationManager.AppSettings["IntervaloSegundos"], out segundos) && segundos > 0
                ? segundos
                : 60;
        }

        private void Registrar(string mensaje, EventLogEntryType tipo = EventLogEntryType.Information)
        {
            if (Environment.UserInteractive)
            {
                Console.WriteLine("[" + DateTime.Now.ToString("HH:mm:ss") + "] " + tipo + ": " + mensaje);
                return;
            }

            try
            {
                this.EventLog.WriteEntry(mensaje, tipo);
            }
            catch
            {
                // Si el Visor de eventos falla, el servicio no debe caerse por eso
            }
        }
    }
}
