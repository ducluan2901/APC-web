<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="TestPage.aspx.cs" Inherits="APCWeb.TestPage" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.3.2/jquery.min.js"></script>
    <script type="text/javascript" src="Scripts/animatedcollapse.js">

        /***********************************************
        * Animated Collapsible DIV v2.4- (c) Dynamic Drive DHTML code library (www.dynamicdrive.com)
        * This notice MUST stay intact for legal use
        * Visit Dynamic Drive at http://www.dynamicdrive.com/ for this script and 100s more
        ***********************************************/

    </script>
    <script type="text/javascript">

        animatedcollapse.addDiv('jason', 'fade=1,height=260px')
        //        animatedcollapse.addDiv('kelly', 'fade=1,height=100px')
        //        animatedcollapse.addDiv('michael', 'fade=1,height=120px')

        //        animatedcollapse.addDiv('cat', 'fade=0,speed=400,group=pets')
        //        animatedcollapse.addDiv('dog', 'fade=0,speed=400,group=pets,persist=1,hide=1')
        //        animatedcollapse.addDiv('rabbit', 'fade=0,speed=400,group=pets,hide=1')

        animatedcollapse.ontoggle = function ($, divobj, state) { //fires each time a DIV is expanded/contracted
            //$: Access to jQuery
            //divobj: DOM reference to DIV being expanded/ collapsed. Use "divobj.id" to get its ID
            //state: "block" or "none", depending on state
        }

        animatedcollapse.init()
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <asp:Label ID="lblResult" runat="server"></asp:Label>
    <br />

    <cc1:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
    </cc1:ToolkitScriptManager>
    <div>
<%--        <asp:UpdatePanel ID="UpdatePanel2" runat="server">
            <ContentTemplate>--%>
                <asp:Chart ID="Chart1" runat="server" BorderlineDashStyle="Solid" BackGradientStyle="TopBottom"
                    BackSecondaryColor="White" Height="300px" Width="500px">
                    <ChartAreas>
                        <asp:ChartArea Name="ChartAreas1" runat="server">
                        </asp:ChartArea>
                    </ChartAreas>
                    <Titles>
                        <asp:Title Name="Title1" Text="Alabama power" Alignment="TopCenter" Font="Verdana, 12pt, style=Bold">
                        </asp:Title>
                    </Titles>
                    <Legends>
                        <asp:Legend TitleFont="Microsoft Sans Serif, 8pt, style=Bold" BackColor="Transparent"
                            Font="Trebuchet MS, 8.25pt, style=Bold" IsTextAutoFit="False" Enabled="true"
                            Name="Default">
                        </asp:Legend>
                    </Legends>
                    <Series>
                    </Series>
                    <ChartAreas>
                    </ChartAreas>
                </asp:Chart>
                <br />
                <a href="javascript:animatedcollapse.toggle('jason')" id="hrefToggle" runat="server">Chart Setting</a><%-- | <a href="javascript:animatedcollapse.show('jason')">Slide Down</a> | <a href="javascript:animatedcollapse.hide('jason')">Slide Up</a>--%>
                <div id="jason" style="width: 530px; background: #FFFFCC; display: none">
                    <table id="chartsetting">
                        <tr>
                            <td>
                                <fieldset>
                                    <legend>Axis X</legend>
                                    <table id="axisX">
                                        <tr>
                                            <td>
                                                Title
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAxisX_Title" runat="server" Width="50px" />
                                            </td>
                                            <td>
                                                TitleForeColor
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAxisX_TitleForeColor" runat="server" Width="50px" />
                                                <cc1:ColorPickerExtender ID="txtAxisX_TitleForeColor_ColorPickerExtender" TargetControlID="txtAxisX_TitleForeColor"
                                                    Enabled="True" runat="server">
                                                </cc1:ColorPickerExtender>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                LineColor
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAxisX_LineColor" runat="server" Width="50px" />
                                                <cc1:ColorPickerExtender ID="txtAxisX_LineColor_ColorPickerExtender" TargetControlID="txtAxisX_LineColor"
                                                    Enabled="True" runat="server">
                                                </cc1:ColorPickerExtender>
                                            </td>
                                            <td>
                                                Grid Line Color
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAxisX_GridLineColor" runat="server" Width="50px" />
                                                <cc1:ColorPickerExtender ID="txtAxisX_GridLineColor_ColorPickerExtender" TargetControlID="txtAxisX_GridLineColor"
                                                    Enabled="True" runat="server">
                                                </cc1:ColorPickerExtender>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                            <td>
                                <fieldset>
                                    <legend>Axis Y</legend>
                                    <table id="Table1">
                                        <tr>
                                            <td>
                                                Title
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAxisY_Title" runat="server" Width="50px" />
                                            </td>
                                            <td>
                                                TitleForeColor
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAxisY_TitleForeColor" runat="server" Width="50px" />
                                                <cc1:ColorPickerExtender ID="txtAxisY_TitleForeColor_ColorPickerExtender" TargetControlID="txtAxisY_TitleForeColor"
                                                    Enabled="True" runat="server">
                                                </cc1:ColorPickerExtender>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                LineColor
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAxisY_LineColor" runat="server" Width="50px" />
                                                <cc1:ColorPickerExtender ID="txtAxisY_LineColor_ColorPickerExtender" TargetControlID="txtAxisY_LineColor"
                                                    Enabled="True" runat="server">
                                                </cc1:ColorPickerExtender>
                                            </td>
                                            <td>
                                                Grid Line Color
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtAxisY_GridLineColor" runat="server" Width="50px" />
                                                <cc1:ColorPickerExtender ID="txtAxisY_GridLineColor_ColorPickerExtender" TargetControlID="txtAxisY_GridLineColor"
                                                    Enabled="True" runat="server">
                                                </cc1:ColorPickerExtender>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td colspan="2">
                                <fieldset>
                                    <legend>Series</legend>
                                    <table id="Series">
                                        <tr>
                                            <td>
                                                ChartType
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlSeriesChartType" runat="server" Width="200px">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                BorderWidth
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSeriesBorderWidth" runat="server" Width="50px"></asp:TextBox>
                                                <asp:CompareValidator ID="txtSeriesBorderWidthCompareValidator" runat="server" ControlToValidate="txtSeriesBorderWidth"
                                                    ErrorMessage="Enter Numeric Value" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td>
                                                MarkerStyle
                                            </td>
                                            <td>
                                                <asp:DropDownList ID="ddlMarkerStyle" runat="server" Width="200px">
                                                </asp:DropDownList>
                                            </td>
                                            <td>
                                                MarkerSize
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtSeriesMarkerSize" runat="server" Width="50px"></asp:TextBox>
                                                <asp:CompareValidator ID="txtSeriesMarkerSizeCompareValidator" runat="server" ControlToValidate="txtSeriesMarkerSize"
                                                    ErrorMessage="Enter Numeric Value" Operator="DataTypeCheck" Type="Integer"></asp:CompareValidator>
                                            </td>
                                        </tr>
                                    </table>
                                </fieldset>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                <%--<asp:Button ID="btnRefresh" OnClientClick="this.blur();" runat="server" Text="Button" />--%>
                                <asp:ImageButton ID="btnAccept" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSave.png"
                                    OnClick="btnAccept_Click" />
                            </td>
                            <td>
                            </td>
                        </tr>
                    </table>
                </div>
<%--            </ContentTemplate>
            <Triggers>
                <asp:AsyncPostBackTrigger ControlID="btnAccept" EventName="Click" />
            </Triggers>
        </asp:UpdatePanel>--%>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
