<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="page6.aspx.cs" Inherits="KrutyyShtopor.page6" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>ПІДТВЕРДЖЕННЯ ВИЛУЧЕННЯ ЗАМОВЛЕННЯ</h1>
    <p>Ви дійсно хочете вилучити це замовлення?</p>

    <asp:Image ID="imgPhoto" runat="server" />
    <p><asp:Label ID="lblReport" runat="server" /></p>
    <p><asp:Label ID="lblError" runat="server" CssClass="error" /></p>

    <asp:Button ID="btnDelete" runat="server" Text="ВИЛУЧИТИ" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockButtons();" OnClick="btnDelete_Click" />
    <asp:Button ID="btnBack" runat="server" Text="НАЗАД" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockAndGo('page5.aspx'); return false;" />
</asp:Content>