<%@ Page Title="Nuevo movimiento" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="NuevoMovimiento.aspx.cs" Inherits="CuentaCorriente.Web.NuevoMovimiento" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Registrar depósito o retiro</h2>

    <div class="campo">
        <label for="<%= ddlCuenta.ClientID %>">Cuenta:</label>
        <asp:DropDownList ID="ddlCuenta" runat="server" />
    </div>

    <div class="campo">
        <label for="<%= ddlTipo.ClientID %>">Tipo:</label>
        <asp:DropDownList ID="ddlTipo" runat="server" />
    </div>

    <div class="campo">
        <label for="<%= ddlCausa.ClientID %>">Causa:</label>
        <asp:DropDownList ID="ddlCausa" runat="server" />
    </div>

    <div class="campo">
        <label for="<%= txtMonto.ClientID %>">Monto:</label>
        <asp:TextBox ID="txtMonto" runat="server" MaxLength="15" />
        <asp:RequiredFieldValidator ID="rfvMonto" runat="server" ControlToValidate="txtMonto"
            ErrorMessage="Escribe el monto." CssClass="error" Display="Dynamic" />
        <asp:CompareValidator ID="cvMonto" runat="server" ControlToValidate="txtMonto"
            Operator="GreaterThan" ValueToCompare="0" Type="Double"
            ErrorMessage="El monto debe ser un número mayor a cero." CssClass="error" Display="Dynamic" />
    </div>

    <div class="campo">
        <label for="<%= txtDescripcion.ClientID %>">Descripción:</label>
        <asp:TextBox ID="txtDescripcion" runat="server" MaxLength="200" Width="320px" />
    </div>

    <asp:Button ID="btnGuardar" runat="server" Text="Guardar" OnClick="btnGuardar_Click" />
    <p><asp:Label ID="lblResultado" runat="server" EnableViewState="false" /></p>

    <%-- Seguridad: el monto y la descripción del usuario viajan como PARAMETROS al stored procedure.
         Nunca se concatenan dentro de un texto SQL (eso permitiria SQL injection). --%>

</asp:Content>
