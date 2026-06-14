<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="Configuration.aspx.cs" Inherits="APCWeb.Admin.FoldersConfiguration" %>

<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../Scripts/scrolltopcontrol.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">

         <table width="100%">
        <tr>
            <td align="center">
                <h1>
                    Configuration</h1>
                <br />
            </td>
        </tr>
    </table>

    <div id="carbonForm">
        <h2>
            Folders</h2>
        <!-- Title -->
        <div class="fieldContainer">
            <table width="100%">
                <tr>
                    <td>
                        Working Folder
                    </td>
                    <td>
                        <asp:TextBox ID="txtWorkingFolder" runat="server" Width="100%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="40%">
                        Incomming Interval (minutes)
                    </td>
                    <td width="60%">
                        <asp:TextBox ID="nudIncomming_Interval" runat="server" Width="100%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="40%">
                        Real-time Interval (minutes)
                    </td>
                    <td width="60%">
                        <asp:TextBox ID="nudInput_Interval" Width="100%" runat="server"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="40%">
                        Scenario Interval (minutes)
                    </td>
                    <td width="60%">
                        <asp:TextBox ID="nudScenario_Interval" Width="100%" runat="server"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>
        <!-- Closing fieldContainer -->
    </div>
    <div id="carbonForm">
        <h2>
            Send Email</h2>
        <div class="fieldContainer">
            <table width="100%">
                 <tr>
                    <td>
                        Email host:
                    </td>
                    <td>
                        <asp:TextBox ID="txtemail_host" runat="server" Width="80%"></asp:TextBox>
                    </td>
                    <td>
                        Email port:
                    </td>
                    <td>
                        <asp:TextBox ID="txtemail_port" runat="server" Width="80%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Email account:
                    </td>
                    <td>
                         <asp:TextBox ID="txtemail_account" runat="server" Width="80%"></asp:TextBox>
                    </td>
                    <td>
                        Email password:
                    </td>
                    <td>
                        <asp:TextBox ID="txtemail_password" runat="server" Width="80%" TextMode="Password"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td>
                        Email title:
                    </td>
                    <td>
                        <asp:TextBox ID="txtemail_role" runat="server" Width="80%"></asp:TextBox>
                    </td>
                    <td>
                        Email ssl:
                    </td>
                    <td>
                        <asp:checkbox ID="chkemail_ssl" runat="server" Width="80%"></asp:checkbox>
                    </td>
                </tr>
            </table>
        </div>
        <!-- Title -->
        <div class="fieldContainer">
            <table width="100%">
                <tr>
                    <td colspan=2>
                        <h3>Unit Commitment</h3>
                    </td>
                </tr>
                <tr>
                    <td>
                        Launched time:
                    </td>
                    <td>
                        <asp:TextBox ID="txtScenarioLaunchedTime" runat="server" Width="100%"></asp:TextBox>
                        For example: 00:45;12:30; 22:15
                    </td>
                </tr>
                <tr>
                    <td>
                        Report Status:
                    </td>
                    <td>
                        <asp:TextBox ID="txtEmailStatus" runat="server" Width="100%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="40%">
                        Report Error:
                    </td>
                    <td width="60%">
                        <asp:TextBox ID="txtEmailError" runat="server" Width="100%"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>
        <!-- Closing fieldContainer -->
        <br />
        <div class="fieldContainer">
            <table width="100%">
                <tr>
                    <td colspan=2>
                        <h3>Real-time</h3>
                    </td>
                </tr>
                <tr>
                    <td>
                        To:
                    </td>
                    <td>
                        <asp:TextBox ID="txtEmailRealtimeTo" runat="server" Width="100%"></asp:TextBox>
                    </td>
                </tr>
                <tr>
                    <td width="40%">
                        CC:
                    </td>
                    <td width="60%">
                        <asp:TextBox ID="txtEmailRealtimeCC" runat="server" Width="100%"></asp:TextBox>
                    </td>
                </tr>
            </table>
        </div>
        <!-- Closing fieldContainer -->

    </div>
    <table width="100%">
        <tr>
            <td>
                <asp:Label ID="lblStatus" Text="status" runat="server"></asp:Label>
            </td>
            <td align="right">
                <asp:ImageButton ID="btnSave" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSave.png"
                    OnClick="btnSave_Click" />
            </td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
