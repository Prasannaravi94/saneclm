<%@ Page Language="C#" AutoEventWireup="true" CodeFile="BulkEdit_ONCO.aspx.cs" Inherits="MasterFiles_MR_ListedDetails_BulkEdit_ONCO" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Bulk Edit - ONCO</title>
    <%--<link type="text/css" rel="stylesheet" href="../../../css/style.css" />  --%>
    <link href="../../../assets/css/Calender_CheckBox.css" rel="stylesheet" type="text/css" />
    <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />
    <script type="text/javascript" src="../../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript" src="../../../JsFiles/CommonValidation.js"></script>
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

        [type="checkbox"]:disabled:checked + label:after {
            top: 0em;
            left: .2em;
        }
        /*[type="checkbox"]:disabled:checked + label:before
     {
         left: .3em;
         top: .4em;
     }*/
        /*.marRight
        {
            margin-right:35px;
        }*/
		.display-table .table td {
    padding: 5px 5px !important;
	}
	
    </style>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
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
</head>
<body style="overflow-x:scroll">
    <form id="form1" runat="server">
        <div id="Divid" runat="server">
        </div>
        <div>
            <%--  <ucl:Menu ID="menu1" runat="server" />--%>
            <div class="home-section-main-body position-relative clearfix">
                <br />
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <h2 class="text-center" style="border-style: none;">Bulk Edit - ONCO</h2>
                        <asp:Panel ID="pnlsf" runat="server" HorizontalAlign="Right" Style="text-align: center; font-size: 18px;">
                            <asp:Label ID="lblTerrritory" runat="server" Visible="true"></asp:Label>
                        </asp:Panel>
                        <br />
                        <div class="row justify-content-center">
                            <%--   <asp:Label ID="lblTerrritory" runat="server" Font-Size="12px" Font-Names="Verdana" Visible="true"></asp:Label>--%>
                            <asp:Button ID="btnBack" CssClass="savebutton" Text="Back" runat="server"
                                OnClick="btnBack_Click" />
                        </div>
                        <div class="row justify-content-center" style="text-align: center;">
                            <asp:Label ID="lblTitle" runat="server" ForeColor="#696D6E" Text="Select the Fields to Edit"
                                TabIndex="6">
                            </asp:Label>
                        </div>

                        <div class="row justify-content-center" style="overflow-x: auto;">
                              <div class="col-lg-6">
                            <table border="0" cellpadding="3" cellspacing="3" id="tblLocationDtls" align="center" width="100%">
                                <tr>
                                    <td align="left">
                                        <asp:CheckBoxList ID="CblCcuCode" CssClass="Checkbox" runat="server" Style="width: 600px; margin-top: 25px;"
                                            RepeatColumns="4" RepeatDirection="Horizontal">
                                            <asp:ListItem Value="ONCO_Name">&nbsp;Name Of ONCO</asp:ListItem>
                                            <asp:ListItem Value="Address">&nbsp;Address</asp:ListItem>
                                            <%--  <asp:ListItem Value="Territory_Code">&nbsp;Territory</asp:ListItem>--%>
                                        </asp:CheckBoxList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>&nbsp;&nbsp;</td>
                                </tr>
                                <tr>
                                    <td align="center">
                                        <asp:Button ID="btnOk" runat="server" CssClass="savebutton" Text="Ok"
                                            OnClick="btnOk_Click" />
                                        <asp:Button ID="btnClr" CssClass="resetbutton" runat="server" Text="Clear"
                                            OnClick="btnClr_Click" />
                                    </td>
                                </tr>
                            </table>
                                  </div>
                        </div>
                        <br />
                        <div class="designation-reactivation-table-area clearfix">
                            <div class="display-table clearfix">
                                <div class="table-responsive" style="scrollbar-width: thin;overflow:inherit">
                                    <table runat="server" id="tblDoctor" visible="false" width="100%" align="center">
                                        <tr>
                                            <td>
                                                <asp:GridView ID="grdONCO" runat="server" Width="100%" HorizontalAlign="Center"
                                                    AutoGenerateColumns="false" EmptyDataText="No Records Found" OnRowDataBound="grdONCO_RowDataBound"
                                                    GridLines="None" CssClass="table" PagerStyle-CssClass="GridView1" style="background-color:white"
                                                    AlternatingRowStyle-CssClass="alt">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="#" HeaderStyle-HorizontalAlign="Left" ItemStyle-Width="6%">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="ONCO_Sln" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="ONCO_Sln" runat="server" Text='<%#Eval("ONCO_Sln")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Name Of ONCO" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemStyle Width="160px" />
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_ONCO_Name" runat="server" Height="40px" CssClass="label" Text='<%# Bind("ONCO_Name") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Name Of ONCO" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" ItemStyle-Width="20%">
                                                            <ItemStyle Width="200px" />
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="ONCO_Name" Width="250px" Height="40px" onkeypress="AlphaNumeric_NoSpecialChars(event);" runat="server" CssClass="input" MaxLength="150" Text='<%# Bind("ONCO_Name") %>'></asp:TextBox>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                        </asp:TemplateField>
                                                        
                                                        <asp:TemplateField HeaderText="Address" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemStyle Width="350px" />
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="Address" runat="server" onkeypress="AlphaNumeric(event);" CssClass="input" Height="40px" Width="450px" MaxLength="150" Text='<%# Bind("Address") %>'></asp:TextBox>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Speciality" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemStyle Width="150px" />
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="Speciality_Code" runat="server" SkinID="ddlRequired" DataSource="<%# FillSpeciality() %>" DataTextField="Doc_Special_Name" DataValueField="Doc_Special_Code">
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                          
                                                        <asp:TemplateField HeaderText="Territory" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemStyle Width="150px" />
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="Territory_Code" runat="server" SkinID="ddlRequired" DataSource="<%# FillTerritory() %>" DataTextField="Territory_Name" DataValueField="Territory_Code">
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText=" " HeaderStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label runat="server" Text=" " ID="grdlbl"></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                         
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Button ID="btnUpdate" CssClass="savebutton" runat="server" Width="70px" Text="Update" Visible="false"
                                                    OnClick="btnUpdate_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </div>
                            </div>
                        </div>
                    </div>
                    <asp:Button ID="Button1" runat="server" CssClass="backbutton" Text="Back" OnClick="buttonBack_Click" />
                </div>
            </div>
        </div>
        <div class="div_fixed">
            <asp:Button ID="btnSave" runat="server" Text="Update" Width="70px" CssClass="savebutton" Visible="false"
                OnClick="btnSave_Click" />
        </div>
        <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../../Images/loader.gif" alt="" />
        </div>
    </form>
</body>
</html>