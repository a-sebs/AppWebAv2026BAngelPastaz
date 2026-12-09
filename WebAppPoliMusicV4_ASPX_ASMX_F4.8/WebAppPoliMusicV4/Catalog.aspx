<%@ Page Title="Catalog" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Catalog.aspx.cs" Inherits="WebAppPoliMusicV4.Catalog" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Catálogo</h2>
    <p class="text-muted">Datos obtenidos de llamada a servicio SOAP + XML (WebServiceCatalog.asmx, TBL_CATALOG)</p>
    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" EnableViewState="false"></asp:Label>
    <asp:GridView ID="gridViewCatalog" runat="server" CssClass="table table-sm table-striped table-bordered"
        EmptyDataText="No hay registros."></asp:GridView>
</asp:Content>
