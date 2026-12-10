<%@ Page Title="Album" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Album.aspx.cs" Inherits="WebAppPoliMusicV4.Album" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Álbumes</h2>
    <p class="text-muted">Datos obtenidos de llamada a servicio SOAP + XML (WebServiceAlbum.asmx, TBL_ALBUM)</p>
    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" EnableViewState="false"></asp:Label>
    <asp:GridView ID="gridViewAlbum" runat="server" CssClass="table table-sm table-striped table-bordered"
        EmptyDataText="No hay registros."></asp:GridView>
</asp:Content>
