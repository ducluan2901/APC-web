<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="RealtimeData.aspx.cs" Inherits="APCWeb.Admin.RealtimeData" EnableSessionState="True"
    EnableViewState="true" %>

<%@ Register Assembly="CollectionPager" Namespace="SiteUtils" TagPrefix="cc1" %>
<%@ Register Assembly="DateTimePicker" Namespace="DateTimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <table width="100%">
        <tr>
            <td align="center">
                <h1>Real-Time Data</h1>
                <br />
            </td>
        </tr>
        <tr>
            <td>
                <div class="fieldContainer">
                    <!-- Content in here -->
                    <table style="top: -15px; width: 100%">
                        <tr>
                            <td style="border-bottom: 3px solid #cecece;">
                                <b>Time</b>
                            </td>
                            <td style="border-bottom: 3px solid #cecece;">
                                <b>Data</b>
                            </td>
                            <td style="border-bottom: 3px solid #cecece;">
                                <b>Location and Parameter</b>
                            </td>
                            <td></td>
                        </tr>
                        <tr>
                            <td>From:
                                <asp:TextBox ID="txtFrom" runat="server" Width="75px" />
                                <cc1:CalendarExtender ID="CalendarExtenderFrom" TargetControlID="txtFrom" runat="server"
                                    Format="yyyy-MM-dd" EnableViewState="false">
                                </cc1:CalendarExtender>
                                To:
                                <asp:TextBox ID="txtTo" runat="server" Width="75px" />
                                <cc1:CalendarExtender ID="CalendarExtenderTo" TargetControlID="txtTo" runat="server"
                                    Format="yyyy-MM-dd" EnableViewState="false">
                                </cc1:CalendarExtender>
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdTimeCDT" runat="server" GroupName="viewoptiontime" Text="CDT"
                                    Checked="true" />
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdTimeCST" runat="server" GroupName="viewoptiontime" Text="CST" />
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdTimeUTC" runat="server" GroupName="viewoptiontime" Text="UTC" />
                            </td>
                            <td>
                                <asp:RadioButton ID="rdRawData" runat="server" GroupName="viewoption" Text="Raw data"
                                    Checked="true" />
                                &nbsp;&nbsp;
                                <asp:RadioButton ID="rdProcessedData" runat="server" GroupName="viewoption" Text="Processed data" />
                            </td>
                            <td>
                                <asp:DropDownList ID="lstStation" runat="server" DataValueField="Location" DataTextField="Location"
                                    AutoPostBack="true" AppendDataBoundItems="true" Width="110px" OnSelectedIndexChanged="lstStation_SelectedIndexChanged">
                                    <asp:ListItem Text="Select location" Value="0" />
                                </asp:DropDownList>
                                &nbsp;&nbsp;<asp:DropDownList ID="lstParams" runat="server" DataValueField="Parameter"
                                    DataTextField="Parameter" AppendDataBoundItems="true" Width="120px">
                                </asp:DropDownList>
                                &nbsp;&nbsp;
                            </td>
                            <td>
                                <asp:ImageButton ID="btnSearch" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSearch.png"
                                    OnClick="btnSearch_Click" />
                            </td>
                        </tr>
                    </table>
                </div>
                <br />
                <!-- Closing fieldContainer -->
                <table width="100%">
                    <tr>
                        <td>
                            <asp:Label runat="server" ID="lblStatus"></asp:Label>
                        </td>
                        <td>
                            <asp:UpdateProgress ID="updProgress" runat="server">
                                <ProgressTemplate>
                                    <img alt="progress" src="../../images/loadinfo1.gif" />
                                    Loading...
                                </ProgressTemplate>
                            </asp:UpdateProgress>
                        </td>
                        <td style="float: right; margin-top: -12px">
                            <asp:ImageButton ID="btnSubmit" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/Plot.png"
                                OnClick="btnSubmit_Click" />
                            <asp:ImageButton ID="btnDownload" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/download.png"
                                OnClick="btnDownload_Click" />
                        </td>
                    </tr>
                </table>
                <hr />
            </td>
        </tr>
    </table>
    <asp:UpdatePanel ID="UpdatePanel1" runat="server">
        <ContentTemplate>
            <table width="100%">
                <tr>
                    <td colspan="2">
                        <asp:GridView ID="grdParameters" runat="server" AutoGenerateColumns="False" Width="99%"
                            BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                            PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Center"
                            OnRowDataBound="grdParameters_RowDataBound" OnRowCreated="grdParameters_RowCreated">
                            <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" />
                            <%--"#E7E7FF"--%>
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkStatus" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="16px" />
                                    <ItemStyle HorizontalAlign="Center" Width="16px" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="HeaderDesc" HeaderText="Description" />
                                <asp:BoundField DataField="Header" HeaderText="Header" />
                                <asp:TemplateField HeaderText="Y2">
                                    <ItemTemplate>
                                        <asp:CheckBox ID="chkY" runat="server" />
                                    </ItemTemplate>
                                    <HeaderStyle HorizontalAlign="Center" Width="16px" />
                                    <ItemStyle HorizontalAlign="Center" Width="16px" />
                                </asp:TemplateField>
                                <asp:BoundField DataField="Units" HeaderText="Units" />
                                <asp:BoundField DataField="FileName" HeaderText="File Name" />
                                <asp:BoundField DataField="myStation" HeaderText="Location" />
                                <asp:BoundField DataField="MinDate" HeaderText="From" DataFormatString="{0:yyyy-MM-dd HH:mm}"
                                    HtmlEncode="false" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="90px" />
                                <asp:BoundField DataField="MaxDate" HeaderText="To" DataFormatString="{0:yyyy-MM-dd HH:mm}"
                                    HtmlEncode="false" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="90px" />
                                <asp:BoundField DataField="MinValue" HeaderText="Min" DataFormatString="{0:f2}" HeaderStyle-HorizontalAlign="Right"
                                    ItemStyle-HorizontalAlign="Right" ItemStyle-Width="40px" />
                                <asp:BoundField DataField="MaxValue" HeaderText="Max" DataFormatString="{0:f2}" HeaderStyle-HorizontalAlign="Right"
                                    ItemStyle-HorizontalAlign="Right" ItemStyle-Width="40px" />
                                <asp:BoundField DataField="AvgValue" HeaderText="Avg" DataFormatString="{0:f2}" HeaderStyle-HorizontalAlign="Right"
                                    ItemStyle-HorizontalAlign="Right" ItemStyle-Width="40px" />
                                <asp:TemplateField HeaderText="Invalid / Valid / Total points" ItemStyle-HorizontalAlign="Center"
                                    ItemStyle-Width="140px">
                                    <ItemTemplate>
                                        <%# Eval("badpoints") + " / " + Eval("goodpoints") + " / " + Eval("totalpoints")%>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:BoundField DataField="Status" HeaderText="Status" HeaderStyle-HorizontalAlign="Center"
                                    ItemStyle-HorizontalAlign="Center" />
                            </Columns>
                            <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" />
                            <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                            <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                            <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                            <AlternatingRowStyle BackColor="#E9E9E9" />
                            <%--"#F7F7F7"--%>
                        </asp:GridView>
                        <%--"#E7E7FF"--%>
                    </td>
                </tr>
            </table>
        </ContentTemplate>
        <Triggers>
            <asp:AsyncPostBackTrigger ControlID="btnSearch" EventName="Click" />
        </Triggers>

    </asp:UpdatePanel>
    <span id="dummy" runat="server" />
    <asp:Panel ID="ModalPanel" runat="server" Style="border: 1px solid #000; margin: 20px; background-color: White" Height="639px" Width="841px">
        <table>
            <tr>
                <td>
                    <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                        <ContentTemplate>
                            <asp:Chart ID="Chart1" runat="server" BorderlineDashStyle="Solid" BackGradientStyle="TopBottom"
                                BackSecondaryColor="White" Height="500px" Width="760px">
                                <Titles>
                                    <asp:Title Name="Title1" Text="Alabama power" Alignment="TopCenter" Font="timesnewroman, 12pt, style=Bold">
                                    </asp:Title>
                                </Titles>
                                <Legends>
                                    <asp:Legend TitleFont="Microsoft Sans Serif, 8pt, style=Bold" BackColor="Transparent"
                                        Font="timesnewroman, 8pt" IsTextAutoFit="False" Enabled="true" Name="Default"
                                        Docking="Top">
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
                                        <AxisY2 TitleForeColor="Green" TitleFont="timesnewroman, 10pt, style=Bold">
                                            <LabelStyle Format="F2" />
                                            <MajorGrid LineColor="Silver" LineDashStyle="Solid" />
                                        </AxisY2>
                                    </asp:ChartArea>
                                </ChartAreas>
                            </asp:Chart>

                            <span id="dummy1" runat="server" /><span id="dummy0" runat="server" />
                            <asp:Button ID="btnExportData" runat="server" OnClick="btnExportData_Click" Text="Export" ToolTip="Export data to file" />
                            &nbsp;&nbsp;&nbsp;
        <asp:Button ID="Button2" runat="server" Text="Button" />
                            &nbsp;
        <asp:Button ID="Button3" runat="server" Text="Button" />
                            &nbsp;
        <asp:Button ID="Button4" runat="server" Text="Button" />
                            &nbsp;
        <asp:Button ID="Button5" runat="server" Text="Button" />
                            </span></span>
                            
    
                        </ContentTemplate>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnSubmit" EventName="Click" />
                        </Triggers>
                        <Triggers>
                            <asp:AsyncPostBackTrigger ControlID="btnExportData" EventName="Click" />
                        </Triggers>
                    </asp:UpdatePanel>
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
    <%--<cc1:ModalPopupExtender ID="mpe" runat="server" TargetControlID="dummy" PopupControlID="ModalPanel"
        CancelControlID="btnReturn" CacheDynamicResults="True" Drag="True" DropShadow="True" />--%>
    </span>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
    <script type = "text/javascript" src = "https://www.gstatic.com/charts/loader.js">
</script>
<script type = "text/javascript">
    google.charts.load('current', { packages: ['corechart', 'line'] });
</script>
    <div id = "container4" style = "width: 550px; height: 400px; margin: 0 auto">
  </div>
                            <script language = "JavaScript">
                                function drawChart() {
                                    // Define the chart to be drawn.
                                    var data = new google.visualization.DataTable();
                                    data.addColumn('string', 'Month');
                                    data.addColumn('number', 'Tokyo');
                                    data.addColumn('number', 'New York');
                                    data.addColumn('number', 'Berlin');
                                    data.addColumn('number', 'London');
                                    data.addRows([
                                        ['Jan', 7.0, -0.2, -0.9, 3.9],
                                        ['Feb', 6.9, 0.8, 0.6, 4.2],
                                        ['Mar', 9.5, 5.7, 3.5, 5.7],
                                        ['Apr', 14.5, 11.3, 8.4, 8.5],
                                        ['May', 18.2, 17.0, 13.5, 11.9],
                                        ['Jun', 21.5, 22.0, 17.0, 15.2],

                                        ['Jul', 25.2, 24.8, 18.6, 17.0],
                                        ['Aug', 26.5, 24.1, 17.9, 16.6],
                                        ['Sep', 23.3, 20.1, 14.3, 14.2],
                                        ['Oct', 18.3, 14.1, 9.0, 10.3],
                                        ['Nov', 13.9, 8.6, 3.9, 6.6],
                                        ['Dec', 9.6, 2.5, 1.0, 4.8]
                                    ]);

                                    // Set chart options
                                    var options = {
                                        'title': 'Average Temperatures of Cities',
                                        hAxis: {
                                            title: 'Month'
                                        },
                                        vAxis: {
                                            title: 'Temperature'
                                        },
                                        'width': 550,
                                        'height': 400
                                    };

                                    // Instantiate and draw the chart.
                                    var chart = new google.visualization.LineChart(document.getElementById('container'));
                                    chart.draw(data, options);
                                }
                                google.charts.setOnLoadCallback(drawChart);
      </script>
</asp:Content>
