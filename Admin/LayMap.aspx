<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="LayMap.aspx.cs" Inherits="APCWeb.Admin.LayMap" %>
<%@ Register Assembly="CollectionPager" Namespace="SiteUtils" TagPrefix="cc1" %>
<%@ Register Assembly="DateTimePicker" Namespace="DateTimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
 <script type="text/javascript" src="http://maps.google.com/maps/api/js?sensor=false"></script>
    <script type="text/javascript">
        function initialize() {
            var point = new google.maps.LatLng(33.15, -86.45);
            var myOptions = {
                zoom: 10,
                center: point,
                mapTypeId: google.maps.MapTypeId.TERRAIN
            }; /* ROADMAP, SATELLITE, HYBRID */

            var map = new google.maps.Map(document.getElementById("map"), myOptions);
            var locations = [['NPDES Buoy', 33.231483, -86.462917, 84, 8, 'Buoy_NPDES.png'],
		['EC Gaston', 33.242956, -86.459189, 72, 64, 'EC-Gaston.png'],
		['Logan Martin Dam', 33.42611, -86.337778, 106, 98, 'Dam_LM.png'],
		['Lay Dam', 32.96361, -86.518611, 67, 8, 'Dam_Lay.png']];
            var icons = Array();
            //var lst = document.getElementById("lst");
            for (k = 0; k < locations.length; k++) {
                icons[k] = new google.maps.MarkerImage('/App_Themes/Default/Images/' + locations[k][5],
			new google.maps.Size(locations[k][3], 16),
			new google.maps.Point(0, 0),
			new google.maps.Point(locations[k][4], 15));
                var point = new google.maps.LatLng(locations[k][1], locations[k][2]);
                var marker = new google.maps.Marker({
                    position: point,
                    map: map,
                    icon: icons[k],
                    title: locations[k][0]
                });
                //var opt = new Option(locations[k][0], k);
                //document.forms['frm'].lst.options.add(opt);
                //lst.options.add(opt);
            }
        }
        function selectLocation() {
            var k = document.forms['frm'].lst.value;
            if (k) {
            }
        }
        window.onload = function () { initialize(); }
    </script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
<h2 align="center">
        Lay Reservoir</h2>
    <table width="100%">
        <tr>
            <td width="54%">
                <div id="map" style="width: 450px; height: 540px">
                </div>
            </td>
            <td valign="top" align="left">
<%--                <form name="frm" method="GET" action="#" target="_blank">
                Select a location:<select id="lst" name="lst" onchange="selectLocation()"></select>
                </form>
                <br />
                <br />--%>
                                <asp:Chart ID="Chart1" runat="server" BorderlineDashStyle="Solid" BackGradientStyle="TopBottom"
                    BackSecondaryColor="White" Height="300px" Width="400px">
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
                    </ChartAreas>
                </asp:Chart>
            </td>
        </tr>
    </table>

</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
