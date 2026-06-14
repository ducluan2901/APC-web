<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="RTModelPerformance.aspx.cs" Inherits="APCWeb.Admin.RTModelPerformance" %>

<%@ Register Assembly="CollectionPager" Namespace="SiteUtils" TagPrefix="cc1" %>
<%@ Register Assembly="DateTimePicker" Namespace="DateTimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../Scripts/scrolltopcontrol.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <table width="100%">
        <tr align="center">
            <td>
                <h1>
                    Real-Time Model Performance</h1>
                <br />
            </td>
        </tr>
        <tr>
            <td valign="top" colspan="2">
                <div class="fieldContainer">
                    <table width="100%">
                        <tr>
                            <td style="border-bottom: 3px solid #cecece;">
                                <b>Time</b>
                            </td>
                            <td style="border-bottom: 3px solid #cecece;">
                                <b>Aggregation:</b>
                            </td>
                            <td>
                            </td>
                        </tr>
                        <tr>
                            <td valign="middle">
                                From:
                                <asp:TextBox ID="txtFrom" runat="server" Width="80px" />
                                <cc1:CalendarExtender ID="CalendarExtenderFrom" TargetControlID="txtFrom" runat="server"
                                    Format="yyyy-MM-dd" EnableViewState="false">
                                </cc1:CalendarExtender>
                                To:
                                <asp:TextBox ID="txtTo" runat="server" Width="80px" />
                                <cc1:CalendarExtender ID="CalendarExtenderTo" TargetControlID="txtTo" runat="server"
                                    Format="yyyy-MM-dd" EnableViewState="false">
                                </cc1:CalendarExtender>
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdTimeCDT" runat="server" GroupName="rdTime" Text="CDT" Checked="true" />
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdTimeCST" runat="server" GroupName="rdTime" Text="CST" />
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdTimeUTC" runat="server" GroupName="rdTime" Text="UTC" />
                                      &nbsp;&nbsp;
                                    <asp:ImageButton ID="btnSubmit" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSearch.png"
                                    OnClick="btnSubmit_Click" />
                            </td>
                            <td>
                                <asp:RadioButton ID="rdHourly" runat="server" GroupName="rdMode" Text="Model output"
                                    Checked="true" />
                                &nbsp;&nbsp;&nbsp;
                                <asp:RadioButton ID="rdDaily" runat="server" GroupName="rdMode" Text="Daily average" />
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
            <td colspan="2">
                <asp:GridView ID="grdParameters" runat="server" AutoGenerateColumns="False" Width="99%"
                    BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                    PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Center"
                    DataKeyNames="ID" OnSelectedIndexChanged="grdParameters_SelectedIndexChanged">
                    <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" />
                    <%--"#E7E7FF"--%>
                    <Columns>
                        <asp:TemplateField HeaderText="Plot" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:ImageButton runat="server" ImageUrl="/App_Themes/Default/ButtonImages/plot.png"
                                    ID="imgbtn1" CommandName="Select" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:BoundField DataField="Name" HeaderText="Staname" />
                        <asp:BoundField DataField="Parname" HeaderText="Type" />
                        <asp:BoundField DataField="Starting" HeaderText="From" DataFormatString="{0:yyyy-MM-dd HH:mm}"
                            ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="Ending" HeaderText="To" DataFormatString="{0:yyyy-MM-dd HH:mm}"
                            ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="Pairs" HeaderText="Pairs" ItemStyle-HorizontalAlign="Center" />
                        <asp:BoundField DataField="RMSError" HeaderText="RMS Error" ItemStyle-HorizontalAlign="Center" />

                        <asp:TemplateField HeaderText="RangeAverage" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                            <HeaderTemplate>
                                <table style="width:100%;border:1px;border-color:White">
                                    <tr>
                                        <td colspan="3" align="center">
                                            Average
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width:35%;margin-left:15px" >
                                            Data
                                        </td>
                                        <td style="width:35%;margin-left:15px">
                                            Model
                                        </td>
                                        <td style="width:30%;margin-left:15px">
                                            Diff
                                        </td>
                                    </tr>
                                </table>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <table style="width:100%;border:1px">
                                    <tr>
                                        <td style="width:35%;margin-left:15px">
                                            <%# Eval("DataAverage")%>
                                        </td>
                                        <td style="width:35%;margin-left:15px">
                                            <%# Eval("ModelAverage")%>
                                        </td>
                                        <td style="width:30%;margin-left:15px">
                                            <%# Eval("DiffAverage") %>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="RangeAverage" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" >
                            <HeaderTemplate>
                                <table style="width:100%;border:1px;border-color:White">
                                    <tr>
                                        <td colspan="3" align="center">
                                            Month-To-Date Average
                                        </td>
                                    </tr>
                                    <tr>
                                        <td style="width:35%;margin-left:15px" >
                                            Data
                                        </td>
                                        <td style="width:35%;margin-left:15px">
                                            Model
                                        </td>
                                        <td style="width:30%;margin-left:15px">
                                            Diff
                                        </td>
                                    </tr>
                                </table>
                            </HeaderTemplate>
                            <ItemTemplate>
                                <table style="width:100%;border:1px">
                                    <tr>
                                        <td style="width:35%;margin-left:15px">
                                            <%# Eval("DataAverage_Month")%>
                                        </td>
                                        <td style="width:35%;margin-left:15px">
                                            <%# Eval("ModelAverage_Month")%>
                                        </td>
                                        <td style="width:30%;margin-left:15px">
                                            <%# Eval("DiffAverage_Month") %>
                                        </td>
                                    </tr>
                                </table>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                    <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                    <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                    <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                    <AlternatingRowStyle BackColor="#E9E9E9" />
                    <%--"#F7F7F7"--%>
                </asp:GridView>
                <%-- <cc1:CollectionPager ID="col" runat="server" PageSize="10" ResultsFormat="<%$ Resources:Resource, DisplayPaging %>"
                BackText="<%$ Resources:Resource, BackText %>" FirstText="<%$ Resources:Resource, FirstText %>"
                LastText="<%$ Resources:Resource, LastText %>" NextText="<%$ Resources:Resource, NextText %>"
                LabelText="<%$ Resources:Resource, LabelText %>" BackNextDisplay="HyperLinks"
                PageNumbersDisplay="Numbers" PagingMode="PostBack" UseSlider="True" HideOnSinglePage="False"
                MaxPages="100000" ShowFirstLast="True">
            </cc1:CollectionPager>--%>
            </td>
        </tr>
        <tr>
            <td colspan="2">
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <h2>
                    <asp:Label runat="server" ID="lblDailyReport" Text=""></asp:Label></h2>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                <asp:GridView ID="grdDailyReport" runat="server" AutoGenerateColumns="False" BackColor="White"
                    BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" PagerSettings-Mode="NumericFirstLast"
                    CellPadding="3" HorizontalAlign="Center">
                    <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" />
                    <%--"#E7E7FF"--%>
                    <Columns>
                        <asp:BoundField DataField="UTC" HeaderText="Date" DataFormatString="{0:yyyy-MM-dd HH:mm}" />
                        <asp:BoundField DataField="output" HeaderText="Model Actual" DataFormatString="{0:f2}"
                            ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField DataField="Realtime" HeaderText="Observed" DataFormatString="{0:f2}"
                            ItemStyle-HorizontalAlign="Right" />
                        <asp:BoundField DataField="Comparison" HeaderText="Comparison of Daily Averages"
                            DataFormatString="{0:f2}" ItemStyle-HorizontalAlign="Right" />
                    </Columns>
                    <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                    <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                    <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                    <AlternatingRowStyle BackColor="#E9E9E9" />
                    <%--"#F7F7F7"--%>
                </asp:GridView>
                <%-- <cc1:CollectionPager ID="col" runat="server" PageSize="10" ResultsFormat="<%$ Resources:Resource, DisplayPaging %>"
                BackText="<%$ Resources:Resource, BackText %>" FirstText="<%$ Resources:Resource, FirstText %>"
                LastText="<%$ Resources:Resource, LastText %>" NextText="<%$ Resources:Resource, NextText %>"
                LabelText="<%$ Resources:Resource, LabelText %>" BackNextDisplay="HyperLinks"
                PageNumbersDisplay="Numbers" PagingMode="PostBack" UseSlider="True" HideOnSinglePage="False"
                MaxPages="100000" ShowFirstLast="True">
            </cc1:CollectionPager>--%>
            </td>
        </tr>
    </table>
    <span id="dummy" runat="server" />
    <asp:Panel ID="ModalPanel" runat="server" Style="border: 1px solid #000; width: 800px;
        height: 550px; margin: 20px; background-color: White">
        <table>
            <tr>
                <td>
                    <asp:Chart ID="Chart1" runat="server" BorderlineDashStyle="Solid" BackGradientStyle="TopBottom"
                        BackSecondaryColor="White" Height="500px" Width="760px">
                        <Titles>
                            <asp:Title Name="Title1" Text="Alabama power" Alignment="TopCenter" Font="Verdana, 12pt, style=Bold">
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
                <td align="right">
                    <asp:ImageButton ID="btnReturn" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btReturn.png" />
                </td>
            </tr>
        </table>
        <br />
    </asp:Panel>
    <cc1:ModalPopupExtender ID="mpe" runat="server" TargetControlID="dummy" PopupControlID="ModalPanel"
        CancelControlID="btnReturn" />
    </span>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
