<%@ Page Title="Song" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Canciones</h2>
    <p class="text-muted">Datos obtenidos de llamada a servicio REST + XML (WebApiPoliMusicRestXMLV4 /api/song)</p>
    <asp:Label ID="lblMessageRest" runat="server" CssClass="text-danger" EnableViewState="false"></asp:Label>
    <asp:GridView ID="gridViewSongRestXml" runat="server" CssClass="table table-sm table-bordered"></asp:GridView>
    <hr />
    <p class="text-muted">Datos obtenidos de llamada a servicio SOAP + XML (WebServiceSong.asmx)</p>
    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" EnableViewState="false"></asp:Label>

    <h5>Operación Read() &rarr; Song[]</h5>
    <asp:GridView ID="gridViewSong" runat="server" CssClass="table table-sm table-bordered"></asp:GridView>
    <hr />
    <h5>Operación ReadDataSet() &rarr; DataSet</h5>
    <asp:GridView ID="gridViewSong1" runat="server" AutoGenerateColumns="False" DataKeyNames="ID_SONG" CssClass="table table-sm table-striped align-middle">
        <Columns>
            <asp:TemplateField HeaderText="Id" HeaderStyle-HorizontalAlign="Left">
                <ItemTemplate>
                    <asp:Label ID="lblId" runat="server" Text='<%# Bind("ID_SONG") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Song Name" HeaderStyle-HorizontalAlign="Left">
                <ItemTemplate>
                    <asp:Label ID="lblName" runat="server" Text='<%# Bind("SONG_NAME") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Plays" HeaderStyle-HorizontalAlign="Left">
                <ItemTemplate>
                    <asp:Label ID="lblPlays" runat="server" Text='<%# Bind("PLAYS") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Song File" HeaderStyle-HorizontalAlign="Left">
                <ItemTemplate>
                    <audio controls="controls" preload="none" src='<%# ResolveUrl(Eval("SONG_PATH").ToString()) %>'>Your browser does not support the <code>audio</code> element.</audio>
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
