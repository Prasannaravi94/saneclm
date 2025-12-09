 <%@ Page Language="C#" AutoEventWireup="true" CodeFile="Mngr_MissedCall_setup.aspx.cs" Inherits="MasterFiles_MGR_Mngr_MissedCall_setup" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <title>Missedcall Setup</title>
    <meta name="description" content="">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="shortcut icon" type="image/png" href="../assets/images/logo.png" />
    <link href="https://fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="../assets/css/font-awesome.min.css">
    <link rel="stylesheet" href="../assets/css/nice-select.css">
    <link rel="stylesheet" href="../assets/css/bootstrap.min.css">
    <link rel="stylesheet" href="../assets/css/style.css">
    <link rel="stylesheet" href="../assets/css/responsive.css">
    <!--[if IE]><script src="http://html5shiv.googlecode.com/svn/trunk/html5.js"></script><![endif]-->
    <script type="text/javascript" src="../JsFiles/jquery-1.10.1.js"></script>

    <style type="text/css">
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: gray;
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
        .nice-select {
              width: 300px!important;
        }
        .select1 {
             width: 300px!important;
        }
    </style>
    <script type="text/javascript" src="../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../JsFiles/jquery-1.10.1.js"></script>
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
    <script type="text/javascript">
        function FillState() {
            var myDropDown = document.getElementById("ddlRequired");
            var length = myDropDown.options.length;
            //open dropdown
            myDropDown.size = length;
            //close dropdown
            myDropDown.size = 0;
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <ucl:Menu ID="menu1" runat="server" />
        <div>
            <center>
                <asp:Panel ID="pnlCalender" runat="server">
                    <div runat="server" class="container home-section-main-body position-relative clearfix" id="div_grdTP_Calander1">
                        <div class="row justify-content-center">
                            <div class="col-lg-11">
                                <h2 class="text-center" style="border-bottom: none">Missed Call - Setup</h2>
                                <div class="designation-reactivation-table-area clearfix">
                                    <div class="display-table clearfix">
                                        <div class="table-responsive">
                                            <asp:GridView ID="grdTP_Calander" runat="server" HorizontalAlign="Center" EmptyDataText="No found for Approval"
                                                AutoGenerateColumns="False" GridLines="None" CssClass="table" >
                                                <Columns>
                                                    <asp:TemplateField HeaderText="SNo" ItemStyle-Width="50">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle Width="30px" />
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="Manager Name" ItemStyle-Width="185">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSF_Name" runat="server" CssClass="select1" Text='<%#Eval("sf_name")  %>'></asp:Label>
                                                        </ItemTemplate>
                                                        <ItemStyle Width="500px" />
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="HQ">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblSF_HQ" Width="70px" runat="server" Text='<%#Eval("Sf_HQ")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                    <asp:TemplateField HeaderText="Design">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblDG" runat="server" Width="70px"  Text='<%#Eval("sf_Designation_Short_Name")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>                                               

                                                      <asp:TemplateField HeaderText="Base Level Tagging" HeaderStyle-HorizontalAlign="Center">
                                                        <ItemTemplate>
                                                            <asp:DropDownList ID="Sf_Code" runat="server"  DataSource="<%# Filltagging() %>"  
                                                                DataTextField="sf_name" DataValueField="Sf_Code" CssClass="nice-select">
                                                            </asp:DropDownList>
                                                        </ItemTemplate>
                                                        
                                                    </asp:TemplateField>

                                                    <asp:TemplateField HeaderText="sf_code" Visible="false">
                                                        <ItemTemplate>
                                                            <asp:Label ID="lblsf_code" runat="server" Text='<%#Eval("sf_code")%>'></asp:Label>
                                                        </ItemTemplate>
                                                    </asp:TemplateField>
                                                </Columns>
                                            </asp:GridView>

                                        </div>
                                    </div>
                                    <br />
                                    <div class="row justify-content-center">
                                        <asp:Button ID="btnsave" CssClass="savebutton" runat="server"
                                            Text="Save" OnClick="btnSave_Click" BackColor="#E1CFFF" />
                                    </div>
                                    <div class="loading" align="center">
                                        Loading. Please wait.<br />
                                        <br />
                                        <img src="../../Images/loader.gif" alt="" />
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </center>
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../../Images/loader.gif" alt="" />
            </div>
        </div>
    </form>
</body>
</html>
