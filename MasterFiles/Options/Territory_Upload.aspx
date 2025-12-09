<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Territory_Upload.aspx.cs" Inherits="MasterFiles_Options_Territory_Upload" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
   <title>Cluster Upload - Bulk</title>
    <style type="text/css">
        .modal
        {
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
        .loading
        {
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
        #divdr
        {
            font-family: Verdana;
            font-size: small;
            font-weight: bold;
            padding: 2px;
            border: solid 1px;
            width: 130px;
        }
        #detail
        {
            font-family: Verdana;
            font-size: Smaller;
            border: solid 1px;
            width: 130px;
            padding: 2px;
        }
          #divcat
        {
            font-family: Verdana;
            font-size: small;
            font-weight: bold;
            padding: 2px;
            border: solid 1px;
            width: 90px;
        }
        #detailcat
        {
            font-family: Verdana;
            font-size: Smaller;
            border: solid 1px;
            width: 90px;
            padding: 2px;
        }
            #divTerr
        {
            font-family: Verdana;
            font-size: small;
            font-weight: bold;
            padding: 2px;
            border: solid 1px;
            width: 120px;
        }
        #detailTerr
        {
            font-family: Verdana;
            font-size: Smaller;
            border: solid 1px;
            width: 120px;
            padding: 2px;
        }
     
            #divcls
        {
            font-family: Verdana;
            font-size: small;
            font-weight: bold;
            padding: 2px;
            border: solid 1px;
            width: 120px;
        }
        #detailCls
        {
            font-family: Verdana;
            font-size: Smaller;
            border: solid 1px;
            width: 120px;
            padding: 2px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
     <ucl:Menu ID="menu1" runat="server" />
    <br />
    <center>
   
   
        <div class="container home-section-main-body position-relative clearfix">
            <div class="row justify-content-center">
                <div class="col-lg-12">
                    <br />
                    <h2 class="text-center" id="hHeading" runat="server"></h2>

                    <div class="row justify-content-center">
                        <div class="col-lg-6">
                            <div class="designation-area clearfix">
                                <div class="single-des clearfix">

                                     <asp:Label ID="lblExcel" runat="server" CssClass="label" Font-Size="Small" Font-Names="Verdana">Excel file</asp:Label>
                                <asp:FileUpload ID="FlUploadcsv" runat="server"  CssClass="input"/>
                                
                                </div>
                               
                                <div class="single-des clearfix">
                                </div>
                                <div class="w-100 designation-submit-button text-center clearfix">
                                    <br />
                                    <asp:Button ID="Button1" runat="server" Width="70px" Height="25px"  Font-Size="Medium"  CssClass="savebutton"
                                    Text="Upload" OnClick="btnUpload_Click" />
                                </div>
                                <div class="single-des clearfix">
                                   <asp:Label ID="lblIns" runat="server" CssClass="label" Text="Note:" ForeColor="Red"></asp:Label>
                                    <br />
                                      <asp:Label ID="Label1" runat="server" CssClass="label" Width="280px" Font-Size="11px" Font-Names="Verdana" Text="1) Column Name Should not change."></asp:Label>
                             
                                    <br />
                                    <asp:Label ID="Label2" runat="server" CssClass="label" Width="280px" Font-Size="11px" Font-Names="Verdana" Text="2) HQ -> 1, EX -> 2, OS -> 3 and OS-EX -> 4."></asp:Label>
                          
                                    <br />
                                    
                                </div>
                                 <asp:Label ID="lblExc" runat="server" Text="Excel Format File" Font-Size="Medium"></asp:Label>
                                <asp:LinkButton ID="lnkDownload" runat="server" Font-Size="12px" Font-Names="Verdana"
                                    Text="Download Here" OnClick="lnkDownload_Click"> 
                                </asp:LinkButton>
                              
                            </div>
                        </div>
                          </div>
                    </div>
                </div>
            </div>
      

   
    </center>
       <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../Images/loader.gif" alt="" />
        </div>
    </form>
</body>
</html>


 
