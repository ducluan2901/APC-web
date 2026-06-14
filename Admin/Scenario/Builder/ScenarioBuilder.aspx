<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="ScenarioBuilder.aspx.cs" Inherits="APCWeb.ScenarioBuilder" %>

<%@ Register TagPrefix="uc" TagName="ScenarioHeader" Src="~/Admin/Scenario/Builder/ScenarioHeader.ascx" %>
<%@ Register Assembly="CollectionPager" Namespace="SiteUtils" TagPrefix="cc1" %>
<%@ Register Assembly="DateTimePicker" Namespace="DateTimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="../../../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/scrolltopcontrol.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <script src="../../../Scripts/jquery-1.4.1.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(window).bind('load', function () {
            var headerChk = $(".chkHeader input");
            var itemChk = $(".chkItem input");
            headerChk.bind("click", function () {
                itemChk.each(function () { this.checked = headerChk[0].checked; })
            }
                   );
            itemChk.bind("click", function () { if ($(this).checked == false) headerChk[0].checked = false; });
        });
    </script>
    <uc:ScenarioHeader ID="ScenarioHeader" runat="server" />
    <%--    <table width="100%">
        <tr>
            <td style="display: none">
                User Name:
                <asp:DropDownList ID="cmbUser" runat="server" DataTextField="UserName" DataValueField="UserName"
                    Width="350px" OnSelectedIndexChanged="cmbUser_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Text="Select site:" Value="0" />
                </asp:DropDownList>
            </td>
            <td align="right">
                <asp:ImageButton ID="btnSubmit" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btView.png"
                    OnClick="btnSubmit_Click" /><asp:ImageButton ID="btnSave" OnClientClick="this.blur();"
                        runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSave.png" OnClick="btnSave_Click" />
            </td>
        </tr>
    </table>--%>
    <table width="100%">
        <tr>
            <td colspan="2">
                <h2>
                    List of Scenarios</h2>
                <br />
                <asp:GridView ID="grdList" runat="server" AutoGenerateColumns="False" DataKeyNames="ID"
                    OnRowCancelingEdit="grdList_RowCancelingEdit" OnRowEditing="grdList_RowEditing"
                    OnRowUpdating="grdList_RowUpdating" OnRowCommand="grdList_RowCommand" OnSelectedIndexChanged="grdList_SelectedIndexChanged"
                    ShowFooter="True" OnRowDeleting="grdList_RowDeleting" Width="99%" BackColor="White"
                    BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" PagerSettings-Mode="NumericFirstLast"
                    CellPadding="3" HorizontalAlign="Center">
                    <HeaderStyle Width="10%" />
                    <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" Width="10%" />
                    <Columns>
                         <asp:TemplateField HeaderText="Plot" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:ImageButton runat="server" ImageUrl="/App_Themes/Default/ButtonImages/plot.png"
                                    ID="imgbtn1" CommandName="Select" />
                            </ItemTemplate>
                        </asp:TemplateField>
<%--                        <asp:TemplateField HeaderText="ID" HeaderStyle-HorizontalAlign="Left" Visible="false">
                            <EditItemTemplate>
                                <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Scenario #" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="50px"
                            ItemStyle-Width="50px" FooterStyle-Width="50px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtName" runat="server" Text='<%# Bind("Name") %>' Width="50px"></asp:TextBox>
                                
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtNewName" runat="server" Width="50px"></asp:TextBox>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblName" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Description" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="600px"
                            ItemStyle-Width="600px" FooterStyle-Width="600px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description") %>'
                                    Width="600px"></asp:TextBox>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtNewDescription" runat="server" Width="600px"></asp:TextBox>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("Description") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="From CSV" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="60px"
                            ItemStyle-Width="60px" FooterStyle-Width="60px" Visible=false>
                            <EditItemTemplate>
                                <asp:CheckBox ID="chkCSV" runat="server" Checked='<%# Bind("isCSV") %>' />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:CheckBox ID="chkNewCSV" runat="server" />
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblCSV" runat="server" Text='<%# Bind("isCSV") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action" ShowHeader="False" HeaderStyle-HorizontalAlign="Center"
                            ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update"
                                    Text="Update"></asp:LinkButton>
                                <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel"
                                    Text="Cancel"></asp:LinkButton>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:LinkButton ID="lnkAdd" runat="server" CausesValidation="False" CommandName="Insert"
                                    Text="Insert"></asp:LinkButton>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit"
                                    Text="Edit"></asp:LinkButton>
                                    &nbsp;&nbsp;
                                    <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="False" CommandName="Delete"
                                    Text="Delete" OnClientClick="return confirm('Are you sure you want to delete this scenario?');"></asp:LinkButton>
                            </ItemTemplate>

                        </asp:TemplateField>
                       <%-- <asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ShowHeader="True" HeaderStyle-HorizontalAlign="Center"
                            ItemStyle-HorizontalAlign="Center" />--%>
                    </Columns>
                    <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" Width="10%" />
                    <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                    <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                    <AlternatingRowStyle BackColor="#E9E9E9" />
                </asp:GridView>
                <asp:HiddenField ID="HiddenSelectedListID" runat="server" />
            </td>
        </tr>
        <tr id="trDetail" runat="server">
            <td colspan="2">
                <table width="100%">
                    <tr>
                        <td align="left">
                            <h2>
                                Scenario Details</h2>
                        </td>
                        <td align="right">
                            <asp:ImageButton ID="btnPlot" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btnPlot.png"
                                OnClick="btnPlot_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2">
                            <asp:SqlDataSource ID="sourceSchemeParam" runat="server" ConnectionString="<%$ ConnectionStrings:APCConnectionString %>"
                                SelectCommand="SELECT ID,Name FROM [SchemeParam] order by ID"></asp:SqlDataSource>
                            <div style="width: 910px; overflow: scroll;">
                                <asp:GridView ID="grdDetail" runat="server" AutoGenerateColumns="False" DataKeyNames="ID"
                                    OnRowCancelingEdit="grdDetail_RowCancelingEdit" OnRowDataBound="grdDetail_RowDataBound"
                                    OnRowEditing="grdDetail_RowEditing" OnRowUpdating="grdDetail_RowUpdating" OnRowCommand="grdDetail_RowCommand"
                                    OnRowDeleting="grdDetail_RowDeleting" Width="99%" BackColor="White"
                                    BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" PagerSettings-Mode="NumericFirstLast"
                                    CellPadding="3" HorizontalAlign="Center">
                                    <HeaderStyle Width="10%" />
                                    <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" Width="10%" />
                                    <Columns>
<%--                                        <asp:TemplateField HeaderText="ID" HeaderStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Plot" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="40px"
                                            ItemStyle-Width="40px" FooterStyle-Width="40px">
                                            <HeaderTemplate>
                                                <asp:CheckBox runat="server" ID="chkHeader" CssClass="chkHeader" />
                                            </HeaderTemplate>
                                            <ItemTemplate>
                                                <asp:CheckBox runat="server" ID="chkItem" CssClass="chkItem" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
<%--                                        <asp:BoundField DataField="Param" HeaderText="Id">
                                            <ItemStyle CssClass="Invisible"></ItemStyle>
                                            <HeaderStyle CssClass="Invisible"></HeaderStyle>
                                        </asp:BoundField>--%>
                                        <asp:TemplateField HeaderText="Paramameters" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="200px"
                                            ItemStyle-Width="200px" FooterStyle-Width="200px">
                                            <EditItemTemplate>
                                                <asp:Label ID="lblParamID" runat="server" Text='<%# Bind("ParamName") %>'></asp:Label>
                                                <asp:DropDownList ID="cmbParam" AutoPostBack="true" DataTextField="Name" DataValueField="ID"
                                                    Enabled="false" Visible="false" runat="server" AppendDataBoundItems="true" DataSourceID="sourceSchemeParam"
                                                    SelectedValue='<%# Bind("Param") %>' />
                                            </EditItemTemplate>
<%--                                            <FooterTemplate>
                                                <asp:DropDownList ID="cmbNewParam" AutoPostBack="true" DataTextField="Name" DataValueField="ID"
                                                    runat="server" AppendDataBoundItems="true" DataSourceID="sourceSchemeParam" SelectedValue='<%# Bind("Param") %>'
                                                    Visible="false" />
                                            </FooterTemplate>--%>
                                            <ItemTemplate>
                                                <asp:Label ID="lblParam" runat="server" Text='<%# Bind("ParamName") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="250px" ItemStyle-Width="250px"
                                            FooterStyle-Width="250px">
                                            <HeaderTemplate>
                                                <table width="100%" style="border-width: thin; border-color: White">
                                                    <tr>
                                                        <td colspan="2" align="center">
                                                            Weekday
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td width="80%">
                                                            Scheme
                                                        </td>
                                                        <td>
                                                            Offset(hrs)
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <EditItemTemplate>
                                                <table width="100%" style="border-width: 1px; border-color: #729ea5; border-collapse: collapse">
                                                    <tr>
                                                        <td width="80%">
                                                            <asp:DropDownList ID="cmbWeekday" DataTextField="Name" DataValueField="ID" DataSourceID="sourceSchemeList1"
                                                                runat="server" SelectedValue='<%# Bind("Weekday") %>' />
                                                            <asp:SqlDataSource runat="server" ID="sourceSchemeList1" ConnectionString="<%$ ConnectionStrings:APCConnectionString %>"
                                                                SelectCommand="SELECT 0 as ID, 'Select Scheme' as [Name],0 as Param UNION SELECT [ID], [Name], Param FROM [SchemeList] where 0=0"
                                                                FilterExpression="Param = '{0}' or Param=0">
                                                                <FilterParameters>
                                                                    <asp:ControlParameter Name="paramWeekday" ControlID="cmbParam" PropertyName="SelectedValue" />
                                                                    
                                                                </FilterParameters>
                                                            </asp:SqlDataSource>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtWeekdayOffset" runat="server" Text='<%# Bind("WeekdayOffset") %>'
                                                                Width="50px"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </EditItemTemplate>
                                            <%--                                <FooterTemplate>
                                    <table width="100%" style="border-width: 1px;border-color: #729ea5;border-collapse: collapse">
                                        <tr>
                                            <td width="80%">
                                                <asp:DropDownList ID="cmbNewWeekday" DataTextField="Name" DataValueField="ID" DataSourceID="sourceSchemeList2"
                                                    runat="server" Visible="false" />
                                                <asp:SqlDataSource runat="server" ID="sourceSchemeList2" ConnectionString="<%$ ConnectionStrings:APCConnectionString %>"
                                                    SelectCommand="SELECT [ID], [Name], Param FROM [SchemeList] where 0=0" FilterExpression="Param = '{0}'">
                                                    <FilterParameters>
                                                        <asp:ControlParameter Name="paramWeekday" ControlID="cmbNewParam" PropertyName="SelectedValue" />
                                                    </FilterParameters>
                                                </asp:SqlDataSource>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtNewWeekdayOffset" runat="server" Width="50px"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>--%>
                                            <ItemTemplate>
                                                <table width="100%" style="border-width: 1px; border-color: #729ea5; border-collapse: collapse">
                                                    <tr>
                                                        <td width="80%">
                                                            <asp:Label ID="lblWeekday" runat="server" Text='<%# Bind("WeekdayName") %>'></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblWeekdayOffset" runat="server" Text='<%# Bind("WeekdayOffset") %>'></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="250px" ItemStyle-Width="250px"
                                            FooterStyle-Width="250px">
                                            <HeaderTemplate>
                                                <table width="100%" style="border-width: thin; border-color: White">
                                                    <tr>
                                                        <td colspan="2" align="center">
                                                            Weekend
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td width="80%">
                                                            Scheme
                                                        </td>
                                                        <td>
                                                            Offset(hrs)
                                                        </td>
                                                    </tr>
                                                </table>
                                            </HeaderTemplate>
                                            <EditItemTemplate>
                                                <table width="100%" style="border-width: thin; border-color: White">
                                                    <tr>
                                                        <td width="80%">
                                                            <asp:DropDownList ID="cmbWeekend" DataTextField="Name" DataValueField="ID" DataSourceID="sourceSchemeList3"
                                                                runat="server" SelectedValue='<%# Bind("Weekend") %>' />
                                                            <asp:SqlDataSource runat="server" ID="sourceSchemeList3" ConnectionString="<%$ ConnectionStrings:APCConnectionString %>"
                                                                SelectCommand="SELECT 0 as ID, 'Select Scheme' as [Name],0 as Param UNION SELECT [ID], [Name], Param FROM [SchemeList] where 1=1"
                                                                FilterExpression="Param = '{0}' or Param=0">
                                                                <FilterParameters>
                                                                    <asp:ControlParameter Name="paramWeekend" ControlID="cmbParam" PropertyName="SelectedValue" />
                                                                </FilterParameters>
                                                            </asp:SqlDataSource>
                                                        </td>
                                                        <td>
                                                            <asp:TextBox ID="txtWeekendOffset" runat="server" Text='<%# Bind("WeekendOffset") %>'
                                                                Width="50px"></asp:TextBox>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </EditItemTemplate>
                                            <%--                                <FooterTemplate>
                                    <table width="100%" style="border-width: thin; border-color: White">
                                        <tr>
                                            <td width="80%">
                                                <asp:DropDownList ID="cmbNewWeekend" DataTextField="Name" DataValueField="ID" DataSourceID="sourceSchemeList4"
                                                    runat="server" Visible="false" />
                                                <asp:SqlDataSource runat="server" ID="sourceSchemeList4" ConnectionString="<%$ ConnectionStrings:APCConnectionString %>"
                                                    SelectCommand="SELECT [ID], [Name], Param FROM [SchemeList] where 1=1" FilterExpression="Param = '{0}'">
                                                    <FilterParameters>
                                                        <asp:ControlParameter Name="paramWeekend" ControlID="cmbNewParam" PropertyName="SelectedValue" />
                                                    </FilterParameters>
                                                </asp:SqlDataSource>
                                            </td>
                                            <td>
                                                <asp:TextBox ID="txtNewWeekendOffset" runat="server" Width="50px"></asp:TextBox>
                                            </td>
                                        </tr>
                                    </table>
                                </FooterTemplate>--%>
                                            <ItemTemplate>
                                                <table width="100%" style="border-width: thin; border-color: White">
                                                    <tr>
                                                        <td width="80%">
                                                            <asp:Label ID="lblWeekend" runat="server" Text='<%# Bind("WeekendName") %>'></asp:Label>
                                                        </td>
                                                        <td>
                                                            <asp:Label ID="lblWeekendOffset" runat="server" Text='<%# Bind("WeekendOffset") %>'></asp:Label>
                                                        </td>
                                                    </tr>
                                                </table>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <%--  <asp:TemplateField HeaderText="Start Time" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="60px"
                                            ItemStyle-Width="60px" FooterStyle-Width="60px" Visible="false">
                                            <EditItemTemplate>
                                                <asp:TextBox ID="txtStarttime" runat="server" Text='<%# Eval("StartTime","{0:yyyy-MM-dd}") %>'
                                                    Width="60px"></asp:TextBox>
                                            </EditItemTemplate>
                                            <FooterTemplate>
                                                <asp:TextBox ID="txtNewStarttime" runat="server" Width="60px" Visible="false"></asp:TextBox>
                                            </FooterTemplate>
                                            <ItemTemplate>
                                                <asp:Label ID="lblStarttime" runat="server" Text='<%# Eval("StartTime","{0:yyyy-MM-dd}") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>--%>
                                        <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Center"
                                            ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                                            <EditItemTemplate>
                                                <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update"
                                                    Text="Update"></asp:LinkButton>
                                                <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel"
                                                    Text="Cancel"></asp:LinkButton>
                                            </EditItemTemplate>
<%--                                            <FooterTemplate>
                                                <asp:LinkButton ID="lnkAdd" runat="server" CausesValidation="False" CommandName="Insert"
                                                    Text="Insert" Visible="false"></asp:LinkButton>
                                            </FooterTemplate>--%>
                                            <ItemTemplate>
                                                <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit"
                                                    Text="Edit"></asp:LinkButton>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ShowHeader="True" Visible="false"
                                            HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" />
                                    </Columns>
                                    <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" Width="10%" />
                                    <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                                    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                                    <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                                    <AlternatingRowStyle BackColor="#E9E9E9" />
                                </asp:GridView>
                            </div>
                            <asp:HiddenField ID="HiddenFieldValue" runat="server" />
                            <br />
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr id="trCSV" runat="server">
            <td colspan="2">
                <table width="100%">
                    <tr>
                        <td colspan="4">
                            <h2>
                                Scenario Details</h2>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <font style="font-size: small; font-weight: bold;">The imported data should be overlap
                                time duration, from
                                <label id="htmlFrom" runat="server" style="color: Red">
                                </label>
                                to
                                <label id="htmlTo" runat="server" style="color: Red">
                                </label>
                            </font>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <br />
                        </td>
                    </tr>
                    <tr valign="top">
                        <td colspan="2">
                            <asp:FileUpload ID="fuCSV" runat="server" />
                            <asp:Label ID="lblCSVFileName" Text="" runat="server"></asp:Label>
                            <asp:RequiredFieldValidator ID="valReq" runat="server" ControlToValidate="fuCSV"
                                ValidationGroup="up" ErrorMessage="REQUIRED<br />" />
                            <asp:RegularExpressionValidator runat="server" ID="valUpTest" ControlToValidate="fuCSV"
                                ValidationGroup="up" ErrorMessage="csv Files Only (.csv)" ValidationExpression="^(([a-zA-Z]:)|(\\{2}\w+)\$?)(\\(\w[\w].*))(.csv)$" /><br />
                        </td>
                        <td colspan="2">
                            <asp:ImageButton ID="btnViewCSV" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btView.png"
                                OnClick="btnViewCSV_Click" />Show only top 5 rows ...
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
                            <div style="width: 900px; overflow: scroll;">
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
                            </div>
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
                                    <td colspan="2">
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Gaston Units 1+2 Power (MW)
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlGaston12Power">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        Gaston Units 1+2 Cooling Flow (CFS)
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlGaston12Flow">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Gaston Units 3+4 Power (MW)
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlGaston34Power">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        Gaston Units 3+4 Cooling Flow (CFS)
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlGaston34Flow">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Lay Dam Total Flow (CFS)
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlLayDamFlow">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        Logan Martin Dam Unit 1 Flow (CFS)
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlLMFlow1">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        Logan Martin Dam Unit 2 Flow (CFS)
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlLMFlow2">
                                        </asp:DropDownList>
                                    </td>
                                    <td>
                                        Logan Martin Dam Unit 3 Flow (CFS)
                                    </td>
                                    <td>
                                        <asp:DropDownList runat="server" ID="ddlLMFlow3">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                            </table>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:ImageButton ID="btnSaveCSV" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btSave.png"
                                OnClick="btnSaveCSV_Click" />
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4">
                            <asp:Label ID="lblStatus" runat="server" ForeColor="Red"></asp:Label>
                        </td>
                    </tr>
                </table>
            </td>
        </tr>
        <tr>
            <td conspan="2">
                <asp:Chart ID="Chart1" runat="server" BorderlineDashStyle="Solid" BackGradientStyle="TopBottom"
                    BackSecondaryColor="White" Height="500px" Width="900px">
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
                    </ChartAreas>
                </asp:Chart>
            </td>
        </tr>
    </table>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
