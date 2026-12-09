<%@ Page Title="User" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs" Inherits="WebAppPoliMusicV4.Users" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Usuarios</h2>
    <p class="text-muted">Datos obtenidos de llamada a servicio SOAP + XML (WebServiceUser.asmx, TBL_USER)</p>
    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" EnableViewState="false"></asp:Label>
    <asp:GridView ID="gridViewUser" runat="server" AutoGenerateColumns="False" DataKeyNames="ID_USER"
        CssClass="table table-sm table-striped align-middle" EmptyDataText="No hay registros.">
        <Columns>
            <asp:BoundField DataField="ID_USER" HeaderText="Id" />
            <asp:TemplateField HeaderText="Foto">
                <ItemTemplate>
                    <img src='<%# ResolveUrl(Eval("USER_PHOTO") == DBNull.Value ? "~/UserImages/default.jpg" : Eval("USER_PHOTO").ToString()) %>' alt="" width="40" height="40" class="rounded-circle" style="object-fit:cover" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:BoundField DataField="USERNAME" HeaderText="Usuario" />
            <asp:BoundField DataField="EMAIL" HeaderText="Email" />
            <asp:BoundField DataField="BIRTHDAY" HeaderText="Nacimiento" DataFormatString="{0:yyyy-MM-dd}" />
            <asp:BoundField DataField="USER_TYPE" HeaderText="Tipo" />
        </Columns>
    </asp:GridView>
</asp:Content>
