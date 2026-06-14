<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Station.aspx.cs" Inherits="APCWeb.Account.Station" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <table width="100%">
        <tr>
            <td align="center">
                <h1>
                    Station Description</h1>
                <br />
            </td>
        </tr>
    </table>
    <asp:GridView ID="grdDetail" runat="server" AutoGenerateColumns="False" OnRowCancelingEdit="grdDetail_RowCancelingEdit"
        OnRowEditing="grdDetail_RowEditing" OnRowUpdating="grdDetail_RowUpdating" ShowFooter="True"
        OnRowDeleting="grdDetail_RowDeleting" Width="99%" BackColor="White" BorderColor="#E7E7FF"
        BorderStyle="None" BorderWidth="1px" PagerSettings-Mode="NumericFirstLast" CellPadding="3"
        HorizontalAlign="Center">
        <HeaderStyle Width="10%" />
        <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" Width="10%" />
        <Columns>
            <asp:TemplateField HeaderText="Table Name">
                <ItemTemplate>
                    <asp:Label ID="lblTableName" runat="server" Text='<%# Bind("TableName") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:Label ID="lblTableName" runat="server" Text='<%# Bind("TableName") %>'></asp:Label>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Field Name">
                <ItemTemplate>
                    <asp:Label ID="lblFieldName" runat="server" Text='<%# Bind("FieldName") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:Label ID="lblFieldName" runat="server" Text='<%# Bind("FieldName") %>'></asp:Label>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Description">
                <EditItemTemplate>
                    <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Name") %>' Width="95%"></asp:TextBox>
                </EditItemTemplate>
                <%--                <FooterTemplate>
                    <asp:TextBox ID="txtNewDescription" runat="server" Width="400px"></asp:TextBox>
                    <br />
                    <br />
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Show" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center">
                <EditItemTemplate>
                    <asp:CheckBox ID="chkIsUsed" runat="server" Checked='<%# Bind("IsUsed") %>' />
                </EditItemTemplate>
                <%--                <FooterTemplate>
                    <asp:TextBox ID="txtNewDescription" runat="server" Width="400px"></asp:TextBox>
                    <br />
                    <br />
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:CheckBox ID="chkIsUsed" runat="server" Checked='<%# Bind("IsUsed") %>' Enabled="false" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Action" ShowHeader="False" HeaderStyle-HorizontalAlign="Center"
                ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                <EditItemTemplate>
                    <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update"
                        Text="Update"></asp:LinkButton>
                    <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel"
                        Text="Cancel"></asp:LinkButton>
                </EditItemTemplate>
                <%--                <FooterTemplate>
                        <asp:LinkButton ID="lnkAdd" runat="server" CausesValidation="False" CommandName="Insert"
                        Text="Insert"></asp:LinkButton>
                    <br />
                    <br />
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit"
                        Text="Edit"></asp:LinkButton>
                    <%--                    &nbsp;&nbsp;
                    <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="False" CommandName="Delete"
                        Text="Delete" OnClientClick="return confirm('Are you sure you want to delete this scheme?');"></asp:LinkButton>--%>
                </ItemTemplate>
            </asp:TemplateField>
            <%--<asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ShowHeader="True" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"/>--%>
        </Columns>
        <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" Width="10%" />
        <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
        <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
        <AlternatingRowStyle BackColor="#E9E9E9" />
    </asp:GridView>
    <asp:Label ID="lblStatus" runat="server" ForeColor="Red"></asp:Label>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
