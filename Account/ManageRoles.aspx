<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ManageRoles.aspx.cs" Inherits="APCWeb.Account.ManageRoles" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../Scripts/scrolltopcontrol.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     <table width="100%">
        <tr>
            <td align="center">
                <h1>
                    Manage Accounts</h1>
                <br />
            </td>
        </tr>
    </table>
    <div class="notes">
        <p>
            <table width="100%">
                <tr>
                    <td width="50%" align="center">
                        <a href="/Account/Users.aspx?mod=Users">
                            <asp:Image ID="imgUser" runat="server" ImageUrl="~/App_Themes/Default/Images/user.png" />
                        </a>
                        <br>
                        <b><a href="/Account/Users.aspx?mod=Users">
                            <asp:Label ID="lblUser" runat="server" Text="<%$ Resources:Resource, User %>"></asp:Label></b><br>
                        </a>
                        <br>
                    </td>
                    <td width="50%" align="center">
                        <a href="/Account/ManageRoles.aspx">
                            <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Default/Images/role.png" /></a><br>
                        <b><a href="/Account/ManageRoles.aspx">
                            <asp:Label ID="lblManageRoles" runat="server" Text="<%$ Resources:Resource, Roles %>"></asp:Label></b><br>
                        </a><br>
                    </td>
                </tr>
            </table>
        </p>
    </div>
    <h2>
        Manage Roles</h2>
    <div id="carbonForm">
        <div class="fieldContainer">
            <table width="100%">
                <tr>
                    <td width="40%" valign="top" style="display:none">
                        <b>Create a New Role </b>
                        <table>
                            <tr>
                                <td>
                                    Role Name
                                </td>
                                <td>
                                    <asp:TextBox ID="RoleName" runat="server" Width="250px"></asp:TextBox>
                                    <asp:RequiredFieldValidator ID="RoleNameReqField" runat="server" ControlToValidate="RoleName"
                                        Display="Dynamic" ErrorMessage="You must enter a role name."></asp:RequiredFieldValidator>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                    Description
                                </td>
                                <td>
                                    <asp:TextBox ID="txtDescription" runat="server" Height="100px" Width="250px"></asp:TextBox>
                                </td>
                            </tr>
                            <tr>
                                <td>
                                </td>
                                <td>
                                    <%--<asp:Button ID="CreateRoleButton" runat="server" Text="Create Role" OnClick="CreateRoleButton_Click" />--%>
                                    <asp:ImageButton ID="CreateRoleButton" OnClick="CreateRoleButton_Click" runat="server"
                                        ImageUrl="/App_Themes/Default/ButtonImages/btAdd.png" />
                                </td>
                            </tr>
                        </table>
                    </td>
                    <td valign="top">
                        <b>List of roles: </b>
                        <asp:GridView ID="RoleList" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                            Width="99%" BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                            PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Center"
                            OnRowDeleting="RoleList_RowDeleting">
                            <RowStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" />
                            <Columns>
                                <asp:TemplateField HeaderText="<%$ Resources:Resource, No %>">
                                    <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                    <HeaderStyle Width="5px" HorizontalAlign="Center"></HeaderStyle>
                                    <ItemTemplate>
                                        <%# Container.DataItemIndex + 1 %>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <%--<asp:TemplateField HeaderText="Role">
                    <ItemTemplate>
                        <asp:Label runat="server" ID="RoleNameLabel" Text='<%# Container.DataItem %>' />
                    </ItemTemplate>
                </asp:TemplateField>--%>
                                <asp:TemplateField HeaderText="Role">
                                    <ItemTemplate>
                                        <asp:Label runat="server" ID="RoleNameLabel" Text='<%# Eval("RoleName")%>' />
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Description">
                                    <ItemTemplate>
                                        <%# Eval("Description")%>
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" />
                                    <ItemStyle HorizontalAlign="Left" />
                                </asp:TemplateField>
                                <%--<asp:CommandField DeleteText="Delete" ShowDeleteButton="True" HeaderText="Delete Role" />--%>
                            </Columns>
                            <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                            <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                            <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                            <AlternatingRowStyle BackColor="#F7F7F7" />
                        </asp:GridView>
                    </td>
                </tr>
            </table>
        </div>
        <!-- Closing fieldContainer -->
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
