<%@ Page Title="" Language="C#" MasterPageFile="~/Main.Master" AutoEventWireup="true" CodeBehind="page5.aspx.cs" Inherits="KrutyyShtopor.page5" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h1>ІСНУЮЧІ ЗАМОВЛЕННЯ</h1>

    <asp:Label ID="lblEmpty" runat="server" Visible="false"
        Text="Замовлень поки немає." />

    <asp:Repeater ID="rptOrders" runat="server" OnItemCommand="rptOrders_ItemCommand">
        <HeaderTemplate>
            <table class="orders">
                <tr>
                    <th>ФОТО</th>
                    <th>ПРІЗВИЩЕ/ІМ’Я</th>
                    <th>ЗАМОВЛЕННЯ</th>
                    <th></th>
                </tr>
        </HeaderTemplate>
        <ItemTemplate>
                <tr>
                    <td><img src='<%# ResolveUrl(Eval("PhotoPath").ToString()) %>' alt="" /></td>
                    <td><%# Server.HtmlEncode(Eval("FullName").ToString()) %></td>
                    <td><%# Details(Container.DataItem) %></td>
                    <td>
                        <asp:Button runat="server" Text="ВИЛУЧИТИ" CssClass="btn" UseSubmitBehavior="false"
                            OnClientClick="lockButtons();" CommandName="Remove"
                            CommandArgument='<%# Eval("Id") %>' />
                    </td>
                </tr>
        </ItemTemplate>
        <FooterTemplate>
            </table>
        </FooterTemplate>
    </asp:Repeater>

    <asp:Button ID="btnHome" runat="server" Text="НА ГОЛОВНУ" CssClass="btn" UseSubmitBehavior="false"
        OnClientClick="lockAndGo('Default.aspx'); return false;" />
</asp:Content>