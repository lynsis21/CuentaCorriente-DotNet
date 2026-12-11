<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="CuentaCorriente.Web._Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Bienvenido</h2>
    <p>Escribe tu nombre. Se guarda en <b>Session</b> y aparece arriba a la derecha en todas las páginas.</p>

    <div class="campo">
        <label for="<%= txtUsuario.ClientID %>">Usuario:</label>
        <asp:TextBox ID="txtUsuario" runat="server" MaxLength="50" />
        <asp:RequiredFieldValidator ID="rfvUsuario" runat="server" ControlToValidate="txtUsuario"
            ErrorMessage="Escribe un nombre." CssClass="error" Display="Dynamic" />
    </div>

    <asp:Button ID="btnEntrar" runat="server" Text="Entrar" OnClick="btnEntrar_Click" />

</asp:Content>
