<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TpValidate.aspx.cs" Inherits="TpValidate" %>

<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head>
    <title>E-Reporting Sales & Analysis</title>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <title>Welcome Corporate – HQ</title>
    <meta name="description" content="">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <link rel="shortcut icon" type="image/png" href="assets/images/logo.png" />
    <link href="https://fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap" rel="stylesheet">
    <link rel="stylesheet" href="assets/css/font-awesome.min.css">
 
     <style>
         .savebutton {
    width: 100px;
    height: 32px;
    border-radius: 8px;
    background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);
    cursor: pointer;
    border: 0px;
    color: #ffffff;
    font-size: 14px;
    font-weight: 600;
    margin: 0 3px;
    padding: 0px;
    margin-top: 5px;
    margin-bottom: 5px;
}

     </style>
     
    
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.9.1/jquery.min.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(window).load(function () {
            $(".loader").delay(2000).fadeOut("slow");
        });
    </script>

     <style type="text/css">
      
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
    <script type="text/javascript" language="javascript">
        window.onload = function () {
            noBack();
        }
        function noBack() {
            window.history.forward();
        }
    </script>
    <script type="text/javascript">
        jQuery(document).ready(function () {
            jQuery("marquee").hover(function () {
                this.stop();
            }, function () {
                this.start();
            });
        });
    </script>
 
</head>
<body>
    <form id="form1" runat="server">
         <div>
    <table width="100%">
     <tr>
         
            
                <td align="left">
                    <asp:Label ID="LblUser" runat="server" Text="User" Style="text-transform: capitalize;
                        font-size: 22px;" ForeColor="DarkGreen" Font-Bold="True" Font-Names="Verdana"> </asp:Label>
                </td>
                 <td align="right">
                    <asp:Label ID="lbldiv_name" runat="server" Text="Division Name" Style="text-transform: capitalize;
                        font-size: 22px;" ForeColor="OrangeRed" Font-Bold="True" Font-Names="Verdana"> </asp:Label>
                </td>
            </tr>
    <tr>

    

    </tr>
    
    </table>

         <div class="container home-section-main-body position-relative clearfix" style="width: 1330px; max-width: 1350px !important;">
                <div class="row justify-content-center">
                    <br /><div class="col-lg-12">
                        <div style="margin-left: 70%">
                            <asp:Button ID="btnHome" runat="server" CssClass="savebutton" Text="Go To Home Page" OnClick="btnHome_Click" Width="200px" Visible="false" />
                      &nbsp;&nbsp;&nbsp;
                             <asp:Button ID="btnLogout" runat="server" CssClass="savebutton" Text="Logout" OnClick="btnLogout_Click" />
                            <asp:HiddenField runat="server" ID="hlvl" />
                        </div><br /><br />
                        <div ID="dsplbl" runat="server">
                            <center><a href='MasterFiles/MR/TourPlan_sbpl.aspx' id="disp_mr" runat="server" visible="false">Click here to Enter TP Entry</a></center>
                            <center><a href='MasterFiles/MGR/TourPlan_Calen_Sbpl.aspx' id="disp_mgr" runat="server" visible="false">Click here to Enter TP Entry</a></center>
                        </div>

                        <br /><br /><div>
                            <center><asp:Label ID="lbldisp" runat="server" Font-Size="Medium" Font-Bold="true" ForeColor="Red" Visible="false"></asp:Label></center>
                            <center><asp:Panel ID="pnl1" runat="server"></asp:Panel></center>
                        </div>
                        <div class="loading" align="center">
                            Loading. Please wait.<br />
                            <br />
                            <img src="Images/loader.gif" alt="" />
                        </div>
                    </div>
                </div>
            </div>
    </form>
    
</body>
</html>
