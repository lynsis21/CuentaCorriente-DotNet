using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;
using CuentaCorriente.Datos;

namespace CuentaCorriente.Web
{
    public partial class Cuentas : System.Web.UI.Page
    {
        private readonly RepositorioCuentas _repo = new RepositorioCuentas();

        protected void Page_Load(object sender, EventArgs e)
        {
            // IsPostBack = false solo la primera vez que se abre la pagina
            if (!IsPostBack)
            {
                CargarMonedas();
                Enlazar();
            }
        }

        protected void ddlMoneda_SelectedIndexChanged(object sender, EventArgs e)
        {
            Enlazar();
        }

        private void CargarMonedas()
        {
            ddlMoneda.Items.Add(new ListItem("(Todas)", ""));

            // La lista de monedas sale de Cache: no se consulta la base en cada visita
            foreach (ItemCatalogo moneda in CatalogoCache.Obtener("moneda"))
            {
                // El nombre viene como "GTQ - Quetzal"; el valor es el codigo (3 letras)
                ddlMoneda.Items.Add(new ListItem(moneda.Nombre, moneda.Nombre.Substring(0, 3)));
            }
        }

        private void Enlazar()
        {
            try
            {
                List<CuentaInfo> cuentas = _repo.ListarCuentas();

                string codigo = ddlMoneda.SelectedValue;
                if (!string.IsNullOrEmpty(codigo))
                    cuentas = cuentas.Where(c => c.Moneda == codigo).ToList();

                gvCuentas.DataSource = cuentas;
                gvCuentas.DataBind();

                rptResumen.DataSource = cuentas
                    .GroupBy(c => c.Moneda)
                    .Select(g => new { Moneda = g.Key, Cuentas = g.Count(), Total = g.Sum(c => c.Saldo) })
                    .ToList();
                rptResumen.DataBind();
            }
            catch (SqlException ex)
            {
                lblError.Text = "No se pudo leer la base de datos: " + ex.Message;
            }
        }
    }
}
