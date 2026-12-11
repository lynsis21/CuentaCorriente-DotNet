using System;
using System.Collections.Generic;
using System.Web;
using System.Web.Caching;
using CuentaCorriente.Datos;

namespace CuentaCorriente.Web
{
    /// <summary>
    /// Guarda en Cache las listas que casi no cambian (monedas, tipos, causas).
    /// Cache es COMPARTIDO por todos los usuarios y vive en el servidor; Session es de UN usuario.
    /// </summary>
    public static class CatalogoCache
    {
        public static List<ItemCatalogo> Obtener(string catalogo)
        {
            string clave = "catalogo_" + catalogo;

            var lista = HttpRuntime.Cache[clave] as List<ItemCatalogo>;
            if (lista == null)
            {
                // No esta en cache: se lee de la base y se guarda 10 minutos
                lista = new RepositorioCuentas().ListarCatalogo(catalogo);
                HttpRuntime.Cache.Insert(clave, lista, null,
                    DateTime.UtcNow.AddMinutes(10), Cache.NoSlidingExpiration);
            }
            return lista;
        }
    }
}
