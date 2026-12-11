using System;

namespace CuentaCorriente.Web
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Session: datos de ESTE usuario mientras dure su visita (se guarda en Default.aspx)
            string usuario = Session["Usuario"] as string;
            lblUsuario.Text = string.IsNullOrEmpty(usuario) ? "Sin identificar" : "Usuario: " + usuario;
        }
    }
}
