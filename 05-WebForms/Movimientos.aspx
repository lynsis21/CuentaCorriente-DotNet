<%@ Page Title="Movimientos" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movimientos.aspx.cs" Inherits="CuentaCorriente.Web.Movimientos" Trace="true" TraceMode="SortByTime" %>

<%-- Trace="true" muestra al final de la pagina el orden de los eventos del ciclo de vida. --%>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Movimientos de una cuenta</h2>

    <asp:Label ID="lblError" runat="server" CssClass="error" EnableViewState="false" />

    <div class="campo">
        <label for="<%= ddlCuenta.ClientID %>">Cuenta:</label>
        <asp:DropDownList ID="ddlCuenta" runat="server" AutoPostBack="true"
            OnSelectedIndexChanged="ddlCuenta_SelectedIndexChanged" />
    </div>

    <div class="campo">
        <asp:CheckBox ID="chkViewState" runat="server" Text="Guardar la grilla en ViewState"
            AutoPostBack="true" OnCheckedChanged="chkViewState_CheckedChanged" />
    </div>

    <p>
        <asp:Label ID="lblSaldo" runat="server" CssClass="ok" /><br />
        <asp:Label ID="lblPeticion" runat="server" />
    </p>

    <asp:GridView ID="gvMovimientos" runat="server" AutoGenerateColumns="false" CssClass="grid"
        GridLines="None" EmptyDataText="Esta cuenta no tiene movimientos.">
        <Columns>
            <asp:BoundField DataField="Fecha" HeaderText="Fecha" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
            <asp:BoundField DataField="Tipo" HeaderText="Tipo" />
            <asp:BoundField DataField="Causa" HeaderText="Causa" />
            <asp:BoundField DataField="Monto" HeaderText="Monto" DataFormatString="{0:N2}"
                ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />
            <asp:BoundField DataField="SaldoResultante" HeaderText="Saldo" DataFormatString="{0:N2}"
                ItemStyle-HorizontalAlign="Right" HeaderStyle-HorizontalAlign="Right" />
            <asp:BoundField DataField="Descripcion" HeaderText="Descripción" />
        </Columns>
    </asp:GridView>

</asp:Content>
