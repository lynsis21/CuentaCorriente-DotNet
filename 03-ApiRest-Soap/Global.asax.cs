using System;
using System.Web;
using System.Web.Http;

namespace CuentaCorriente.Api
{
    public class WebApiApplication : HttpApplication
    {
        protected void Application_Start(object sender, EventArgs e)
        {
            GlobalConfiguration.Configure(WebApiConfig.Register);
        }
    }
}
