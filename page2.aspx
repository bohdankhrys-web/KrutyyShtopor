<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="page2.aspx.cs" Inherits="KrutyyShtopor.page2" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>НОВЕ ЗАМОВЛЕННЯ — КРОК 1</h1>

    <p>Прізвище/Ім’я латиницею:</p>
    <asp:TextBox ID="txtName" runat="server" MaxLength="60" />

    <p>ФОТОГРАФІЯ (JPEG/PNG, min 100x150, max 200x300):</p>
    <asp:FileUpload ID="fuPhoto" runat="server" />
    <asp:Label ID="lblPhoto" runat="server" />

    <p>
        <span class="row">ЗВІДКИ:<br />
            <asp:DropDownList ID="ddlFrom" runat="server" AutoPostBack="true"
                OnSelectedIndexChanged="ddlFrom_SelectedIndexChanged" />
        </span>
        <span class="row">КУДИ:<br />
            <asp:DropDownList ID="ddlTo" runat="server" />
        </span>
    </p>

    <asp:RadioButtonList ID="rblTrip" runat="server" AutoPostBack="true"
        OnSelectedIndexChanged="rblTrip_SelectedIndexChanged">
        <asp:ListItem Value="2" Selected="True">ТУДИ І НАЗАД</asp:ListItem>
        <asp:ListItem Value="1">В ОДИН КІНЕЦЬ</asp:ListItem>
    </asp:RadioButtonList>

    <p>Дата прямого рейсу:</p>
    <span class="row">Число:<br /><asp:DropDownList ID="ddlDay" runat="server" /></span>
    <span class="row">Місяць:<br /><asp:DropDownList ID="ddlMonth" runat="server" /></span>
    <span class="row">Рік:<br /><asp:DropDownList ID="ddlYear" runat="server" /></span>

    <p>Дата зворотного рейсу:</p>
    <span class="row">Число:<br /><asp:DropDownList ID="ddlDayBack" runat="server" /></span>
    <span class="row">Місяць:<br /><asp:DropDownList ID="ddlMonthBack" runat="server" /></span>
    <span class="row">Рік:<br /><asp:DropDownList ID="ddlYearBack" runat="server" /></span>

    <p><asp:Label ID="lblError" runat="server" CssClass="error" /></p>

    <asp:Button ID="btnNext" runat="server" Text="ДАЛІ" CssClass="btn"
        UseSubmitBehavior="false" OnClientClick="lockButtons();" OnClick="btnNext_Click" />
    <asp:Button ID="btnBack" runat="server" Text="НАЗАД" CssClass="btn"
        UseSubmitBehavior="false" OnClientClick="lockAndGo('Default.aspx'); return false;" />
</asp:Content>