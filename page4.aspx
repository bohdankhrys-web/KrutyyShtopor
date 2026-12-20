<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="page4.aspx.cs" Inherits="KrutyyShtopor.page4" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>ЗВІТ ПРО ЗАМОВЛЕННЯ</h1>

    <asp:Image ID="imgPhoto" runat="server" />
    <p><asp:Label ID="lblReport" runat="server" /></p>
    <p><asp:Label ID="lblMail" runat="server" /></p>

    <asp:Button ID="btnHome" runat="server" Text="НА ГОЛОВНУ" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockAndGo('Default.aspx'); return false;" />
</asp:Content>