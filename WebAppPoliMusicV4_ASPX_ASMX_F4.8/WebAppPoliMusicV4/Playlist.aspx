<%@ Page Title="Playlist" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Playlist.aspx.cs" Inherits="WebAppPoliMusicV4.Playlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Playlists</h2>
    <p class="text-muted">Datos obtenidos de llamada a servicio SOAP + XML (WebServicePlaylist.asmx, TBL_PLAYLIST)</p>
    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" EnableViewState="false"></asp:Label>
    <asp:GridView ID="gridViewPlaylist" runat="server" AutoGenerateColumns="False" DataKeyNames="ID_PLAYLIST"
        CssClass="table table-sm table-striped align-middle" EmptyDataText="No hay registros.">
        <Columns>
            <asp:BoundField DataField="ID_PLAYLIST" HeaderText="Id" />
            <asp:TemplateField HeaderText="Imagen">
                <ItemTemplate>
                    <img src='<%# ResolveUrl(Eval("PHOTO") == DBNull.Value ? "~/PlaylistImages/default.jpg" : Eval("PHOTO").ToString()) %>' alt="" width="48" height="48" style="object-fit:cover" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="TITLE" HeaderText="Título" />
            <asp:BoundField DataField="ID_USER" HeaderText="Id Usuario" />
            <asp:BoundField DataField="CREATION_DATE" HeaderText="Creación" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="TYPE" HeaderText="Tipo" />
        </Columns>
    </asp:GridView>
</asp:Content>
