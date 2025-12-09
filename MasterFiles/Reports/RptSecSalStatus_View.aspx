<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RptSecSalStatus_View.aspx.cs" Inherits="MasterFiles_Reports_RptSecSalStatus_View" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
      <style type="text/css">
        .gvHeader th
        {
            padding: 3px;
            background-color: #DDEECC;
            color: maroon;
            border: 1px solid #bbb;
        }
        .gvRow td
        {
            padding: 3px;
            background-color: #ffffff;
            border: 1px solid #bbb;
        }
        .gvAltRow td
        {
            padding: 3px;
            background-color: #f1f1f1;
            border: 1px solid #bbb;
        }
        .gvHeader th:first-child
        {
            display: none;
        }
        .gvRow td:first-child
        {
            display: none;
        }
        .gvAltRow td:first-child
        {
            display: none;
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
    </style>
    
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=pnlContents.ClientID %>");
            var printWindow = window.open('', '', '');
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
                //var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                //location.href = url
                //return false
                var ddlfield_text = '<%=strFieledForceName%>';
                var strFrmMonth = '<%=strFrmMonth%>';
                var FYear = '<%=FYear%>';
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                //location.href = url
                var a = document.createElement("a");
                document.body.appendChild(a);
                a.href = url;
                a.download = ddlfield_text + "_" + strFrmMonth + "_" + FYear +"_.xls";
                a.click();
                setTimeout(function () { window.URL.revokeObjectURL(url); }, 0);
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
    <script type="text/javascript">
        $(document).live('load', function () {
            $('#GrdDoctor tr').each(function () {
                var vara = $(this).find('td').html();
                if (vara != null)
                    alert($(this).find('td').html());
            });
        });
    </script>
        <script type="text/javascript">
        $(document).ready(function () {
            $('#<%= chkDetail.ClientID %>').change(function () {
                var isChecked = 0;
                isChecked = $(this).is(':checked') ? 1 : 0;
                
                    $('#CheckVal').val(isChecked);
               
    });
   });
    </script>
    <script type="text/javascript">
       
        function showLoading() {
            document.getElementById('loading').style.display = 'block';
            //$(".loading").show();
            console.log("Loading shown");
            setTimeout(function () {
                hideLoading();
            }, 2000);
        }

        function hideLoading() {
            document.getElementById('loading').style.display = 'none';
            console.log("Loading hidden");
           
        }
</script>
    <link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />
</head>
<body>
    <form id="form1" runat="server">
       <div>
        <table width="100%">
                <tr>
                    <td width="80%">
                    </td>
                    <td style="float:right;">
                        <table>
                            <tr style="float:right; margin-right:10px;">
                               <td>
                                   
                                    <asp:Button ID="btnPrint" runat="server" Text="Print" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                       OnClientClick="return PrintPanel();"
                                         />
                                </td>&nbsp;&nbsp;&nbsp;
                                <td>
                                   
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        
                                         />
                                </td>&nbsp;&nbsp;&nbsp;
                                
                                <td>
                                    
                                    <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="RefreshParent()"
                                        />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>      

               
                   <asp:Panel ID="pnlContents" runat="server">
              <center>
                
                   <div align="center">
                    <asp:Label ID="lblHead" runat="server" Text="Secondary Sales Status Report for the month of " Font-Underline="True"
                        Font-Bold="True" Font-Names="Verdana" Font-Size="11pt"></asp:Label>
                    <br />
                    <br />
                    <table>
                    <tr>
                        <td> <asp:Label ID="lblSF" runat="server" Font-Bold="true" ForeColor="Black"
                                    Text="FieldForce Name:" Font-Size="10pt"></asp:Label></td>
                            <td colspan="4"><asp:Label ID="LblForceName" runat="server" Font-Bold="True"
                                    Font-Size="10pt"></asp:Label></td>
                            </tr>
                        <tr><td><asp:Label ID="Label1" runat="server" Font-Bold="true" ForeColor="Black"
                                    Text="HQ:" Font-Size="10pt"></asp:Label></td>
                        <td colspan="4"><asp:Label ID="lblHQ" runat="server" Font-Bold="True" Font-Size="10pt"></asp:Label></td></tr>
                                    
                            <tr><td><asp:Label ID="Label2" runat="server" Font-Bold="true" ForeColor="Black"
                                    Text="Desig:" Font-Size="10pt"></asp:Label></td>
                                <td colspan="4">
                                <asp:Label ID="lblDesig" runat="server" Font-Bold="True" Font-Size="10pt"></asp:Label></td></tr>
                            <tr><td>&nbsp;</td></tr>
                            <tr>
                                <td>  
                                    <asp:CheckBox ID="chkDetail" Text="Detail View" runat="server" Font-Size="12pt" ForeColor="Blue" CssClass="label" AutoPostBack="true" oncheckedchanged="CheckBox1_CheckedChanged" />
                                    <asp:Label ID="CheckVal" runat="server" Font-Bold="True" Font-Size="10pt" ></asp:Label>
                                </td>
                            </tr>
                            </table>   
                        <br />
                        <br />
                       </div>   
                       </center>
                <center>
              <asp:Panel ID="Panel1" runat="server">
                <table width="95%"> 
                    <caption>
                        <asp:GridView ID="GetSecSalStus" runat="server" AlternatingRowStyle-CssClass="alt" 
                            AutoGenerateColumns="true" CssClass="mGrids" EmptyDataText="No Records Found" OnRowDataBound="Grd_OnRowDataBound"
                            GridLines="Both" HorizontalAlign="Center"  BorderWidth="1"
                             
                            ShowHeader="true" Width="100%" Font-Names="calibri" Font-Size="Medium">
                            <HeaderStyle Font-Bold="True" BackColor="#99ccff" />
                            <PagerStyle CssClass="pgr" />
                            <SelectedRowStyle BackColor="BurlyWood" />
                            <AlternatingRowStyle CssClass="alt" />
                            <RowStyle HorizontalAlign="left" VerticalAlign="Middle" Font-Size="Small" Font-Names="calibri" />
                            <rowstyle Height="25px" />
                            <Columns>
                             <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Left">
                                    <ItemStyle HorizontalAlign="center"></ItemStyle>
                                    <HeaderStyle></HeaderStyle>
                                    <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%# ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                            <EmptyDataRowStyle BackColor="AliceBlue" BorderColor="Black" 
                                BorderStyle="Solid" BorderWidth="2" Font-Bold="True" ForeColor="Black" 
                                Height="5px" HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:GridView>
                    </caption>
                </table>
            </asp:Panel>
         </center>
        </asp:Panel>
        
       </div>
    
    </form>
</body>
</html>
