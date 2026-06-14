<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SchemeBuilder.aspx.cs" Inherits="APCWeb.SchemeBuilder" %>

<%@ Register Assembly="CollectionPager" Namespace="SiteUtils" TagPrefix="cc1" %>
<%@ Register Assembly="DateTimePicker" Namespace="DateTimePicker" TagPrefix="cc1" %>
<%@ Register Assembly="System.Web.DataVisualization, Version=4.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35"
    Namespace="System.Web.UI.DataVisualization.Charting" TagPrefix="asp" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="cc1" %>
<%@ Register TagPrefix="uc" TagName="ScenarioHeader"  Src="~/Admin/Scenario/Builder/ScenarioHeader.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
    <script type="text/javascript" src="../../../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/scrolltopcontrol.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <script type="text/javascript" language="javascript">
        function GetValue(rowindex, checbox) {
            //if (checbox.checked) hidVal += 1;
            //else hidVal -= 1;
            var hidVal;
            if (document.getElementById("<% =HiddenFieldValue.ClientID %>").value != "") {
                hidVal = document.getElementById("<% =HiddenFieldValue.ClientID %>").value;

                //footer -> add new
                if (rowindex == -1) {
                    if (checbox == 'minvalue') {
                        document.getElementById("MainContent_grdDetail_txtNewValue").value = hidVal.split('#')[0];
                    }
                    else if (checbox == 'avgvalue') {
                        document.getElementById("MainContent_grdDetail_txtNewValue").value = hidVal.split('#')[1];
                    }
                    else if (checbox == 'maxvalue') {
                        document.getElementById("MainContent_grdDetail_txtNewValue").value = hidVal.split('#')[2];
                    }
                }
                //edit
                else {
                    rowindex = rowindex - 1;
                    if (checbox == 'minvalue') {
                        document.getElementById("MainContent_grdDetail_txtValue_" + rowindex).value = hidVal.split('#')[0];
                    }
                    else if (checbox == 'avgvalue') {
                        document.getElementById("MainContent_grdDetail_txtValue_" + rowindex).value = hidVal.split('#')[1];
                    }
                    else if (checbox == 'maxvalue') {
                        document.getElementById("MainContent_grdDetail_txtValue_" + rowindex).value = hidVal.split('#')[2];
                    }
                }


            }
            else {
                hidVal = "";
                document.getElementById("MainContent_grdDetail_txtNewValue").value = "";
            }
        }

    </script>
   
    
 <uc:ScenarioHeader ID="ScenarioHeader" runat="server" />
    <table>
        <tr>
            <td colspan="2">
                Build Operational Scheme for
                <asp:DropDownList ID="cmbParam" runat="server" DataTextField="Name" DataValueField="ID"
                    Width="350px" OnSelectedIndexChanged="cmbParam_SelectedIndexChanged" AutoPostBack="true">
                    <asp:ListItem Text="Select site:" Value="0" />
                </asp:DropDownList>
            </td>
        </tr>
        <tr>
            <td colspan="2">
                List of Operational Schemes
                <br />
                <asp:GridView ID="grdList" runat="server" AutoGenerateColumns="False" DataKeyNames="ID"
                    OnRowCancelingEdit="grdList_RowCancelingEdit" OnRowDataBound="grdList_RowDataBound"
                    OnRowEditing="grdList_RowEditing" OnRowUpdating="grdList_RowUpdating" OnRowCommand="grdList_RowCommand"
                    OnSelectedIndexChanged="grdList_SelectedIndexChanged" ShowFooter="True" OnRowDeleting="grdList_RowDeleting"
                    Width="99%" BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
                    PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Center"
                    > 
                    <HeaderStyle Width="10%" />
                    <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" Width="10%" />
                    <Columns>
                        <asp:TemplateField HeaderText="Plot" ItemStyle-HorizontalAlign="Center">
                            <ItemTemplate>
                                <asp:ImageButton runat="server" ImageUrl="/App_Themes/Default/ButtonImages/plot.png"
                                    ID="imgbtn1" CommandName="Select" />
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="ID" HeaderStyle-HorizontalAlign="Left" Visible="false">
                            <EditItemTemplate>
                                <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Title" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="200px"
                            ItemStyle-Width="200px" FooterStyle-Width="100px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtName" runat="server" Text='<%# Bind("Name") %>' Width="200px"></asp:TextBox>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtNewName" runat="server" Width="200px"></asp:TextBox>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblName" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Description" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="500px"
                            ItemStyle-Width="500px" FooterStyle-Width="500px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtDescription" runat="server" Text='<%# Bind("Description") %>'
                                    Width="500px"></asp:TextBox>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtNewDescription" runat="server" Width="500px"></asp:TextBox>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblDescription" runat="server" Text='<%# Bind("Description") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Period" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"
                            ItemStyle-Width="150px" FooterStyle-Width="150px" Visible="false">
                            <EditItemTemplate>
                                <asp:DropDownList ID="cmbPeriod" runat="server" DataTextField="PeriodName" DataValueField="Period"
                                    Width="150px">
                                </asp:DropDownList>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:DropDownList ID="cmbNewPeriod" runat="server" DataTextField="PeriodName" DataValueField="Period"
                                    Width="150px">
                                    <asp:ListItem Text="Select site:" Value="0" />
                                </asp:DropDownList>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblPeriod" runat="server" Text='<%# Bind("PeriodName") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action" ShowHeader="False" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"  FooterStyle-HorizontalAlign="Center">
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
                                    Text="Delete" OnClientClick="return confirm('Are you sure you want to delete this Operational Schemes?');"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>

                        <%--<asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ShowHeader="True" ItemStyle-HorizontalAlign="Center"/>--%>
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
        <tr id="trDetail" runat="server" valign="top">
            <td width="50%" align="left">
                Operational Scheme Details
                <br />
                <asp:GridView ID="grdDetail" runat="server" AutoGenerateColumns="False" DataKeyNames="ID"
                    OnRowCancelingEdit="grdDetail_RowCancelingEdit" OnRowDataBound="grdDetail_RowDataBound"
                    OnRowEditing="grdDetail_RowEditing" OnRowUpdating="grdDetail_RowUpdating" OnRowCommand="grdDetail_RowCommand"
                    ShowFooter="True" OnRowDeleting="grdDetail_RowDeleting" Width="99%" BackColor="White"
                    BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px" PagerSettings-Mode="NumericFirstLast"
                    CellPadding="3" HorizontalAlign="Center">
                    <HeaderStyle Width="10%" />
                    <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" Width="10%" />
                    <Columns>
                        <asp:TemplateField HeaderText="ID" Visible="false">
                            <EditItemTemplate>
                                <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                            </EditItemTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblId" runat="server" Text='<%# Bind("Id") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Start Time" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="60px"
                            ItemStyle-Width="60px" FooterStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
                            <EditItemTemplate>
                                <asp:TextBox ID="txtStarttime" runat="server" Text='<%# Eval("Start","{0:HH:mm}") %>'
                                    Width="60px"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="regStarttime" runat="server" ControlToValidate="txtStarttime"
                                    ErrorMessage="Only time (HH:mm)" ValidationExpression="^([0-9]|0[0-9]|1[0-9]|2[0-3]){1}(:[0-5][0-9]){1}$"
                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                    <br />
                                    <br />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtNewStarttime" runat="server" Width="60px"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="regNewStarttime" runat="server" ControlToValidate="txtNewStarttime"
                                    ErrorMessage="Only time (HH:mm)" ValidationExpression="^([0-9]|0[0-9]|1[0-9]|2[0-3]){1}(:[0-5][0-9]){1}$"
                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                    <br />
                                    <br />
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblStarttime" runat="server" Text='<%# Eval("Start","{0:HH:mm}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Stop Time" HeaderStyle-HorizontalAlign="Center" HeaderStyle-Width="60px"
                            ItemStyle-Width="60px" FooterStyle-Width="60px" ItemStyle-HorizontalAlign="Center" >
                            <EditItemTemplate>
                                <asp:TextBox ID="txtStoptime" runat="server" Text='<%# Eval("Stop","{0:HH:mm}") %>'
                                    Width="60px"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="regStoptime" runat="server" ControlToValidate="txtStoptime"
                                    ErrorMessage="Only time (HH:mm)" ValidationExpression="^([0-9]|0[0-9]|1[0-9]|2[0-3]){1}(:[0-5][0-9]){1}$"
                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                    <br />
                                    <br />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtNewStoptime" runat="server" Width="60px"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="regNewStoptime" runat="server" ControlToValidate="txtNewStoptime"
                                    ErrorMessage="Only time (HH:mm)" ValidationExpression="^([0-9]|0[0-9]|1[0-9]|2[0-3]){1}(:[0-5][0-9]){1}$"
                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                    <br />
                                    <br />
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblStoptime" runat="server" Text='<%# Eval("Stop","{0:HH:mm}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--                        <asp:TemplateField HeaderText="Duration" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="50px"
                            ItemStyle-Width="50px" FooterStyle-Width="50px">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtDuration" runat="server" Text='<%# Bind("Duration") %>' Width="50px"></asp:TextBox>
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtNewDuration" runat="server" Width="50px"></asp:TextBox>
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblDuration" runat="server" Text='<%# Bind("Duration") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>--%>
                        <asp:TemplateField HeaderText="Value" HeaderStyle-HorizontalAlign="Right" HeaderStyle-Width="100px"
                            ItemStyle-Width="100px" ItemStyle-HorizontalAlign="Right"  FooterStyle-Width="100px" FooterStyle-HorizontalAlign="Right">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtValue" runat="server" Text='<%# Eval("Value","{0:#0.0000}") %>' Width="100px"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="regValue" runat="server" ControlToValidate="txtValue"
                                    ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                     <asp:RadioButton ID="rMin" Text="Min" runat="server" GroupName="Value" onclick="javascript:GetValue(this.offsetParent.parentNode.rowIndex,'minvalue');" /><asp:RadioButton
                                    ID="rAvg" Text="Avg" runat="server" GroupName="Value" onclick="javascript:GetValue(this.offsetParent.parentNode.rowIndex,'avgvalue');" /><asp:RadioButton
                                        ID="rMax" Text="Max" runat="server" GroupName="Value" onclick="javascript:GetValue(this.offsetParent.parentNode.rowIndex,'maxvalue');" />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtNewValue" runat="server" Width="100px"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="regNewValue" runat="server" ControlToValidate="txtNewValue"
                                    ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                      <asp:RadioButton ID="rMin" Text="Min" runat="server" GroupName="Value" onclick="javascript:GetValue(-1,'minvalue');" /><asp:RadioButton
                                    ID="rAvg" Text="Avg" runat="server" GroupName="Value" onclick="javascript:GetValue(-1,'avgvalue');" /><asp:RadioButton
                                        ID="rMax" Text="Max" runat="server" GroupName="Value" onclick="javascript:GetValue(-1,'maxvalue');" />
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblValue" runat="server" Text='<%# Eval("Value","{0:#0.0000}") %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:TemplateField HeaderText="Min | Avg | Max" HeaderStyle-HorizontalAlign="Left"
                            HeaderStyle-Width="100px" ItemStyle-Width="100px" FooterStyle-Width="100px">
                            <EditItemTemplate>
                                <asp:RadioButton ID="rMin" Text="Min" runat="server" GroupName="Value" onclick="javascript:GetValue(this.offsetParent.parentNode.rowIndex,'minvalue');" /><asp:RadioButton
                                    ID="rAvg" Text="Avg" runat="server" GroupName="Value" onclick="javascript:GetValue(this.offsetParent.parentNode.rowIndex,'avgvalue');" /><asp:RadioButton
                                        ID="rMax" Text="Max" runat="server" GroupName="Value" onclick="javascript:GetValue(this.offsetParent.parentNode.rowIndex,'maxvalue');" />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:RadioButton ID="rMin" Text="Min" runat="server" GroupName="Value" onclick="javascript:GetValue(-1,'minvalue');" /><asp:RadioButton
                                    ID="rAvg" Text="Avg" runat="server" GroupName="Value" onclick="javascript:GetValue(-1,'avgvalue');" /><asp:RadioButton
                                        ID="rMax" Text="Max" runat="server" GroupName="Value" onclick="javascript:GetValue(-1,'maxvalue');" />
                            </FooterTemplate>
                        </asp:TemplateField>--%>
                         <asp:TemplateField HeaderText="Ramp Rate"  HeaderStyle-Width="60px"
                            ItemStyle-Width="60px" FooterStyle-Width="60px" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right"  FooterStyle-HorizontalAlign="Right">
                            <EditItemTemplate>
                                <asp:TextBox ID="txtRampRate" runat="server" Text='<%# Eval("RampRate","{0:#0.0000}") %>' Width="60px"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="regRampRate" runat="server" ControlToValidate="txtRampRate"
                                    ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red" 
                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                    <br />
                                    <br />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:TextBox ID="txtNewRampRate" runat="server" Width="60px"></asp:TextBox>
                                <asp:RegularExpressionValidator ID="regNewRampRate" runat="server" ControlToValidate="txtNewRampRate"
                                    ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red" 
                                    Display="Dynamic"></asp:RegularExpressionValidator>
                                    <br />
                                    <br />
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:Label ID="lblRampRate" runat="server" Text='<%# Eval("RampRate","{0:#0.0000}") %>' ></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="Action" ShowHeader="False" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center" >
                            <EditItemTemplate>
                                <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update"
                                    Text="Update"></asp:LinkButton>
                                <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel"
                                    Text="Cancel"></asp:LinkButton>
                                    <br />
                                    <br />
                            </EditItemTemplate>
                            <FooterTemplate>
                                <asp:LinkButton ID="lnkAdd" runat="server" CausesValidation="False" CommandName="Insert"
                                    Text="Insert"></asp:LinkButton>
                                    <br />
                                    <br />
                            </FooterTemplate>
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit"
                                    Text="Edit"></asp:LinkButton>
                                    &nbsp;&nbsp;
                                    <asp:LinkButton ID="lnkDelete" runat="server" CausesValidation="False" CommandName="Delete"
                                    Text="Delete" OnClientClick="return confirm('Are you sure you want to delete this scheme?');"></asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <%--<asp:CommandField HeaderText="Delete" ShowDeleteButton="True" ShowHeader="True" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center"/>--%>
                    </Columns>
                    <FooterStyle BackColor="#B5C7DE" ForeColor="#4A3C8C" Width="10%" />
                    <PagerStyle BackColor="#E7E7FF" ForeColor="#4A3C8C" HorizontalAlign="Right" />
                    <SelectedRowStyle BackColor="#738A9C" Font-Bold="True" ForeColor="#F7F7F7" />
                    <HeaderStyle BackColor="#535353" Font-Bold="True" ForeColor="#F7F7F7" />
                    <AlternatingRowStyle BackColor="#E9E9E9" />
                </asp:GridView>
                <table id="tableRamp" runat="server" width="100%" border="0" visible="false">
                    <tr valign="middle" align="left">
                        <td>
                            <b>Apply RampUp and RampDown</b><br />
                            RampUp Time = Start + (Max-Min) / RampUp Rate; <br />
                            RampDown Time = Stop + (Max-Min) / RampDown Rate
                        </td>
                    </tr>
                    <tr valign="middle" align="left">
                        <td valign="middle">
                            RampUp Rate:
                            <asp:TextBox ID="txtRampUp" runat="server" Width="20px"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="regtxtRampUp" runat="server" ControlToValidate="txtRampUp"
                                ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red" 
                                Display="Dynamic"></asp:RegularExpressionValidator>
                            RampDown Rate:
                            <asp:TextBox ID="txtRampDown" runat="server" Width="20px"></asp:TextBox>
                            <asp:RegularExpressionValidator ID="regtxtRampDown" runat="server" ControlToValidate="txtRampDown"
                                ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                                Display="Dynamic"></asp:RegularExpressionValidator>
                            <asp:ImageButton ID="btnRamp" OnClientClick="this.blur();" runat="server" ImageUrl="~/App_Themes/Default/ButtonImages/btAgree.png"
                                OnClick="btnRamp_Click" />
                        </td>
                    </tr>
                </table>
                <br />
                <asp:HiddenField ID="HiddenFieldValue" runat="server" />
                <asp:ImageButton ID="btnSubmit" OnClientClick="this.blur();" runat="server" ImageUrl="/App_Themes/Default/ButtonImages/btView.png"
                    OnClick="btnSubmit_Click" /> <asp:Label ID="lblStatus" runat="server" ForeColor="Red"></asp:Label>
            </td>
            <td width="50%" align="center">
                <asp:Chart ID="Chart1" runat="server" BorderlineDashStyle="Solid" BackGradientStyle="TopBottom"
                    BackSecondaryColor="White" Height="400px" Width="450px">
                    <Titles>
                        <asp:Title Name="Title1" Text="" Alignment="TopCenter" Font="timesnewroman, 12pt, style=Bold">
                        </asp:Title>
                    </Titles>
                    <Legends>
                        <asp:Legend TitleFont="Microsoft Sans Serif, 8pt, style=Bold" BackColor="Transparent"
                            Font="timesnewroman, 8pt" IsTextAutoFit="False" Enabled="true"
                            Name="Default" Docking="Top">
                        </asp:Legend>
                    </Legends>
                    <Series>
                    </Series>
                    <ChartAreas>
                        <asp:ChartArea Name="ChartAreas1" BorderColor="Silver" BorderDashStyle="Solid">
                                <AxisX LineColor="Maroon" TitleForeColor="Blue" TitleFont="timesnewroman, 10pt, style=Bold">
                                    <LabelStyle Format="HH:mm" />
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
    </table>
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
