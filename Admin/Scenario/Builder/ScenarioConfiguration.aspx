<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ScenarioConfiguration.aspx.cs" Inherits="APCWeb.Admin.ScenarioConfiguration" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="uc" TagName="ScenarioHeader" Src="~/Admin/Scenario/Builder/ScenarioHeader.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   <script type="text/javascript" src="../../../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/scrolltopcontrol.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <uc:ScenarioHeader ID="ScenarioHeader" runat="server" />
    <table width="100%">
        <tr>
            <td width="30%">
                <b>Start Time:</b>
            </td>
            <td>
                <asp:TextBox ID="txtFrom" runat="server" Width="120px" />
                <cc1:CalendarExtender ID="CalendarExtenderFrom" TargetControlID="txtFrom" runat="server"
                    Format="yyyy-MM-dd HH:mm" EnableViewState="false">
                </cc1:CalendarExtender>
            </td>
            
        </tr>
        <tr>
            <td>
                <b>Duration (days):</b>
            </td>
            <td>
                <asp:TextBox ID="txtDuration" runat="server" Width="120px"></asp:TextBox>
                <asp:RegularExpressionValidator ID="regNewValue" runat="server" ControlToValidate="txtDuration"
                    ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$"
                    ForeColor="Red" Display="Dynamic"></asp:RegularExpressionValidator>
            </td>
        </tr>
        <tr>
            <td>
                <br />
            </td>
            <td>
            </td>
        </tr>
        <tr>
            <td>
                <b>The lastest time can using for creating scenario</b>
            </td>
            <td>
                <asp:Label ID="lblLastestTime" runat="server" Text=""></asp:Label>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:GridView ID="grdSite" runat="server" AutoGenerateColumns="False" Width="99%"
                    BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                    PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Left">
                    <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" />
                    <%--"#E7E7FF"--%>
                    <Columns>
                        <asp:BoundField DataField="MaxUTC" HeaderText="Lastest time" DataFormatString="{0:yyyy-MM-dd HH:mm}"
                            HtmlEncode="false" HeaderStyle-HorizontalAlign="Left" ItemStyle-HorizontalAlign="Left" />
                        <asp:BoundField DataField="RealtimeSite" HeaderText="Real-time Site" HeaderStyle-HorizontalAlign="Left"
                            ItemStyle-HorizontalAlign="Left" />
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
            <td>
                <asp:ImageButton ID="btnSave" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSave.png"
                    OnClick="btnSave_Click" />
            </td>
            <td>
                <asp:Label ID="lblStatus" runat="server" Text=""></asp:Label>
            </td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
