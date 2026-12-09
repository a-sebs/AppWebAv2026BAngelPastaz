<%@ Page Title="Inicio" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="WebAppPoliMusicV4._Default" %>

<asp:Content ID="BodyContent" ContentPlaceHolderID="MainContent" runat="server">
    <main>
        <section class="py-4">
            <h1>PoliMusic Angel.Pastaz</h1>
            <p class="lead">Versión 4: el frontend consume servicios web SOAP + XML (ASMX) publicados por el proyecto <strong>WebServicePoliMusicV4</strong>.</p>
        </section>
        <div class="row g-3">
            <div class="col-md-4"><div class="card h-100"><div class="card-body">
                <h5 class="card-title">Canciones</h5><p class="card-text">WebServiceSong &middot; TBL_SONG</p>
                <a class="btn btn-dark btn-sm" runat="server" href="~/Song">Ver</a></div></div></div>
            <div class="col-md-4"><div class="card h-100"><div class="card-body">
                <h5 class="card-title">Álbumes</h5><p class="card-text">WebServiceAlbum &middot; TBL_ALBUM</p>
                <a class="btn btn-dark btn-sm" runat="server" href="~/Album">Ver</a></div></div></div>
            <div class="col-md-4"><div class="card h-100"><div class="card-body">
                <h5 class="card-title">Artistas</h5><p class="card-text">WebServiceArtist &middot; TBL_ARTIST</p>
                <a class="btn btn-dark btn-sm" runat="server" href="~/Artist">Ver</a></div></div></div>
            <div class="col-md-4"><div class="card h-100"><div class="card-body">
                <h5 class="card-title">Playlists</h5><p class="card-text">WebServicePlaylist &middot; TBL_PLAYLIST</p>
                <a class="btn btn-dark btn-sm" runat="server" href="~/Playlist">Ver</a></div></div></div>
            <div class="col-md-4"><div class="card h-100"><div class="card-body">
                <h5 class="card-title">Usuarios</h5><p class="card-text">WebServiceUser &middot; TBL_USER</p>
                <a class="btn btn-dark btn-sm" runat="server" href="~/Users">Ver</a></div></div></div>
            <div class="col-md-4"><div class="card h-100"><div class="card-body">
                <h5 class="card-title">Catálogo</h5><p class="card-text">WebServiceCatalog &middot; TBL_CATALOG</p>
                <a class="btn btn-dark btn-sm" runat="server" href="~/Catalog">Ver</a></div></div></div>
        </div>
    </main>
</asp:Content>
