<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Users.aspx.cs" Inherits="APCWeb.Account.Users" %>

<%@ Register Assembly="DateTimePicker" Namespace="DateTimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="CollectionPager" Namespace="SiteUtils" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript">
     function checkDeleteUser(UserName) {
         if (UserName == 'admin') {
             alert('You can not delete admin user.');
             return false;
         }
         else {
             return confirm('Are you sure you want to delete user (' + UserName + ') ?')
         }
     }
 </script>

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
                        <a href="?mod=Users">
                            <asp:Image ID="imgUser" runat="server" ImageUrl="~/App_Themes/Default/Images/user.png" />
                        </a>
                        <br>
                        <b><a href="?mod=Users">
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
        Manage Users</h2>
    <br />
    <asp:MultiView ID="mulView" runat="server" ActiveViewIndex="0">
        <asp:View ID="viewList" runat="server">
            <asp:ImageButton ID="btndAdd" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btAdd.png"
                ToolTip="<%$ Resources:Resource, Add %>" PostBackUrl="~/Account/Users.aspx?mod=Users&action=Add" />
            <asp:GridView ID="gridUsers" runat="server" AutoGenerateColumns="False" Width="99%"
                BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Center">
                <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" />
                <%--"#E7E7FF"--%>
                <Columns>
                    <asp:TemplateField HeaderText="<%$ Resources:Resource, No %>">
                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                        <HeaderStyle Width="5px" HorizontalAlign="Center"></HeaderStyle>
                        <ItemTemplate>
                            <%# Container.DataItemIndex + 1 %>
                        </ItemTemplate>
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Resource, Username %>">
                        <ItemTemplate>
                            <%# Eval("Username") %>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="<%$ Resources:Resource, Email %>">
                        <ItemTemplate>
                            <%# Eval("Email") %>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Left" />
                    </asp:TemplateField>
                    <%--  <asp:TemplateField HeaderText="<%$ Resources:Resource, Active %>">
                    <ItemTemplate>
                        <%# Convert.ToBoolean(Eval("isActive")) ? Resources.Resource.Active : Resources.Resource.InActive%>
                    </ItemTemplate>
                    <HeaderStyle HorizontalAlign="Center" />
                    <ItemStyle HorizontalAlign="Left" />
                </asp:TemplateField>--%>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <a href='?mod=Users&action=Edit&USERID=<%# Eval("UserName") %>'>
                                <asp:Image ID="imgEdit" runat="server" AlternateText="<%$ Resources:Resource, Edit %>"
                                    ImageUrl="~/App_Themes/Default/Images/edit.gif" />
                            </a>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="16px" />
                        <ItemStyle HorizontalAlign="Center" Width="16px" />
                    </asp:TemplateField>
                    <asp:TemplateField>
                        <ItemTemplate>
                            <a href='?mod=Users&action=Delete&USERID=<%# Eval("UserName") %>' onclick="return checkDeleteUser('<%# Eval("UserName") %>');">
                                <asp:Image ID="imgDelete" runat="server" AlternateText="<%$ Resources:Resource, Delete %>"
                                    ImageUrl="~/App_Themes/Default/Images/delete.gif" />
                            </a>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" Width="16px" />
                        <ItemStyle HorizontalAlign="Center" Width="16px" />
                    </asp:TemplateField>
                </Columns>
                <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                <AlternatingRowStyle BackColor="#E9E9E9" />
                <%--"#F7F7F7"--%>
            </asp:GridView>
            <cc1:CollectionPager ID="col" runat="server" PageSize="10" ResultsFormat="<%$ Resources:Resource, DisplayPaging %>"
                BackText="<%$ Resources:Resource, BackText %>" FirstText="<%$ Resources:Resource, FirstText %>"
                LastText="<%$ Resources:Resource, LastText %>" NextText="<%$ Resources:Resource, NextText %>"
                LabelText="<%$ Resources:Resource, LabelText %>" BackNextDisplay="HyperLinks"
                PageNumbersDisplay="Numbers" PagingMode="QueryString" UseSlider="True" HideOnSinglePage="False"
                MaxPages="100000" ShowFirstLast="True">
            </cc1:CollectionPager>
        </asp:View>
        <asp:View ID="viewInsert" runat="server">
            <div class="right_articles">
                <asp:MultiView ID="mulViewAdd" runat="server">
                    <asp:View ID="Add" runat="server">
                        <div id="carbonForm">
                            <h2>
                                Add new User</h2>
                            <!-- Title -->
                            <div class="fieldContainer">
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                <tr>
                                                    <td>
                                                        <table border="0" width="100%" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td style="width: 40%;" align="left">
                                                                    <asp:Label ID="UserNameLabel" runat="server" AssociatedControlID="UserName" Text="<%$ Resources:Resource, Username %>"></asp:Label>(*):&nbsp;
                                                                </td>
                                                                <td align="left" style="width: 70%">
                                                                    <asp:TextBox ID="UserName" ValidationGroup="Add" runat="server" Width="150px"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="UserNameRequired" runat="server" ControlToValidate="UserName"
                                                                        ErrorMessage="<%$ Resources:Resource, UserNameRequiredErrorMessage %>" ToolTip="<%$ Resources:Resource, UserNameRequiredErrorMessage %>">*</asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 40%;" align="left">
                                                                    <asp:Label ID="PasswordLabel" runat="server" AssociatedControlID="Password" Text="<%$ Resources:Resource, Password %>"></asp:Label>(*):&nbsp;
                                                                </td>
                                                                <td align="left">
                                                                    <asp:TextBox ID="Password" ValidationGroup="Add" runat="server" TextMode="Password"
                                                                        Width="150px"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="PasswordRequired" runat="server" ControlToValidate="Password"
                                                                        ErrorMessage="<%$ Resources:Resource, PasswordRequiredErrorMessage %>" ToolTip="<%$ Resources:Resource, PasswordRequiredErrorMessage %>">*</asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 40%;" align="left">
                                                                    <asp:Label ID="ConfirmPasswordLabel" runat="server" AssociatedControlID="ConfirmPassword"
                                                                        Text="<%$ Resources:Resource, ConfirmPassword %>"></asp:Label>(*):&nbsp;
                                                                </td>
                                                                <td align="left">
                                                                    <asp:TextBox ID="ConfirmPassword" ValidationGroup="Add" runat="server" TextMode="Password"
                                                                        Width="150px"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="ConfirmPasswordRequired" runat="server" ControlToValidate="ConfirmPassword"
                                                                        ErrorMessage="<%$ Resources:Resource, RequiredConfirmPassword %>" ToolTip="<%$ Resources:Resource, RequiredConfirmPassword %>">*</asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                             <tr>
                                                                <td style="width: 40% align="left">
                                                                    <asp:Label ID="EmailLabel" runat="server" AssociatedControlID="Email" Text="<%$ Resources:Resource, Email %>"></asp:Label>(*):&nbsp;
                                                                </td>
                                                                <td align="left">
                                                                    <asp:TextBox ID="Email" ValidationGroup="Add" runat="server" Width="200px"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="EmailRequired" runat="server" ControlToValidate="Email"
                                                                        ErrorMessage="<%$ Resources:Resource, RequiredEmail %>" ToolTip="<%$ Resources:Resource, RequiredEmail %>">*</asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 40%;" align="left">
                                                                    &nbsp;
                                                                </td>
                                                                <td style="width: 40%;" align="left">
                                                                    <asp:CompareValidator ID="PasswordCompare" runat="server" ControlToCompare="Password"
                                                                        ControlToValidate="ConfirmPassword" Display="Dynamic" ErrorMessage="<%$ Resources:Resource, RequiredPasswordCompare %>"></asp:CompareValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" class="title">
                                                                    <asp:Label ID="Label7" runat="server" Text="<%$ Resources:Resource, Roles %>" CssClass="title"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2">
                                                                    <asp:GridView ID="gridGroup" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                                                        Width="99%" BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                                                                        PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Center">
                                                                        <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" />
                                                                        <%--"#E7E7FF"--%>
                                                                        <Columns>
                                                                            <asp:TemplateField>
                                                                                <ItemStyle Width="5px" />
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="ckb" runat="server" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="<%$ Resources:Resource, No %>">
                                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                                <HeaderStyle Width="5px" HorizontalAlign="Center"></HeaderStyle>
                                                                                <ItemTemplate>
                                                                                    <%# Container.DataItemIndex + 1 %>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="Role Name">
                                                                                <ItemTemplate>
                                                                                    <%-- <%# Eval("RoleName") %>--%>
                                                                                    <asp:Label ID="lblRoleName" runat="server" Text='<%# Eval("RoleName") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                <ItemStyle HorizontalAlign="Left" />
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                        <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                                                                        <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                                                                        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                                                                        <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                                                                        <AlternatingRowStyle BackColor="#E9E9E9" />
                                                                        <%--"#F7F7F7"--%>
                                                                    </asp:GridView>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 20%;" align="left">
                                                                    &nbsp;
                                                                </td>
                                                                <td align="left" style="color: red; height: 16px;">
                                                                    <asp:Literal ID="ErrorMessage" runat="server" EnableViewState="False"></asp:Literal>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                <tr>
                                                    <td>
                                                        <table border="0" width="100%">
                                                            <tr align="center">
                                                                <td>
                                                                    <asp:ImageButton ID="btnAccept" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSave.png"
                                                                        OnClick="btnAccept_Click" />
                                                                    <asp:ImageButton ID="btnCancel" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btCancel.png"
                                                                        OnClick="btnCancel_Click" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <!-- Closing fieldContainer -->
                        </div>
                    </asp:View>
                    <asp:View ID="Successful" runat="server">
                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td style="height: 110px">
                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <td align="center">
                                                <asp:Label ID="Label10" runat="server" Text="<%$ Resources:Resource, SuccessfulAdd %>"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:ImageButton ID="btnContinue" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btContinue.png"
                                                    OnClick="btnContinue_Click" />
                                                <asp:ImageButton ID="btnCancel2" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btCancel.png"
                                                    OnClick="btnCancel_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:View>
                </asp:MultiView></div>
        </asp:View>
        <asp:View ID="viewEdit" runat="server">
            <div class="right_articles">
                <asp:MultiView ID="mulViewEdit" runat="server">
                    <asp:View ID="View1" runat="server">
                        <div id="carbonForm">
                            <h2>
                                Edit User</h2>
                            <!-- Title -->
                            <div class="fieldContainer">
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                <tr>
                                                    <td>
                                                        <table border="0" width="100%" cellpadding="0" cellspacing="0">
                                                            <tr>
                                                                <td style="width: 40%;" align="left">
                                                                    <asp:Label ID="Label19" runat="server" AssociatedControlID="UserName" Text="<%$ Resources:Resource, Username %>"></asp:Label>(*):&nbsp;
                                                                </td>
                                                                <td align="left" style="width: 70%">
                                                                    <asp:TextBox ID="txtEUsername" runat="server" Width="150px" Enabled="False"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 40%;" align="left">
                                                                    <asp:Label ID="Label20" runat="server" AssociatedControlID="Password" Text="<%$ Resources:Resource, Password %>"></asp:Label>(*):&nbsp;
                                                                </td>
                                                                <td align="left">
                                                                    <asp:TextBox ID="txtEPasssword" runat="server" TextMode="Password" Width="150px"
                                                                        Enabled="false"></asp:TextBox>
                                                                    <asp:CheckBox ID="ckbReset" runat="server" AutoPostBack="True" OnCheckedChanged="ckbReset_CheckedChanged"
                                                                        Text="Reset" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 40%;" align="left">
                                                                    <asp:Label ID="Label22" runat="server" AssociatedControlID="Email" Text="<%$ Resources:Resource, Email %>"></asp:Label>(*):&nbsp;
                                                                </td>
                                                                <td align="left">
                                                                    <asp:TextBox ID="txtEEmail" ValidationGroup="Edit" runat="server" Width="200px"></asp:TextBox>
                                                                    <asp:RequiredFieldValidator ID="RequiredFieldValidator10" runat="server" ControlToValidate="txtEEmail"
                                                                        ErrorMessage="<%$ Resources:Resource, RequiredEmail %>" ToolTip="<%$ Resources:Resource, RequiredEmail %>">*</asp:RequiredFieldValidator>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 40%;" align="left">
                                                                    <asp:Label ID="Label23" runat="server" Text="<%$ Resources:Resource, Active %>"></asp:Label>:&nbsp;
                                                                </td>
                                                                <td align="left">
                                                                    <asp:CheckBox ID="ckbEdit" runat="server" Text="" />
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td align="left" class="title">
                                                                    <asp:Label ID="Label8" runat="server" Text="<%$ Resources:Resource, roles %>" CssClass="title"></asp:Label>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td colspan="2">
                                                                    <asp:GridView ID="gridEGroup" runat="server" AllowPaging="True" AutoGenerateColumns="False"
                                                                        Width="99%" BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                                                                        PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Center">
                                                                        <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" />
                                                                        <%--"#E7E7FF"--%>
                                                                        <Columns>
                                                                            <asp:TemplateField>
                                                                                <ItemStyle Width="5px" />
                                                                                <ItemTemplate>
                                                                                    <asp:CheckBox ID="ckb" runat="server" />
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="<%$ Resources:Resource, No %>">
                                                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                                <HeaderStyle Width="5px" HorizontalAlign="Center"></HeaderStyle>
                                                                                <ItemTemplate>
                                                                                    <%# Container.DataItemIndex + 1 %>
                                                                                </ItemTemplate>
                                                                            </asp:TemplateField>
                                                                            <asp:TemplateField HeaderText="<%$ Resources:Resource, Roles %>">
                                                                                <ItemTemplate>
                                                                                    <asp:Label ID="lblRoleName" runat="server" Text='<%# Eval("RoleName") %>'></asp:Label>
                                                                                </ItemTemplate>
                                                                                <HeaderStyle HorizontalAlign="Center" />
                                                                                <ItemStyle HorizontalAlign="Left" />
                                                                            </asp:TemplateField>
                                                                        </Columns>
                                                                        <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                                                                        <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                                                                        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                                                                        <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                                                                        <AlternatingRowStyle BackColor="#E9E9E9" />
                                                                        <%--"#F7F7F7"--%>
                                                                    </asp:GridView>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 20%;" align="left">
                                                                    &nbsp;
                                                                </td>
                                                                <td align="left" style="color: red; height: 16px;">
                                                                    <asp:Literal ID="Literal1" runat="server" EnableViewState="False"></asp:Literal>
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                <tr>
                                                    <td>
                                                        <table border="0" width="100%">
                                                            <tr align="center">
                                                                <td>
                                                                    <asp:ImageButton ID="btnEAccept" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSave.png"
                                                                        OnClick="btnEAccept_Click" />
                                                                    <asp:ImageButton ID="btnECancel" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btCancel.png"
                                                                        OnClick="btnCancel_Click" />
                                                                </td>
                                                            </tr>
                                                        </table>
                                                    </td>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                            </div>
                            <!-- Closing fieldContainer -->
                        </div>
                    </asp:View>
                    <asp:View ID="View2" runat="server">
                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td style="height: 110px">
                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <td align="center">
                                                <asp:Label ID="Label25" runat="server" Text="<%$ Resources:Resource, SuccessfulEdit %>"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:ImageButton ID="btnEContinue" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btContinue.png"
                                                    OnClick="btnCancel_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:View>
                </asp:MultiView></div>
        </asp:View>
        <asp:View ID="viewDelete" runat="server">
            <div class="right_articles">
                <asp:MultiView runat="server" ID="mulViewDelete">
                    <asp:View ID="viewConfirm" runat="server">
                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td style="height: 110px">
                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <td align="center">
                                                <asp:Label ID="Label38" runat="server" Text="<%$ Resources:Resource, ConfirmDelete %>"></asp:Label>
                                                <asp:LinkButton ID="linkDelete" runat="server" Text="<%$ Resources:Resource, here %>"
                                                    OnClick="linkDelete_Click"></asp:LinkButton>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:ImageButton ID="btnDCancel" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btCancel.png"
                                                    OnClick="btnCancel_Click" />

                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:View>
                    <asp:View ID="viewSucces" runat="server">
                        <table border="0" cellpadding="0" cellspacing="0" width="100%">
                            <tr>
                                <td style="height: 110px">
                                    <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                        <tr>
                                            <td align="center">
                                                <asp:Label ID="Label35" runat="server" Text="<%$ Resources:Resource, SuccessfulDelete %>"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:ImageButton ID="btnDeleteReturn" OnClientClick="this.blur();" runat="server"
                                                    ImageUrl="/App_Themes/Default/ButtonImages/btReturn.png" OnClick="btnCancel_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </asp:View>
                </asp:MultiView></div>
        </asp:View>
    </asp:MultiView>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
