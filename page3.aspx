<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="page3.aspx.cs" Inherits="KrutyyShtopor.page3" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>НОВЕ ЗАМОВЛЕННЯ — КРОК 2</h1>

    <asp:Image ID="imgPhoto" runat="server" />
    <p><asp:Label ID="lblName" runat="server" /></p>

    <asp:RadioButtonList ID="rblClass" runat="server" AutoPostBack="true"
        OnSelectedIndexChanged="rblClass_SelectedIndexChanged">
        <asp:ListItem Value="Economy" Selected="True">ЕКОНОМ-КЛАС</asp:ListItem>
        <asp:ListItem Value="Business">БІЗНЕС-КЛАС</asp:ListItem>
    </asp:RadioButtonList>

    <p>Вік пасажира:</p>
    <asp:RadioButtonList ID="rblAge" runat="server" AutoPostBack="true">
        <asp:ListItem Value="Child">від 2 до 7 років (дитина)</asp:ListItem>
        <asp:ListItem Value="Adult" Selected="True">від 7 років (дорослий)</asp:ListItem>
    </asp:RadioButtonList>

    <p><asp:CheckBox ID="chkLuggage" runat="server" AutoPostBack="true" Text="Наявність багажу" /></p>

    <p>Кількість супроводжуючих осіб віком від 2 до 7 років:</p>
    <asp:TextBox ID="txtC1" runat="server" Text="0" ReadOnly="true" Width="60px" />
    <asp:Button ID="btnC1Up" runat="server" Text="ЗБІЛЬШИТИ" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockButtons();" OnCommand="Counter_Command" CommandName="C1" CommandArgument="1" />
    <asp:Button ID="btnC1Down" runat="server" Text="ЗМЕНШИТИ" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockButtons();" OnCommand="Counter_Command" CommandName="C1" CommandArgument="-1" />

    <p>Кількість супроводжуючих осіб віком від 7 років:</p>
    <asp:TextBox ID="txtC2" runat="server" Text="0" ReadOnly="true" Width="60px" />
    <asp:Button ID="btnC2Up" runat="server" Text="ЗБІЛЬШИТИ" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockButtons();" OnCommand="Counter_Command" CommandName="C2" CommandArgument="1" />
    <asp:Button ID="btnC2Down" runat="server" Text="ЗМЕНШИТИ" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockButtons();" OnCommand="Counter_Command" CommandName="C2" CommandArgument="-1" />

    <p><asp:Label ID="lblError" runat="server" CssClass="error" /></p>

    <h1>Вартість замовлення = <asp:Label ID="lblPrice" runat="server" /> грн</h1>

    <asp:Button ID="btnNext" runat="server" Text="ДАЛІ" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockButtons();" OnClick="btnNext_Click" />
    <asp:Button ID="btnBack" runat="server" Text="НАЗАД" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockAndGo('page2.aspx'); return false;" />
</asp:Content>