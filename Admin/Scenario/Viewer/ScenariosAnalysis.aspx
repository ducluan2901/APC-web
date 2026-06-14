<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ScenariosAnalysis.aspx.cs" Inherits="APCWeb.Admin.ScenariosAnalysis" EnableEventValidation="false"%>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="../../../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/scrolltopcontrol.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <table width="100%" runat="server" id="tableExport">
        <tr align="center">
            <td>
                <h1>
                    Scenario Analysis</h1>
                <br />
            </td>
        </tr>
        <tr align="center">
            <td valign="top" colspan="2">
                <div class="fieldContainer">
                    <table width="100%">
                        <tr>
                            <td style="border-bottom: 3px solid #cecece;">
                                <b>Time</b>
                            </td>
                            <td style="border-bottom: 3px solid #cecece;">
                                <b>Location</b>
                            </td>
                            <td style="border-bottom: 3px solid #cecece;">
                                <b>Aggregation:</b>
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td valign="middle">
                                Simulation From:
                                <asp:TextBox ID="txtFrom" runat="server" Width="80px" />
                                <cc1:CalendarExtender ID="CalendarExtenderFrom" TargetControlID="txtFrom" runat="server"
                                    Format="yyyy-MM-dd" EnableViewState="false">
                                </cc1:CalendarExtender>
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdTimeCDT" runat="server" GroupName="rdTime" Text="CDT" Checked="true" />
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdTimeCST" runat="server" GroupName="rdTime" Text="CST" />
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdTimeUTC" runat="server" GroupName="rdTime" Text="UTC" />
                            </td>
                            <td>
                                <asp:DropDownList ID="lstStation" runat="server" DataValueField="ID" DataTextField="Name"
                                    AppendDataBoundItems="true" Width="110px">
                                </asp:DropDownList>
                            </td>
                            <td>
                                <asp:RadioButton ID="rdHourly" runat="server" GroupName="rdMode" Text="Model output"
                                    Checked="true" />
                                &nbsp;&nbsp;&nbsp;
                                <asp:RadioButton ID="rdDaily" runat="server" GroupName="rdMode" Text="Daily average" />
                            </td>
                            <td>
                                <table>
                                    <tr>
                                        <td>
                                            <asp:ImageButton ID="btnSubmit" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSearch.png"
                                                OnClick="btnSubmit_Click" />
                                        </td>
                                        <td>
                                            <asp:ImageButton ID="btnDownload" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/download.png"
                                                OnClick="btnDownload_Click" />
                                        </td>
                                    </tr>
                                </table>
                            </td>
                        </tr>
                    </table>
                </div>
            </td>
        </tr>
    </table>
    <asp:Label runat="server" ID="lblStatus" Text="" ForeColor="Red"></asp:Label>
    <table width="100%">
        <tr>
            <td width="100%" align="center" colspan="2">
                <asp:Label runat="server" ID="txtTitle" Width="860px" Font-Size="14px" Font-Names="Verdana"
                    Font-Bold="true"></asp:Label>
            </td>
        </tr>
        <tr>
            <td width="10%">
            </td>
            <td>
                    <asp:Label runat="server" ID="txtSubTitle" Width="860px" Font-Size="10px" Font-Names="Verdana"
                    Font-Bold="true" Visible=false></asp:Label>
                <table width="100%">
                    <tr>
                        <td align="left">
                            <asp:CheckBoxList ID="cblSubTitle" runat="server" 
                                CellPadding="3" CellSpacing="3">
                            </asp:CheckBoxList>
                        </td>
                        <td align="right">
                            <asp:ImageButton ID="btnRefresh" OnClientClick="this.blur();" runat="server" ImageUrl="~/App_Themes/Default/ButtonImages/btView.png"
                                OnClick="btnRefresh_Click" />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td align="center" colspan="2">
                <asp:Chart ID="Chart1" runat="server" BorderlineDashStyle="Solid" BackGradientStyle="TopBottom"
                    BackSecondaryColor="White" Height="500px" Width="860px">
                    <Titles>
                        <asp:Title Name="Title1" Text="" Alignment="TopCenter" Font="Verdana, 12pt, style=Bold">
                        </asp:Title>
                    </Titles>
                    <Legends>
                        <asp:Legend TitleFont="Microsoft Sans Serif, 8pt, style=Bold" BackColor="Transparent"
                            Font="Trebuchet MS, 8.25pt, style=Bold" IsTextAutoFit="False" Enabled="true"
                            Name="Default" Docking="Top">
                        </asp:Legend>
                    </Legends>
                    <Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="ChartAreas1" BorderColor="Silver" BorderDashStyle="Solid">
                            <AxisX LineColor="Maroon" TitleForeColor="Blue" TitleFont="timesnewroman, 10pt, style=Bold">
                                <LabelStyle Format="yyyy-MM-dd hh:mm" />
                                <MajorGrid LineColor="Silver" LineDashStyle="Solid" />
                            </AxisX>
                            <AxisY TitleForeColor="Blue" TitleFont="timesnewroman, 10pt, style=Bold">
                                <LabelStyle Format="F2" />
                                <MajorGrid LineColor="Silver" LineDashStyle="Solid" />
                            </AxisY>
                        </asp:ChartArea>
                    </ChartAreas>
                </asp:Chart>
            </td>
        </tr>
        <tr>
            <td width="10%">
            </td>
            <td align="center">
                &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;<asp:GridView ID="grdSummary"
                    runat="server" AutoGenerateColumns="true" Width="99%" BackColor="White" BorderColor="#E7E7FF"
                    BorderStyle="None" BorderWidth="1px" PagerSettings-Mode="NumericFirstLast" CellPadding="3"
                    HorizontalAlign="Center" OnRowDataBound="grdSummary_RowDataBound">
                    <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" HorizontalAlign="Center" />
                    <%--"#E7E7FF"--%>
                    <Columns>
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
    </table>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
