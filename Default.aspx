<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="KrutyyShtopor.Default" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>ЛІТАЙТЕ З АВІАКОМПАНІЄЮ “КРУТИЙ ШТОПОР”!</h1>

    <p>Прізвище/Ім’я латиницею:</p>
    <asp:TextBox ID="txtName" runat="server" MaxLength="60" />
    <asp:RequiredFieldValidator ID="rfvName" runat="server" ControlToValidate="txtName"
        ErrorMessage="Введіть прізвище та ім’я" CssClass="error" Display="Dynamic"
        EnableClientScript="false" />
    <asp:RegularExpressionValidator ID="revName" runat="server" ControlToValidate="txtName"
        ValidationExpression="^[A-Za-z]+\s[A-Za-z]+$"
        ErrorMessage="Латиницею, у форматі: Прізвище Ім’я" CssClass="error" Display="Dynamic"
        EnableClientScript="false" />

    <p>Емейл-адреса:</p>
    <asp:TextBox ID="txtEmail" runat="server" MaxLength="100" />
    <asp:RequiredFieldValidator ID="rfvEmail" runat="server" ControlToValidate="txtEmail"
        ErrorMessage="Введіть емейл" CssClass="error" Display="Dynamic"
        EnableClientScript="false" />
    <asp:RegularExpressionValidator ID="revEmail" runat="server" ControlToValidate="txtEmail"
        ValidationExpression="^[^@\s]+@[^@\s]+\.[^@\s]+$"
        ErrorMessage="Некоректний емейл" CssClass="error" Display="Dynamic"
        EnableClientScript="false" />

    <br /><br />
    <asp:Button ID="btnExisting" runat="server" Text="ІСНУЮЧІ ЗАМОВЛЕННЯ" CssClass="btn"
        UseSubmitBehavior="false" OnClientClick="lockButtons();" OnClick="btnExisting_Click" />
    <br />
    <asp:Button ID="btnNew" runat="server" Text="НОВЕ ЗАМОВЛЕННЯ" CssClass="btn"
        UseSubmitBehavior="false" OnClientClick="lockButtons();" OnClick="btnNew_Click" />
</asp:Content>