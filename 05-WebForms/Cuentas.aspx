<%@ Page Title="Cuentas" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cuentas.aspx.cs" Inherits="CuentaCorriente.Web.Cuentas" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Cuentas</h2>

    <asp:Label ID="lblError" runat="server" CssClass="error" EnableViewState="false" />

    <div class="campo">
        <label for="<%= ddlMoneda.ClientID %>">Moneda:</label>
        <asp:DropDownList ID="ddlMoneda" runat="server" AutoPostBack="true"
            OnSelectedIndexChanged="ddlMoneda_SelectedIndexChanged" />
    </div>

    <asp:GridView ID="gvCuentas" runat="server" AutoGenerateColumns="false" CssClass="grid"
        GridLines="None" EmptyDataText="No hay cuentas para mostrar.">
        <Columns>
            <asp:BoundField DataField="Numero" HeaderText="Número" />
            <asp:BoundField DataField="Titular" HeaderText="Titular" />
            <asp:BoundField DataField="Moneda" HeaderText="Moneda" />
            <asp:BoundField DataField="Saldo" HeaderText="Saldo" DataFormatString="{0:N2}"
                ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />
            <asp:CheckBoxField DataField="Activa" HeaderText="Activa" />
            <asp:HyperLinkField DataNavigateUrlFields="IdCuenta"
                DataNavigateUrlFormatString="Movimientos.aspx?id={0}" Text="Ver movimientos" />
        </Columns>
    </asp:GridView>

    <h3>Resumen de saldos por moneda</h3>

    <asp:Repeater ID="rptResumen" runat="server">
        <HeaderTemplate>
            <table class="grid">
                <tr><th>Moneda</th><th>Cuentas</th><th>Saldo total</th></tr>
        </HeaderTemplate>
        <ItemTemplate>
            <tr>
                <td><%# Eval("Moneda") %></td>
                <td><%# Eval("Cuentas") %></td>
                <td><%# Eval("Total", "{0:N2}") %></td>
            </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>

</asp:Content>
