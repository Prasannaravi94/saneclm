<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Activity_CoachTable_Creation.aspx.cs" Inherits="MasterFiles_ActivityReports_Activity_CoachTable_Creation" %>

<%--<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>--%>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Coaching Customized Master</title>
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    <style type="text/css">
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: black;
            z-index: 99;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
            min-height: 100%;
            width: 100%;
        }

        .loading {
            font-family: Arial;
            font-size: 10pt;
            border: 5px solid #67CFF5;
            width: 200px;
            height: 100px;
            display: none;
            position: fixed;
            background-color: White;
            z-index: 999;
        }

        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }
        .menu1_lblHeading{
            color: #8A2EE6;
            font-family: Verdana;
            font-weight: bold;
            text-transform: capitalize;
            font-size: 14px;
            text-align: center;
        }
    </style>
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        }
        $('form').live("submit", function () {
            ShowProgress();
        });
    </script>
    <script type="text/javascript" src="../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
     $(document).ready(function () {
         $('#btnadd').click(function () {
             if ($("#txtcol").val() == "") { alert("Enter Table Name."); $('#txtcol').focus(); return false; }
         });
     });
     </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <%--<ucl:Menu ID="menu1" runat="server" />--%>
            <br />
            <center><span class="menu1_lblHeading">Coaching Customized Master</span></center>
         <br />
              <asp:Panel ID="pnl" runat="server">
            <table width="80%">
                <tr>
                       <td style="width: 12%" />
                    <td>
                        <asp:Button ID="BtnCreate" runat="server" CssClass="BUTTON"  Text="Create - Coaching" Width="120px"
                            Height="25px" OnClick="BtnCreate_Click"  />&nbsp;
                       <asp:Button ID="btnscreen" runat="server" CssClass="BUTTON" Text="Coaching - Add Parameter" Width="180px"
                            Height="25px" OnClick="btnscreen_Click"  />&nbsp;
                      <asp:Button ID="btntable" runat="server" CssClass="BUTTON" BackColor="LightGreen" Text="Customized Master" Width="120px"
                            Height="25px"  />&nbsp;
                    </td>
                      <td style="width: 38%" />
                        <td>
                            <asp:Button ID="btnBack" runat="server" CssClass="BUTTON" Text="Back" Width="80px" OnClick="btnBack_Click"
                                Height="25px" />&nbsp;
                        </td>
                    <td>
                    </td>
                </tr>
            </table>
        </asp:Panel>
            <br />
            <center>
            <table>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblName" runat="server" Text="Customized Master Name" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtcol" runat="server" Width="250" SkinID="MandTxtBox" MaxLength="150"></asp:TextBox>
                        &nbsp;&nbsp;
                        <asp:Button ID="btnadd" runat="server" CssClass="BUTTON" Text="Create" Width="70px" OnClick="btnadd_Click" />
                    </td>
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="Label1" runat="server" Text="Select Customized Master" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                         <asp:DropDownList ID="ddlname" runat="server" AutoPostBack="true" SkinID="ddlRequired" OnSelectedIndexChanged="ddlname_SelectedIndexChanged">
                         </asp:DropDownList>
                    </td>
                </tr>
            </table>
           

         
         
                  <br />
                <h2 id="head" style="font-size:large;font-weight:bold;color:red" runat="server"></h2>
                 <br />
                <asp:HiddenField ID="hdncol" runat="server" />
      <asp:GridView ID="Gridview1"  Width="50%" runat="server" ShowFooter="true" Visible="false"
                AutoGenerateColumns="false" CssClass="mGridImg" OnRowCommand="Gridview1_RowCommand">
                <Columns>
                      <asp:TemplateField HeaderText="Sl No" >
                    <ItemTemplate>
                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                     <asp:TemplateField HeaderText="RowNumber" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblRowNumber" runat="server" Text='<%# Bind("RowNumber") %>' ></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                    <asp:TemplateField HeaderText="Short Name">
                        <ItemTemplate>
                            <asp:TextBox ID="txtSName" MaxLength="25" autocomplete="off" Text='<%# Bind("SName") %>' runat="server"></asp:TextBox>
                    
                        </ItemTemplate>
                        </asp:TemplateField>
                    <asp:TemplateField HeaderText="Name">
                        <ItemTemplate>
                            <asp:TextBox ID="txtName" MaxLength="25" Text='<%# Bind("Name") %>' autocomplete="off" runat="server"></asp:TextBox>
                    
                        </ItemTemplate>
                       
                    </asp:TemplateField>
                         <asp:TemplateField HeaderText="Remark Needed">
                        <ItemTemplate>
                            <asp:checkbox ID="ChkRemNeed" MaxLength="25" autocomplete="off" Text='' runat="server"></asp:checkbox>
                    <asp:HiddenField ID="hdnRemNeeded" runat="server" Value='<%# Bind("Remark_Needed") %>' />
                        </ItemTemplate>
                              <FooterStyle HorizontalAlign="Right" />
                        <FooterTemplate>
                            <asp:Button ID="ButtonAdd" runat="server" Text="Add New Row" OnClick="ButtonAdd_Click" />
                        </FooterTemplate>
                        </asp:TemplateField>
                     <asp:TemplateField HeaderText="Deactivate" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20">
                    <ControlStyle ForeColor="DarkBlue" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="True">
                    </ControlStyle>
                    <ItemStyle ForeColor="DarkBlue" Font-Bold="False"></ItemStyle>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDeactivate" runat="server" CommandArgument='<%# Eval("RowNumber") %>'
                            CommandName="Deactivate">Deactivate
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                </Columns>
            </asp:GridView>
                  <br />
                    <asp:Button ID="btnsave" runat="server" CssClass="BUTTON" Text="Save" Width="60px" Visible="false" OnClick="btnsave_Click" />
                &nbsp;&nbsp;
                  <asp:Button ID="btnClear" runat="server" CssClass="BUTTON" Text="Clear" Width="70px" Visible="false" OnClick="btnClear_Click"  />
            </center>
        </div>
    </form>
</body>
</html>

