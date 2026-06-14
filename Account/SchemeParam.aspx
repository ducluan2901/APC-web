<%@ Page Title="" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true"
    CodeBehind="SchemeParam.aspx.cs" Inherits="APCWeb.SchemeParam" %>
    <%@ Register TagPrefix="uc" TagName="ScenarioHeader"  Src="~/Admin/Scenario/Builder/ScenarioHeader.ascx" %>
<asp:Content ID="Content1" ContentPlaceHolderID="HeadContent" runat="server">
   <script type="text/javascript" src="../../../Scripts/jquery.min.js"></script>
    <script type="text/javascript" src="../../../Scripts/scrolltopcontrol.js"></script>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
     
      <table width="100%">
        <tr>
            <td align="center">
                <h1>
                     Base Inputs</h1>
                <br />
            </td>
        </tr>
    </table>
 <%--<uc:ScenarioHeader ID="ScenarioHeader" runat="server" />--%>

    <asp:GridView ID="grdScenarioConstant" runat="server" AutoGenerateColumns="False"
        DataKeyNames="ID" OnRowCancelingEdit="grdScenarioConstant_RowCancelingEdit" OnRowDataBound="grdScenarioConstant_RowDataBound"
        OnRowEditing="grdScenarioConstant_RowEditing" OnRowUpdating="grdScenarioConstant_RowUpdating"
        OnRowCommand="grdScenarioConstant_RowCommand" ShowFooter="True" OnRowDeleting="grdScenarioConstant_RowDeleting"
        Width="99%" BackColor="White" BorderColor="#E7E7FF" BorderStyle="None" BorderWidth="1px"
        PagerSettings-Mode="NumericFirstLast" CellPadding="3" HorizontalAlign="Center"
        AllowPaging="true">
        <HeaderStyle Width="10%" />
        <RowStyle BackColor="#F5F5F5" ForeColor="#4A3C8C" Width="10%" />
        <Columns>
            <asp:TemplateField HeaderText="<%$ Resources:Resource, No %>">
                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                <HeaderStyle Width="5px" HorizontalAlign="Center"></HeaderStyle>
                <ItemTemplate>
                    <%# Container.DataItemIndex + 1 %>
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
            <asp:TemplateField HeaderText="Name" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="300px"
                ItemStyle-Width="300px" FooterStyle-Width="300px">
                <EditItemTemplate>
                    <asp:TextBox ID="txtName" runat="server" Text='<%# Bind("Name") %>' Width="300px"></asp:TextBox>
                </EditItemTemplate>
               <%-- <FooterTemplate>
                    <asp:TextBox ID="txtNewName" runat="server" Width="300px"></asp:TextBox>
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblName" runat="server" Text='<%# Bind("Name") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Site" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="150px"
                ItemStyle-Width="150px" FooterStyle-Width="150px">
                <EditItemTemplate>
                    <asp:TextBox ID="txtSite" runat="server" Text='<%# Bind("Site") %>' Width="150px"></asp:TextBox>
                </EditItemTemplate>
                <%--<FooterTemplate>
                    <asp:TextBox ID="txtNewSite" runat="server" Width="150px"></asp:TextBox>
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblSite" runat="server" Text='<%# Bind("Site") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Units" HeaderStyle-HorizontalAlign="Left" HeaderStyle-Width="50px"
                ItemStyle-Width="50px" FooterStyle-Width="50px">
                <EditItemTemplate>
                    <asp:TextBox ID="txtUnits" runat="server" Text='<%# Bind("Units") %>' Width="50px"></asp:TextBox>
                </EditItemTemplate>
               <%-- <FooterTemplate>
                    <asp:TextBox ID="txtNewUnits" runat="server" Width="50px"></asp:TextBox>
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblUnits" runat="server" Text='<%# Bind("Units") %>' Width="50px"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Min Value" HeaderStyle-Width="50px"
                ItemStyle-Width="50px" FooterStyle-Width="50px" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                <EditItemTemplate>
                    <asp:TextBox ID="txtMinValue" runat="server" Text='<%# Bind("MinValue") %>' Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regMin" runat="server" ControlToValidate="txtMinValue"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </EditItemTemplate>
                <%--<FooterTemplate>
                    <asp:TextBox ID="txtNewMinValue" runat="server" Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regNewMin" runat="server" ControlToValidate="txtNewMinValue"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblMinValue" runat="server" Text='<%# Bind("MinValue") %>'></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Avg Value"  HeaderStyle-Width="50px"
                ItemStyle-Width="50px" FooterStyle-Width="50px" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                <EditItemTemplate>
                    <asp:TextBox ID="txtAvgValue" runat="server" Text='<%# Bind("AvgValue") %>' Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regAvg" runat="server" ControlToValidate="txtAvgValue"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </EditItemTemplate>
               <%-- <FooterTemplate>
                    <asp:TextBox ID="txtNewAvgValue" runat="server" Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regNewAvg" runat="server" ControlToValidate="txtNewAvgValue"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblAvgValue" runat="server" Text='<%# Bind("AvgValue") %>' Width="50px"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Max Value" HeaderStyle-Width="50px"
                ItemStyle-Width="50px" FooterStyle-Width="50px" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                <EditItemTemplate>
                    <asp:TextBox ID="txtMaxValue" runat="server" Text='<%# Bind("MaxValue") %>' Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regMax" runat="server" ControlToValidate="txtMaxValue"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </EditItemTemplate>
               <%-- <FooterTemplate>
                    <asp:TextBox ID="txtNewMaxValue" runat="server" Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regNewMax" runat="server" ControlToValidate="txtNewMaxValue"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblMaxValue" runat="server" Text='<%# Bind("MaxValue") %>' Width="50px"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="RampUp" HeaderStyle-Width="50px"
                ItemStyle-Width="50px" FooterStyle-Width="50px" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right">
                <EditItemTemplate>
                    <asp:TextBox ID="txtRampUp" runat="server" Text='<%# Bind("RampUp") %>' Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regRampUp" runat="server" ControlToValidate="txtRampUp"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </EditItemTemplate>
                <%--<FooterTemplate>
                    <asp:TextBox ID="txtNewRampUp" runat="server" Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regNewRampUp" runat="server" ControlToValidate="txtNewRampUp"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblRampUp" runat="server" Text='<%# Bind("RampUp") %>' Width="50px"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="RampDown" HeaderStyle-HorizontalAlign="Right" ItemStyle-HorizontalAlign="Right" HeaderStyle-Width="50px"
                ItemStyle-Width="50px" FooterStyle-Width="50px">
                <EditItemTemplate>
                    <asp:TextBox ID="txtRampDown" runat="server" Text='<%# Bind("RampDown") %>' Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regRampDown" runat="server" ControlToValidate="txtRampDown"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </EditItemTemplate>
                <%--<FooterTemplate>
                    <asp:TextBox ID="txtNewRampDown" runat="server" Width="50px"></asp:TextBox>
                    <asp:RegularExpressionValidator ID="regNewRampDown" runat="server" ControlToValidate="txtNewRampDown"
                        ErrorMessage="Only numbers allowed" ValidationExpression="^(-?\d{0,13}\.\d{0,4}|\d{0,13})$" ForeColor="Red"
                        Display="Dynamic"></asp:RegularExpressionValidator>
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:Label ID="lblRampDown" runat="server" Text='<%# Bind("RampDown") %>' Width="50px"></asp:Label>
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Edit" ShowHeader="False" HeaderStyle-HorizontalAlign="Center" ItemStyle-HorizontalAlign="Center" FooterStyle-HorizontalAlign="Center">
                <EditItemTemplate>
                    <asp:LinkButton ID="lbkUpdate" runat="server" CausesValidation="True" CommandName="Update"
                        Text="Update"></asp:LinkButton>
                    <asp:LinkButton ID="lnkCancel" runat="server" CausesValidation="False" CommandName="Cancel"
                        Text="Cancel"></asp:LinkButton>
                </EditItemTemplate>
<%--                <FooterTemplate>
                    <asp:LinkButton ID="lnkAdd" runat="server" CausesValidation="False" CommandName="Insert"
                        Text="Insert"></asp:LinkButton>
                </FooterTemplate>--%>
                <ItemTemplate>
                    <asp:LinkButton ID="lnkEdit" runat="server" CausesValidation="False" CommandName="Edit"
                        Text="Edit"></asp:LinkButton>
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
</asp:Content>
<asp:Content ID="Content3" ContentPlaceHolderID="Footer" runat="server">
</asp:Content>
