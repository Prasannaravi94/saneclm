<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DocVsHosCcuOncoPilesMap.aspx.cs" Inherits="MasterFiles_MR_ListedDetails_DocVsHosCcuOncoPilesMap" %>

<%@ Register Src="~/UserControl/pnlMenu.ascx" TagName="Menu3" TagPrefix="ucl" %>
<%@ Register Src ="~/UserControl/MenuUserControl.ascx" TagName ="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Map - Doctor Vs Hospital/CCU/ONCO/Piles Clinic</title>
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
                        <h2 class="text-center" style="border-style: none;">Map - Doctor Vs Hospital/CCU/ONCO/Piles Clinic</h2>
                        
                        <br />
                                        <div class="row clearfix">
                                            <div class="col-lg-2" style="margin-right: -52px;">
                                                <asp:Label ID="lblFilter" runat="server" Text="Filed Force Name" CssClass="label"></asp:Label>
                                            </div>
                                        </div>
                                        <div class="row clearfix">
                                        <div class="col-lg-4">
                                            <asp:DropDownList ID="ddlSFCode" data-live-search="true"
                                                    runat="server" CssClass="custom-select2 nice-select" OnSelectedIndexChanged="ddlSFCode_OnSelectedIndexChanged" AutoPostBack="true">
                                            </asp:DropDownList>
                                        </div>
                                        </div>
                                         <div class="row clearfix">
                                            <div class="col-lg-2" style="margin-right: -52px;">
                                                <asp:Label ID="lblterr" runat="server" Text="Territory" CssClass="label"></asp:Label>
                                            </div>
                                        </div>
                                            <div class="row clearfix">
                                        <div class="col-lg-4">
                                            <asp:DropDownList ID="ddlterr" data-live-search="true"
                                                    runat="server" CssClass="custom-select2 nice-select">
                                            </asp:DropDownList>
                                        </div>
                                        <div class="col-lg-1" style="margin-left: -25px;">
                                            <asp:Button ID="Button2" runat="server" Width="40px" Text="Go" CssClass="savebutton" OnClick="btnSubmit_Click" />
                                            </div>
                                        </div><br /><asp:Label runat="server" ID="lbl_dsp" Text="" />

                        <div class="row justify-content-center">
                            <%--   <asp:Label ID="lblTerrritory" runat="server" Font-Size="12px" Font-Names="Verdana" Visible="true"></asp:Label>--%>
                            <asp:Button ID="btnBack" CssClass="savebutton" Text="Back" runat="server"
                                OnClick="btnBack_Click" />
                        </div>
                        
 
                        <br />
                        <div class="designation-reactivation-table-area clearfix">
                            <div class="display-table clearfix">
                                <div class="table-responsive" style="scrollbar-width: thin;overflow:inherit">
                                    <table runat="server" id="tblDoctor" visible="false" width="100%" align="center">
                                        <tr>
                                            <td>
                                                <asp:GridView ID="grdCCU" runat="server" Width="100%" HorizontalAlign="Center"
                                                    AutoGenerateColumns="false" EmptyDataText="No Records Found" OnRowDataBound="grdCCU_RowDataBound"
                                                    GridLines="None" CssClass="table" PagerStyle-CssClass="GridView1" style="background-color:white"
                                                    AlternatingRowStyle-CssClass="alt">
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="#" HeaderStyle-HorizontalAlign="Left">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Doctor_Code" Visible="false">
                                                            <ItemTemplate>
                                                                <asp:Label ID="Doctor_Code" runat="server" Text='<%#Eval("ListedDrCode")%>'></asp:Label>                <asp:HiddenField ID="hhos" runat="server"  Value='<%#Eval("Hospital_Code") %>'/>
                                                                <asp:HiddenField ID="hccu" runat="server" Value='<%#Eval("CCU_Sln") %>' />
                                                                <asp:HiddenField ID="honco" runat="server" Value='<%#Eval("ONCO_Sln") %>' />
                                                                <asp:HiddenField ID="hpiles" runat="server" Value='<%#Eval("Piles_Clinic_Sln") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Doctor Name" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemStyle Width="160px" />
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_doc_name" runat="server" Height="40px" CssClass="label" Text='<%# Bind("ListedDr_Name") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Speciality" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_speciality" Width="150px" Height="40px" runat="server" CssClass="label" MaxLength="150" Text='<%# Bind("Doc_Special_Name") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                        </asp:TemplateField>
                                                        
                                                        <asp:TemplateField HeaderText="Category" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemStyle Width="150px" />
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbl_category" runat="server" CssClass="label" Height="40px" Width="150px" MaxLength="150" Text='<%# Bind("Doc_Cat_Name") %>'></asp:Label>
                                                            </ItemTemplate>
                                                            <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Hospital" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="Hos_Code" runat="server" SkinID="ddlRequired" DataSource="<%# FillHos() %>" DataTextField="Hospital_Name" DataValueField="Hospital_Code">
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                          
                                                        <asp:TemplateField HeaderText="CCU" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="CCU_Code" runat="server" SkinID="ddlRequired" DataSource="<%# FillCcu() %>" DataTextField="CCU_Name" DataValueField="CCU_Sln">
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="ONCO" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="ONCO_Code" runat="server" SkinID="ddlRequired" DataSource="<%# FillOnco() %>" DataTextField="ONCO_Name" DataValueField="ONCO_Sln">
                                                                </asp:DropDownList>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Piles Clinic" HeaderStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:DropDownList ID="Piles_Clinic_Code" runat="server" SkinID="ddlRequired" DataSource="<%# FillPiles() %>" DataTextField="Piles_Clinic_Name" DataValueField="Piles_Clinic_Sln">
                                                                </asp:DropDownList>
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