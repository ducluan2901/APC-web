<%@ Control Language="C#" AutoEventWireup="true" CodeBehind="ScenarioHeader.ascx.cs"
    Inherits="APCWeb.Admin.ScenarioHeader" %>
<div class="notes">
    <table width="100%">
        <tr>
            <%--<td align="center" id="tdSchemeParam" runat="server">
                <a href="SchemeParam.aspx">
                    <asp:Image ID="imgSchemeParam" runat="server" ImageUrl="~/App_Themes/Default/Images/scheme-parameters.png" />
                </a>
                <br>
                <b><a href="SchemeParam.aspx">
                    <asp:Label ID="lblSchemeParam" runat="server" Text="Base Inputs"></asp:Label></b><br>
                </a>
                <br>
            </td>
            <td align="center" id="td3" runat="server">
                    <a href="ScenarioConfiguration.aspx">
                        <asp:Image ID="Image1" runat="server" ImageUrl="~/App_Themes/Default/Images/starting-time.png" />
                    </a>
                    <br>
                    <b><a href="ScenarioConfiguration.aspx">
                        <asp:Label ID="lblScenarioConfigurations"  runat="server"
                            Text="Starting Time"></asp:Label></b><br>
                    </a>
                    <br>
                </td>
                <td align="center" id="td1" runat="server">
                    <a href="ScenarioAtmospheric.aspx">
                        <asp:Image ID="imgScenarioAtmospheric" runat="server" ImageUrl="~/App_Themes/Default/Images/atmosphenic.png" />
                    </a>
                    <br>
                    <b><a href="ScenarioAtmospheric.aspx">
                        <asp:Label ID="lblScenarioAtmospheric" runat="server"
                            Text="Atmospheric Data"></asp:Label></b><br>
                    </a>
                    <br>
                </td>
                <td align="center" id="td2" runat="server">
                    <a href="ScenarioTemperature.aspx">
                        <asp:Image ID="imgScenarioTemperature" runat="server" ImageUrl="~/App_Themes/Default/Images/Temperature.png" />
                    </a>
                    <br>
                    <b><a href="ScenarioTemperature.aspx">
                        <asp:Label ID="lblScenarioTemperature" runat="server" Text="Water Temperature"></asp:Label></b><br>
                    </a>
                    <br>
                </td>--%>
            <td align="center">
                <a href="SchemeBuilder.aspx">
                    <asp:Image ID="imgSchemeBuilder" runat="server" ImageUrl="~/App_Themes/Default/Images/scheme-builder.png" /></a><br>
                <b><a href="SchemeBuilder.aspx">
                    <asp:Label ID="lblSchemeBuilder" runat="server" Text="Build Schemes"></asp:Label></b><br>
                </a><br>
            </td>
            <td align="center">
                <a href="ScenarioBuilder.aspx">
                    <asp:Image ID="img" runat="server" ImageUrl="~/App_Themes/Default/Images/scenario-builders.png" /></a><br>
                <b><a href="ScenarioBuilder.aspx">
                    <asp:Label ID="lblScenarioBuilder" runat="server" Text="Build Scenarios"></asp:Label></b><br>
                </a><br>
            </td>
            <td align="center" id="tdScenarioLaunching" runat="server">
                <a href="ScenarioLaunching.aspx">
                    <asp:Image ID="imgScenarioLaunching" runat="server" ImageUrl="~/App_Themes/Default/Images/scenario-launching.png" /></a><br>
                <b><a href="ScenarioLaunching.aspx">
                    <asp:Label ID="lblScenarioLaunching" runat="server" Text="Launch Scenarios"></asp:Label></b><br>
                </a><br>
            </td>
        </tr>
    </table>
</div>
