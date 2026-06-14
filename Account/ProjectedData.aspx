<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ProjectedData.aspx.cs" Inherits="APCWeb.Account.ProjectedData" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <table width="100%">
        <tr>
            <td align="center">
                <h1>
                    Load Dispatch Parameter Description</h1>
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
            <asp:TemplateField HeaderText="Header">
                <ItemTemplate>
                    <asp:Label ID="lblHeader" runat="server" Text='<%# Bind("Header") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:Label ID="lblHeader" runat="server" Text='<%# Bind("Header") %>'></asp:Label>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="FileName">
                <ItemTemplate>
                    <asp:Label ID="lblFileName" runat="server" Text='<%# Bind("FileName") %>'></asp:Label>
                </ItemTemplate>
                <EditItemTemplate>
                    <asp:Label ID="lblFileName" runat="server" Text='<%# Bind("FileName") %>'></asp:Label>
                </EditItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Description">
                <EditItemTemplate>
                    <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("HeaderDesc") %>'
                        Width="95%"></asp:TextBox>
                </EditItemTemplate>
                <%--                <FooterTemplate>
                    <asp:TextBox ID="txtNewDescription" runat="server" Width="400px"></asp:TextBox>
                    <br />
                    <br />
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("HeaderDesc") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Show<br/> Raw Data" HeaderStyle-HorizontalAlign="Center"
                ItemStyle-HorizontalAlign="Center">
                <EditItemTemplate>
                    <asp:CheckBox ID="chkShowRaw" runat="server" Checked='<%# Bind("ShowRaw") %>' />
                </EditItemTemplate>
                <%--                <FooterTemplate>
                    <asp:TextBox ID="txtNewDescription" runat="server" Width="400px"></asp:TextBox>
                    <br />
                    <br />
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:CheckBox ID="chkShowRaw" runat="server" Checked='<%# Bind("ShowRaw") %>' Enabled="false" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Show<br/> Processed Data" HeaderStyle-HorizontalAlign="Center"
                ItemStyle-HorizontalAlign="Center">
                <EditItemTemplate>
                    <asp:CheckBox ID="chkShowProcessed" runat="server" Checked='<%# Bind("ShowProcessed") %>' />
                </EditItemTemplate>
                <%--                <FooterTemplate>
                    <asp:TextBox ID="txtNewDescription" runat="server" Width="400px"></asp:TextBox>
                    <br />
                    <br />
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:CheckBox ID="chkShowProcessed" runat="server" Checked='<%# Bind("ShowProcessed") %>'
                        Enabled="false" />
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
