<%@ Page Title="Estado de cuenta" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reporte.aspx.cs" Inherits="CuentaCorriente.Web.Reporte" %>
<%@ Register Assembly="Microsoft.ReportViewer.WebForms, Version=15.0.0.0, Culture=neutral, PublicKeyToken=89845dcd8080cc91" Namespace="Microsoft.Reporting.WebForms" TagPrefix="rsweb" %>

<%-- Muestra el reporte publicado en el Report Server dentro de la pagina WebForms del proyecto 5.
     Requiere el paquete NuGet: Microsoft.ReportingServices.ReportViewerControl.WebForms --%>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">

    <h2>Estado de cuenta (SSRS)</h2>

    <asp:ScriptManager ID="ScriptManager1" runat="server" />

    <rsweb:ReportViewer ID="rvEstadoCuenta" runat="server" ProcessingMode="Remote"
        Width="100%" Height="700px" AsyncRendering="false" SizeToReportContent="false" />

</asp:Content>
