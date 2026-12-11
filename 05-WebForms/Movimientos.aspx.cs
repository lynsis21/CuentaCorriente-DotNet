using System;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Web.UI.WebControls;
using CuentaCorriente.Datos;

namespace CuentaCorriente.Web
{
    public partial class Movimientos : System.Web.UI.Page
    {
        private readonly RepositorioCuentas _repo = new RepositorioCuentas();

        // ---------- Ciclo de vida de la pagina: Init -> Load -> (eventos) -> PreRender -> Unload ----------

        protected void Page_Init(object sender, EventArgs e)
        {
            Ciclo("1. Init");

            // EnableViewState se decide aqui, temprano. Se recuerda en Session (por usuario).
            bool usarViewState = Session["UsarViewState"] == null || (bool)Session["UsarViewState"];
            gvMovimientos.EnableViewState = usarViewState;
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Ciclo("2. Load (IsPostBack = " + IsPostBack + ")");

            if (!IsPostBack)
            {
                LlenarCuentas();
                chkViewState.Checked = gvMovimientos.EnableViewState;
            }

            // Se enlaza en cada carga. Asi la grilla aparece aunque el ViewState este desactivado.
            Enlazar();

            // Request.ContentLength incluye el campo oculto __VIEWSTATE que viaja en cada PostBack
            lblPeticion.Text = "Tamaño de la petición recibida: " + Request.ContentLength + " bytes";
        }

        protected void ddlCuenta_SelectedIndexChanged(object sender, EventArgs e)
        {
            Ciclo("3. Evento de control: SelectedIndexChanged");
        }

        protected void chkViewState_CheckedChanged(object sender, EventArgs e)
        {
            Ciclo("3. Evento de control: CheckedChanged");

            Session["UsarViewState"] = chkViewState.Checked;
            Response.Redirect("Movimientos.aspx?id=" + ddlCuenta.SelectedValue);
        }

        protected void Page_PreRender(object sender, EventArgs e)
        {
            Ciclo("4. PreRender");
        }

        protected void Page_Unload(object sender, EventArgs e)
        {
            // En Unload la respuesta ya se envio: no se puede escribir en la pagina, solo en el Output de depuracion
            Debug.WriteLine("[Ciclo de vida] 5. Unload - " + DateTime.Now.ToString("HH:mm:ss.fff"));
        }

        // ---------- Logica de la pagina ----------

        private void LlenarCuentas()
        {
            try
            {
                foreach (CuentaInfo c in _repo.ListarCuentas())
                    ddlCuenta.Items.Add(new ListItem(c.Numero + " - " + c.Titular, c.IdCuenta.ToString()));

                // Si viene de Cuentas.aspx (?id=5) se selecciona esa cuenta
                ListItem elegido = ddlCuenta.Items.FindByValue(Request.QueryString["id"] ?? "");
                if (elegido != null)
                    ddlCuenta.SelectedValue = elegido.Value;
            }
            catch (SqlException ex)
            {
                lblError.Text = "No se pudo leer la base de datos: " + ex.Message;
            }
        }

        private void Enlazar()
        {
            int idCuenta;
            if (!int.TryParse(ddlCuenta.SelectedValue, out idCuenta))
                return;

            try
            {
                gvMovimientos.DataSource = _repo.ListarMovimientos(idCuenta);
                gvMovimientos.DataBind();

                CuentaInfo cuenta = _repo.ObtenerCuenta(idCuenta);
                if (cuenta != null)
                    lblSaldo.Text = "Saldo actual: " + cuenta.Moneda + " " + cuenta.Saldo.ToString("N2");
            }
            catch (SqlException ex)
            {
                lblError.Text = "No se pudo leer la base de datos: " + ex.Message;
            }
        }

        // Escribe el evento en el Trace de la pagina (se ve al final) y en la ventana Output de Visual Studio
        private void Ciclo(string evento)
        {
            Trace.Write("Ciclo de vida", evento);
            Debug.WriteLine("[Ciclo de vida] " + evento + " - " + DateTime.Now.ToString("HH:mm:ss.fff"));
        }
    }
}
