using System.Web.Http;
using Newtonsoft.Json.Serialization;

namespace CuentaCorriente.Api
{
    public static class WebApiConfig
    {
        public static void Register(HttpConfiguration config)
        {
            // Habilita las rutas con atributos: [Route("api/cuentas/{id:int}")]
            config.MapHttpAttributeRoutes();

            // JSON con nombres en camelCase: { "idCuenta": 1, "saldo": 100 }
            config.Formatters.JsonFormatter.SerializerSettings.ContractResolver =
                new CamelCasePropertyNamesContractResolver();

            // Esta API solo habla JSON (quita XML)
            config.Formatters.Remove(config.Formatters.XmlFormatter);
        }
    }
}
