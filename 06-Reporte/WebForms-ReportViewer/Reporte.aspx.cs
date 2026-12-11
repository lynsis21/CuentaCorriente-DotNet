using System;
using System.Configuration;

namespace CuentaCorriente.Web
{
    public partial class Reporte : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            // Direccion del Report Server y ruta del reporte publicado.
            // Se leen de <appSettings> en Web.config (ver README de esta carpeta).
            rvEstadoCuenta.ServerReport.ReportServerUrl =
                new Uri(ConfigurationManager.AppSettings["ReportServerUrl"]);
            rvEstadoCuenta.ServerReport.ReportPath =
                ConfigurationManager.AppSettings["ReportPath"];
        }
    }
}
