using System;
using System.Data.SqlClient;
using System.Globalization;
using System.Web.UI.WebControls;
using CuentaCorriente.Datos;

namespace CuentaCorriente.Web
{
    public partial class NuevoMovimiento : System.Web.UI.Page
    {
        private readonly RepositorioCuentas _repo = new RepositorioCuentas();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (IsPostBack) return;

            try
            {
                foreach (CuentaInfo c in _repo.ListarCuentas())
                {
                    if (c.Activa)
                        ddlCuenta.Items.Add(new ListItem(c.Numero + " - " + c.Titular + " (" + c.Moneda + ")",
                                                         c.IdCuenta.ToString()));
                }

                // Tipos y causas salen de Cache
                Llenar(ddlTipo, CatalogoCache.Obtener("tipo"));
                Llenar(ddlCausa, CatalogoCache.Obtener("causa"));
            }
            catch (SqlException ex)
            {
                MostrarError("No se pudo leer la base de datos: " + ex.Message);
            }
        }

        protected void btnGuardar_Click(object sender, EventArgs e)
        {
            // Si algun validador fallo, no se hace nada (los mensajes ya se muestran)
            if (!Page.IsValid) return;

            decimal monto;
            if (!decimal.TryParse(txtMonto.Text, NumberStyles.Number, CultureInfo.CurrentCulture, out monto))
            {
                MostrarError("El monto no es un número válido.");
                return;
            }

            string descripcion = txtDescripcion.Text.Trim();

            try
            {
                decimal saldo = _repo.RegistrarMovimiento(
                    int.Parse(ddlCuenta.SelectedValue),
                    int.Parse(ddlTipo.SelectedValue),
                    int.Parse(ddlCausa.SelectedValue),
                    monto,
                    descripcion.Length == 0 ? null : descripcion);

                lblResultado.CssClass = "ok";
                lblResultado.Text = "Movimiento registrado. Nuevo saldo: " + saldo.ToString("N2");
                txtMonto.Text = "";
                txtDescripcion.Text = "";
            }
            catch (SqlException ex) when (ex.Number >= 50000)
            {
                // Error de negocio que manda el stored procedure, por ejemplo "Saldo insuficiente."
                MostrarError(ex.Message);
            }
            catch (SqlException ex)
            {
                MostrarError("Error de base de datos: " + ex.Message);
            }
        }

        private static void Llenar(DropDownList lista, System.Collections.Generic.List<ItemCatalogo> items)
        {
            foreach (ItemCatalogo item in items)
                lista.Items.Add(new ListItem(item.Nombre, item.Id.ToString()));
        }

        private void MostrarError(string mensaje)
        {
            lblResultado.CssClass = "error";
            lblResultado.Text = mensaje;
        }
    }
}
