<%@ Page Language="C#" AutoEventWireup="true" CodeFile="TP_Entry_STP_Consol_View.aspx.cs" Inherits="MasterFiles_MR_TP_Entry_STP_Consol_View" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
        $(function () {
            $("[id*=GrdFixationMode] td").bind("click", function () {
                var row = $(this).parent();
                $("[id*=GrdFixationMode] tr").each(function () {
                    if ($(this)[0] != row[0]) {
                        $("td", this).removeClass("selected_row");
                    }
                });
                $("td", row).each(function () {
                    if (!$(this).hasClass("selected_row")) {
                        $(this).addClass("selected_row");
                    } else {
                        $(this).removeClass("selected_row");
                    }
                });
            });
        });
    </script>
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
    <script type="text/javascript">
        $(function () {
            $('#btnExcel').click(function () {
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                return false
            })
        })
    </script>
    <script type="text/javascript" language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
        </script>
    <style type="text/css">
         .selected_row
        {
            background-color: Black;
            color: White;
        }
    .hideleftborder {
border-left-width: 0px;
}
    
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <br />
        <center>
            <br />
            <table width="100%">
                <tr>
                    <td width="80%">
                    </td>
                    <td align="right">
                        <table>
                            <tr style="float:right; margin-right:10px;">
                               <td>
                                   <asp:ImageButton ID="btnPrint" ImageUrl="~/Images/printer.png" runat="server" Width="35px"
                                    Height="30px" OnClientClick="return PrintPanel();" />
                                   &nbsp;&nbsp;&nbsp;
                                </td>
                                <td>
                                    <asp:ImageButton ID="btnExcel" ImageUrl="~/Images/Excels.png" runat="server" Height="30px"
                                    Width="35px" />
                                    &nbsp;&nbsp;&nbsp;
                                </td>                               
                                <td>
                                    <asp:ImageButton ID="btnClose" ImageUrl="~/Images/closebtn.png" runat="server" Height="30px"
                                    Width="35px" OnClientClick="RefreshParent()" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <br />
    <br />
    <asp:Panel ID="pnlContents" runat="server">
            <center>
                <div align="center">
                    <asp:Label ID="lblHead" runat="server" Text="Visit Details for the month of " Font-Underline="True"
                        Font-Bold="True" Font-Names="Verdana" ForeColor="BlueViolet" Font-Size="15pt"></asp:Label>
                    <br />                   
                </div>
                 <br />
                      <div align="center">                    
                        <asp:Label ID="lblFF" runat="server" Text=""  
                          Font-Bold="True" Font-Names="Verdana" Font-Size="9pt"></asp:Label>
                        
                    </div>
        </center>
        <br />
           <asp:GridView ID="GrdFixationMode"  runat="server" AlternatingRowStyle-CssClass="alt"  
                                        AutoGenerateColumns="true" CssClass="mGrids" EmptyDataText="No Records Found"
                                        GridLines="Both" HorizontalAlign="Center" BorderWidth="1" OnRowCreated="GrdFixationMode_RowCreated"
                                         ShowHeader="False" Width="85%" Font-Names="calibri" OnRowDataBound="GrdFixationMode_RowDataBound" 
                                        Font-Size="Small" >
                                        <HeaderStyle Font-Bold="False" />
                                        <PagerStyle CssClass="pgr" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt" />
                                        <RowStyle HorizontalAlign="left" VerticalAlign="Middle" Font-Size="Small" Font-Names="calibri" />
                                        <Columns>
                                        </Columns>
                                        <EmptyDataRowStyle BackColor="AliceBlue" BorderColor="Black" BorderStyle="Solid"
                                            BorderWidth="2" Font-Bold="True" ForeColor="Black" Height="5px" HorizontalAlign="Center"
                                            VerticalAlign="Middle" />
                                    </asp:GridView>

        </asp:Panel>

        <br />
    </div>
    </form>
</body>
</html>
