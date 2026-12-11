using System;

namespace CuentaCorriente.Web
{
    public partial class _Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                txtUsuario.Text = Session["Usuario"] as string ?? "";
        }

        protected void btnEntrar_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid) return;

            Session["Usuario"] = txtUsuario.Text.Trim();
            Response.Redirect("Cuentas.aspx");
        }
    }
}
