<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Encrypt.aspx.cs" Inherits="APCWeb.Encrypt" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    
    <asp:Button runat="server" ID="btnEncrypt" Text="Encrypt ConnectionString" 
        onclick="btnEncrypt_Click" />
    <asp:Button runat="server" ID="btnDecrypt" Text="Decrypt ConnectionString" 
        onclick="btnDecrypt_Click" /><br />
    <asp:Label runat="server" ID="lblStatus"></asp:Label>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
