<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ScenarioAtmospheric.aspx.cs" Inherits="APCWeb.Admin.ScenarioAtmospheric" %>

<%@ Register TagPrefix="uc" TagName="ScenarioHeader" Src="~/Admin/Scenario/Builder/ScenarioHeader.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   <script type="text/javascript" src="../../../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/scrolltopcontrol.js"></script>
    <script type="text/javascript">
        //    function ShowHideMappingTable() {
        //        alert('alo');
        //        var rdCSV = document.getElementById('<%= rdRealtime.ClientID %>');
        //        if (rdCSV.checked) {
        //            alert('rdRealtime');
        //            document.getElementById("tbMapping").style.display = '';
        //        } else {
        //            alert('other');
        //            document.getElementById("tbMapping").style.display = 'none';
        //        }
        //    }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <uc:ScenarioHeader ID="ScenarioHeader" runat="server" />
    <div class="notes">
        <table width="100%">
            <tr>
                <td colspan="4">
                    <font style="font-size:small; font-weight: bold;">The imported data should be overlap
                        time duration, from <label id="htmlFrom" runat="server" style="color:Red"></label> to <label id="htmlTo" runat="server" style="color:Red"></label></font>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <br />
                </td>
            </tr>
            <tr valign="top">
                <td colspan="2" width="50%">
                    <asp:RadioButton runat="server" ID="rdRealtime" Text="Get data from Realtime" Checked="true"
                        GroupName="Atmospheric" />
                </td>
                <td colspan="2" width="50%">
                    <asp:RadioButton runat="server" ID="rdCSVfile" Text="Get data from csv file" GroupName="Atmospheric" />
                    <asp:FileUpload ID="fuCSV" runat="server" />
                    <asp:Label ID="lblCSVFileName" Text="" runat="server"></asp:Label>
                    <asp:RequiredFieldValidator ID="valReq" runat="server" ControlToValidate="fuCSV"
                        ValidationGroup="up" ErrorMessage="REQUIRED<br />" />
                    <asp:RegularExpressionValidator runat="server" ID="valUpTest" ControlToValidate="fuCSV"
                        ValidationGroup="up" ErrorMessage="csv Files Only (.csv)" ValidationExpression="^(([a-zA-Z]:)|(\\{2}\w+)\$?)(\\(\w[\w].*))(.csv)$" /><br />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:ImageButton ID="btnViewData" OnClick="btnViewData_Click" OnClientClick="this.blur();"
                        runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btView.png" />Show
                    only top 5 rows ...
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lblMsg" Text="Please Select Proper File" runat="server" BorderColor="White"
                        Font-Bold="True" ForeColor="Red" Visible="false"></asp:Label>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:GridView ID="gvData" runat="server" Width="99%" BackColor="White" BorderColor="#E7E7FF"
                        BorderStyle="None" BorderWidth="1px" PagerSettings-Mode="NumericFirstLast" CellPadding="3"
                        HorizontalAlign="Center">
                        <HeaderStyle Width="10%" />
                        <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" Width="10%" />
                        <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                        <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                        <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                        <AlternatingRowStyle BackColor="#E9E9E9" />
                    </asp:GridView>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <table id="tbMapping" runat="server" width="100%">
                        <tr>
                            <td colspan="4">
                                Mapping columns
                            </td>
                        </tr>
                        <tr>
                            <td>
                                UTC time
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlUTC">
                                </asp:DropDownList>
                            </td>
                            <td>
                                Atmospheric pressure (mh)
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlPatm">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Air Temperature (C)
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlTdry">
                                </asp:DropDownList>
                            </td>
                            <td>
                                Humidity (%)
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlTwet">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Rain
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlRain">
                                </asp:DropDownList>
                            </td>
                            <td>
                                Evaporation
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlEvap">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Solar Radiation
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlSolsr">
                                </asp:DropDownList>
                            </td>
                            <td>
                                Cloud
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlCloud">
                                </asp:DropDownList>
                            </td>
                        </tr>
                        <tr>
                            <td>
                                Wind speed
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlWinds">
                                </asp:DropDownList>
                            </td>
                            <td>
                                Wind direction
                            </td>
                            <td>
                                <asp:DropDownList runat="server" ID="ddlWindd">
                                </asp:DropDownList>
                            </td>
                        </tr>
                    </table>
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:ImageButton ID="btnSave" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSave.png"
                        OnClick="btnSave_Click" />
                </td>
            </tr>
            <tr>
                <td colspan="4">
                    <asp:Label ID="lblStatus" runat="server" ForeColor="Red"></asp:Label>
                </td>
            </tr>
        </table>
    </div>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
