<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rpt_Call_Average_View_MonthWise.aspx.cs" Inherits="MasterFiles_Reports_rpt_Call_Average_View_MonthWise" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Call Average</title>
   <%-- <link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />--%>
 <link rel="stylesheet" href="../../assets/css/font-awesome.min.css" />
    <link rel="stylesheet" href="../../assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="../../assets/css/style.css" />
        <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
     <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
     <script type="text/javascript">
         function PrintPanel() {
             var panel = document.getElementById("<%=pnlContents.ClientID %>");
             var printWindow = window.open('', '', 'height=400,width=800');
             printWindow.document.write('<html><head>');
             printWindow.document.write('</head><body >');
             printWindow.document.write(panel.innerHTML);
             printWindow.document.write('</body></html>');
             printWindow.document.close();
             setTimeout(function () {
                 printWindow.print();
             }, 500);
             return false;
         }
    </script>
    <script language="Javascript"  type="text/javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script> 
     <script type="text/javascript">
         $(function () {
             $('#btnExcel').click(function () {
                 var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                 location.href = url
                 return false
             })
         })
    </script>
     <script type="text/javascript">
         var popUpObj;
         var randomnumber = Math.floor((Math.random() * 100) + 1);
         function showModalPopUp(SF_Name, sf_code, Year, Month, Mode) {
             //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
             popUpObj = window.open("rptRemarks.aspx?SF_Name=" + SF_Name + "&sf_code=" + sf_code + "&Year=" + Year + "&Month=" + Month + "&Mode=" + Mode,
                 "ModalPopUp" + randomnumber,
                 "toolbar=no," +
                 "scrollbars=yes," +
                 "location=no," +
                 "statusbar=no," +
                 "menubar=no," +
                 "addressbar=no," +
                 "resizable=yes," +
                 "width=800," +
                 "height=600," +
                 "left = 0," +
                 "top=0"
             );
             popUpObj.focus();
             // LoadModalDiv();
         }
          
    </script>
     <style type="text/css">
        .display-Approvaltable .table tr:nth-child(4) td:first-child {
            background-color: #DCE2E8;
           
        }

        .display-Approvaltable .table tr:nth-child(3) {
           
            border-bottom: 10px solid #fff;
        }

        .display-Approvaltable .table tr:first-child, .display-Approvaltable .table tr:nth-child(2) {
            padding: 20px 10px;
            
            border-bottom: 2px solid #dce2e8;
        }

        /*.gridview-table {
    max-width: 100%; 
    width: auto;
    margin: 0 auto;
}*/

        .gridview-table {
   
    width: 100%;
     width: auto;
    margin: 0 auto;
}

   
    </style>


    
  <%--  <style type="text/css">
        .box {
            background: #FFFFFF;
            border: 2px solid #FC8EAC;
            border-radius: 8px;
        }

        .box2 {
            background: #FFFFFF;
            border: 2px solid #7E8D29;
            border-radius: 8px;
        }

        .table td, .table th {
            border-top: 0px solid !important;
        }     
    </style>--%>
</head>


<body>
   <form id="form1" runat="server">
    <div>
        <br />
        <div class="row justify-content-center">
            <div class="col-lg-12">
                <div class="row justify-content-center">
                    <div class="col-lg-9">
                    </div>
                    <div class="col-lg-3">
                        <table width="100%">
                            <tr>
                                <td></td>
                                <td align="right">
                                    <table>
                                        <tr>
                                            <td style="padding-right: 30px">
                                                <asp:LinkButton ID="btnPrint" ToolTip="Print" runat="server" OnClientClick="return PrintPanel();">
                                                    <asp:Image ID="Image1" runat="server" ImageUrl="../../../assets/images/Printer.png" ToolTip="Print" Width="35px" Style="border-width: 0px;" />
                                                </asp:LinkButton>
                                                <asp:Label ID="Label1" runat="server" Text="Print" CssClass="label" Font-Size="14px"></asp:Label>
                                            </td>
                                            <td style="padding-right: 15px">
                                                <asp:LinkButton ID="btnExcel" ToolTip="Excel" runat="server">
                                                    <asp:Image ID="Image2" runat="server" ImageUrl="../../../assets/images/Excel.png" ToolTip="Excel" Width="35px" Style="border-width: 0px;" />
                                                </asp:LinkButton>
                                                <asp:Label ID="Label2" runat="server" Text="Excel" CssClass="label" Font-Size="14px"></asp:Label>
                                            </td>
                                            <td style="padding-right: 100px">
                                                <asp:LinkButton ID="btnClose" ToolTip="Close" runat="server" OnClientClick="RefreshParent();">
                                                    <asp:Image ID="Image4" runat="server" ImageUrl="../../../assets/images/Close.png" ToolTip="Close" Width="35px" Style="border-width: 0px;" />
                                                </asp:LinkButton>
                                                <asp:Label ID="Label4" runat="server" Text="Close" CssClass="label" Font-Size="14px"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </div>

        <br />

        <div class="container home-section-main-body position-relative clearfix" style="max-width:1650px;">
            <div class="row justify-content-center">
                <div class="col-lg-12">
                    <asp:Panel ID="pnlContents" runat="server">
                        <div align="center">
                            <asp:Label ID="lblHead" runat="server" Text="Call Average Sheet " CssClass="reportheader"></asp:Label>
                        </div>
                        <table width="100%" align="center">
                            <tr>
                                <td width="2.5%"></td>
                                <td align="left" width="45%">
                                    <asp:Label ID="lblIdRegionName" Text="Filed Force Name :" runat="server" Font-Size="14px" CssClass="label"></asp:Label>
                                    <asp:Label ID="lblRegionName" runat="server" Font-Size="14px" CssClass="label"></asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblIDMonth" Text="Month :" runat="server" Font-Size="14px" CssClass="label"></asp:Label>
                                    <asp:Label ID="lblMonth" runat="server" Font-Size="14px" CssClass="label"></asp:Label>
                                </td>
                                <td align="left">
                                    <asp:Label ID="lblIDYear" Text="Year :" runat="server" Font-Size="14px" CssClass="label"></asp:Label>
                                    <asp:Label ID="lblYear" runat="server" Font-Size="14px" CssClass="label"></asp:Label>
                                </td>
                            </tr>
                        </table>

                        <br />

                       
                        <div class="display-Approvaltable clearfix">
                            <div class="table-responsive" style="width: 100%;">

                                <asp:Panel ID="Panel1" runat="server" Style="width:auto;">
                                    <table style="width: 100%; table-layout: auto;">
                                        <tr>
                                            <td>
                                                <asp:GridView ID="GrdFixation" runat="server" AlternatingRowStyle-CssClass="alt"
                                                    AutoGenerateColumns="true" CssClass="gridview-table" EmptyDataText="No Records Found"
                                                    GridLines="Both" HorizontalAlign="Center" OnRowCreated="GrdFixation_RowCreated"
                                                    ShowHeader="False" Width="100%" OnRowDataBound="GrdFixation_RowDataBound">
                                                    <PagerStyle CssClass="gridview1" />
                                                    <Columns>
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                                </asp:GridView>
                                            </td>
                                        </tr>
                                    </table>
                                </asp:Panel>

                            </div>
                        </div>

                    </asp:Panel>
                </div>
            </div>
        </div>

        <br />
        <br />
    </div>
</form>

</body>
</html>
