<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ScenarioLaunching.aspx.cs" Inherits="APCWeb.ScenarioLaunching" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="uc" TagName="ScenarioHeader" Src="~/Admin/Scenario/Builder/ScenarioHeader.ascx" %>
<%@ Register Assembly="CollectionPager" Namespace="SiteUtils" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="../../../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/scrolltopcontrol.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc:ScenarioHeader ID="ScenarioHeader" runat="server" />
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
        <asp:MultiView ID="mulView" runat="server" ActiveViewIndex="0">
               
        <asp:View ID="viewList" runat="server">
         <div id="carbonForm">
        <h3>
            List Scenarios</h3>
        <!-- Title -->
        <div class="fieldContainer">
            <table width="100%">
                <tr>
                    <td>
                        Simulation From:
                        <asp:TextBox ID="txtFrom" runat="server" Width="75px" />
                         <asp:RegularExpressionValidator
                        ID="RegularExpressionValidatortxtFrom"
                        runat="server"
                        ControlToValidate="txtFrom"
                        Display="None"
                        ErrorMessage="Enter a valid Date for [Simulation From], Format (yyyy-MM-dd)"
                        SetFocusOnError="True"
                        ValidationExpression="^\d{4}-((0[1-9])|(1[012]))-((0[1-9]|[12]\d)|3[01])$">
                                             </asp:RegularExpressionValidator>
                        <cc1:CalendarExtender ID="CalendarExtenderFrom" TargetControlID="txtFrom" runat="server"
                            Format="yyyy-MM-dd" EnableViewState="false">
                        </cc1:CalendarExtender>
                        <asp:ImageButton ID="btnSearch" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSearch.png"
                            OnClick="btnSearch_Click" />
                    </td>
                    <td align="right">
                        <asp:ImageButton ID="btndAdd" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btAdd.png"
                            ToolTip="<%$ Resources:Resource, Add %>" PostBackUrl="~/Admin/Scenario/Builder/ScenarioLaunching.aspx?action=Add"
                            OnClick="btndAdd_Click" />
                    </td>
                </tr>
            </table>
        </div>
        <!-- Closing fieldContainer -->
    </div>
            <asp:GridView ID="gridList" runat="server" AutoGenerateColumns="False" Width="99%"
                BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Center"
                OnRowDataBound="gridList_RowDataBound">
                <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" />
                <%--"#E7E7FF"--%>
                <Columns>
                    <asp:TemplateField HeaderText="Run#">
                        <ItemTemplate>
                            <%# Eval("ID")%>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
<%--                    <asp:TemplateField HeaderText="Scenario#">
                        <ItemTemplate>
                            <%# Eval("SubScenarioID")%>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>--%>
                    <asp:TemplateField HeaderText="Scenario Name">
                        <ItemTemplate>
                            <%# Eval("Description")%>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
<%--                    <asp:BoundField DataField="StartTime" HeaderText="Simulation From" DataFormatString="{0:yyyy-MM-dd 00:00}"
                        ItemStyle-HorizontalAlign="Center" />--%>
                    <asp:BoundField DataField="LaunchedAt" HeaderText="Launch at" DataFormatString="{0:yyyy-MM-dd HH:mm}"
                        ItemStyle-HorizontalAlign="Center" />
                    <asp:TemplateField HeaderText="Launch <br/>on PC#">
                        <ItemTemplate>
                          <%--  <%# "PC#" + Eval("WorkStation")%>--%>
                            <%# Eval("StationName")%>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Launch <br/>by">
                        <ItemTemplate>
                            <%# Eval("LaunchedBy")%>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Status">
                        <ItemTemplate>
                            <%# Eval("Status")%>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="EST/ETC/ET">
                        <ItemTemplate>
                            <%# "EST:" + Eval("EllapsedTime") + "<br/>ETC:" + Eval("EllapsedTime") + "<br/>ET:" + Eval("EllapsedTime")%>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Report (RE/RS)">
                        <ItemTemplate>
                            <%# "RE:" + Eval("ReportErrors") + "<br/>RR:" + Eval("ReportResults") %>
                        </ItemTemplate>
                        <HeaderStyle HorizontalAlign="Center" />
                        <ItemStyle HorizontalAlign="Center" />
                    </asp:TemplateField>
                    <asp:TemplateField HeaderText="Actions">
                        <ItemTemplate>
                            <table>
                                <tr>
                                    <td>
                                        <a href='?action=Launch&ID=<%# Eval("ID") %>' title="Launch Scenario">
                                            <asp:Image ID="imgLauch" runat="server" ToolTip="Launch" AlternateText="Launch" ImageUrl="~/App_Themes/Default/Images/lauch.png" /></a>
                                    </td>
                                    <td>
                                        <a href='?action=Stop&ID=<%# Eval("ID") %>' title="Stop Scenario">
                                            <asp:Image ID="imgStop" runat="server" AlternateText="Stop" ImageUrl="~/App_Themes/Default/Images/stop.png" /></a>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <a href='?action=Edit&ID=<%# Eval("ID") %>' title="Edit Scenario">
                                            <asp:Image ID="imgEdit" runat="server" AlternateText="<%$ Resources:Resource, Edit %>"
                                                ImageUrl="~/App_Themes/Default/Images/edit.gif" /></a>
                                    </td>
                                    <td>
                                        <a href='?action=Delete&ID=<%# Eval("ID") %>' title="Delete Scenario" onclick="return confirm('Are you sure you want to delete this scenario launch?')">
                                            <asp:Image ID="imgDelete" runat="server" AlternateText="<%$ Resources:Resource, Delete %>"
                                                ImageUrl="~/App_Themes/Default/Images/delete.gif" /></a>
                                    </td>
                                </tr>
                            </table>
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
            <br />

                <table width=100%>
                    <tr>
                    <td colspan=3><b>Note:</b></td>
                    </tr>
                    <tr>
                        <td> EST: Estimated Starting Time
                        </td>
                        <td>ETC: Estimated Time to Complete
                        </td>
                        <td>ET: Elapsed Time(minutes)
                        </td>
                    </tr>
                          <tr>
                        <td> RE: Report Error
                        </td>
                        <td>RR: Report Result
                        </td>
                        <td
                        </td>
                    </tr>
                </table>


        </asp:View>
        <asp:View ID="viewInsert" runat="server">
            <div class="right_articles">
                <asp:MultiView ID="mulViewAdd" runat="server">
                    <asp:View ID="Add" runat="server">
                        <div id="carbonForm" style="width: 630px">
                            <table width=100%>
                                <tr>
                                    <td align="left"><h2>
                                <asp:Label runat="server" ID="lblTitle" Text="Add New"></asp:Label></h2></td>
                                    <td align="right">
<%--                                        <script type="text/javascript">
                                            var currentTime = new Date()
                                            var month = currentTime.getMonth() + 1
                                            var day = currentTime.getDate()
                                            var year = currentTime.getFullYear()
                                            var hours = currentTime.getHours()
                                            var minutes = currentTime.getMinutes()
                                            document.write("Current Server Time: " + year + "/" + month + "/" + day + " " + hours + ":" + minutes)
                                        </script>--%>
                                        <asp:Label runat="server" ID="lblCurrentTime" Font-Bold="true" ForeColor="Blue" ></asp:Label>
                                    </td>
                                </tr>
                            </table>
                            
                            <!-- Title -->
                            <div class="fieldContainer">
                                <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                    <tr>
                                        <td>
                                            <table border="0" cellpadding="0" cellspacing="0" width="100%">
                                                <tr>
                                                    <td>
                                                        <table border="0" width="100%" cellpadding="0" cellspacing="0">
<%--                                                                                                                    <tr>
                                                                <td align="left">
                                                                    Scenario#
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList runat="server" ID="ddlSubScenario" Width="500px">
                                                                        <asp:ListItem Text="Scenario#1" Value="1" />
                                                                        <asp:ListItem Text="Scenario#2" Value="2" />
                                                                        <asp:ListItem Text="Scenario#3" Value="3" />
                                                                        <asp:ListItem Text="Scenario#4" Value="4" />
                                                                        <asp:ListItem Text="Scenario#5" Value="5" />
                                                                        <asp:ListItem Text="Scenario#6" Value="6" />
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>--%>
                                                            <tr>
                                                                <td style="width: 20%;" align="left" align="left">
                                                                    Scenario Name
                                                                </td>
                                                                <td align="left" style="width: 70%">
                                                                    <asp:DropDownList runat="server" ID="ddlScenario" Width="500px">
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 20%;" align="left">
                                                                    Simulation From
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtSimulationFrom" runat="server" Width="500px" />
                                                                    <cc1:CalendarExtender ID="CalendarExtenderSimulationFrom" TargetControlID="txtSimulationFrom"
                                                                        runat="server" Format="yyyy-MM-dd" EnableViewState="false">
                                                                    </cc1:CalendarExtender>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 20%;" align="left">
                                                                    Launch at
                                                                </td>
                                                                <td align="left">
                                                                    <asp:TextBox ID="txtLauchAt" runat="server" Width="500px" />
                                                                    <cc1:CalendarExtender ID="CalendarExtenderLaunchAt" TargetControlID="txtLauchAt"
                                                                        runat="server" Format="yyyy-MM-dd HH:mm" EnableViewState="false">
                                                                    </cc1:CalendarExtender>
                                                                </td>
                                                            </tr>

                                                            <tr>
                                                                <td align="left">
                                                                    Launch on PC#
                                                                </td>
                                                                <td>
                                                                    <asp:DropDownList runat="server" ID="ddlPC" Width="500px">
                                                                        <%--<asp:ListItem Text="PC#1" Value="1" />
                                                                        <asp:ListItem Text="PC#2" Value="2" />
                                                                        <asp:ListItem Text="PC#3" Value="3" />
                                                                        <asp:ListItem Text="PC#4" Value="4" />
                                                                        <asp:ListItem Text="PC#5" Value="5" />
                                                                        <asp:ListItem Text="PC#6" Value="6" />--%>
                                                                    </asp:DropDownList>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 20%;" align="left">
                                                                    Report Errors to
                                                                </td>
                                                                <td align="left" valign="top">
                                                                    <asp:TextBox runat="server" ID="txtReportError" Width="500px" Height="78px" 
                                                                        TextMode="MultiLine"></asp:TextBox>
                                                                </td>
                                                            </tr>
                                                            <tr>
                                                                <td style="width: 20%;" align="left">
                                                                    Report Results to
                                                                </td>
                                                                <td>
                                                                    <asp:TextBox ID="txtReportResult" runat="server" Width="501px" Height="75px" 
                                                                        TextMode="MultiLine"></asp:TextBox>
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
                                                <asp:Label ID="Label10" runat="server" Text="Update successfully."></asp:Label>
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
                                                <asp:ImageButton ID="btnCancel2" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btReturn.png"
                                                    OnClick="btnCancel_Click" />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">
                                                &nbsp;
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
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">
                                                &nbsp;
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
                                        <tr>
                                            <td>
                                                &nbsp;
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="left">
                                                &nbsp;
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

    <asp:Label runat="server" ID="lblAlert" Font-Bold="true" ForeColor="Red" ></asp:Label>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
