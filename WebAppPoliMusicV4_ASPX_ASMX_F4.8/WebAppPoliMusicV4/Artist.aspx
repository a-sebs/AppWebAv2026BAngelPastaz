<%@ Page Title="Artist" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Artist.aspx.cs" Inherits="WebAppPoliMusicV4.Artist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Artistas</h2>
    <p class="text-muted">Datos obtenidos de llamada a servicio SOAP + XML (WebServiceArtist.asmx, TBL_ARTIST)</p>
    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" EnableViewState="false"></asp:Label>
    <asp:GridView ID="gridViewArtist" runat="server" CssClass="table table-sm table-striped table-bordered"
        EmptyDataText="No hay registros."></asp:GridView>
</asp:Content>
