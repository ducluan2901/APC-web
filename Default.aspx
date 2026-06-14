<%@ Page Title="Home Page" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true"
    Inherits="_Default" CodeBehind="Default.aspx.cs" %>

<asp:Content ID="HeaderContent" runat="server" ContentPlaceHolderID="HeadContent">
</asp:Content>
<asp:Content ID="BodyContent" runat="server" ContentPlaceHolderID="MainContent">
    <h2 align=center>Welcome to Alabama Power Real-time Temperature Modeling System</h2>
<p align=center>Please click on red or blue highlighted locations for further information.</p>
    <table width="100%">
        <tr>
            <td align=center>
            <p><img src="App_Themes/Default/Images/APC_Maps.png"  width="465" height="750" alt="APC Map" usemap="#apcmap"/></p>
	<map name="apcmap">
	<area shape="rect" coords="272,238,287,253" href="/Admin/LayMap.aspx" alt="Logan Martin">
	<area shape="rect" coords="293,242,389,253" href="/Admin/LayMap.aspx" alt="Logan Martin">
	<area shape="rect" coords="251,271,266,286" href="/Admin/LayMap.aspx" alt="EC Gaston">
	<area shape="rect" coords="211,269,250,288" href="/Admin/LayMap.aspx" alt="EC Gaston">
	<area shape="rect" coords="244,310,259,325" href="/Admin/LayMap.aspx" alt="Lay Dam">
	<area shape="rect" coords="197,316,244,325" href="/Admin/LayMap.aspx" alt="Lay Dam">
	</map>
            </td>
        </tr>
    </table>
  
    
</asp:Content>
