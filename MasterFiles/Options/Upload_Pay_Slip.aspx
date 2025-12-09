<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Upload_Pay_Slip.aspx.cs" Inherits="MasterFiles_Options_Upload_Pay_Slip" %>


<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Upload Pay Slip</title>
    <script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
   <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("pnlContents");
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
                
                var dt = new Date();
                var time = dt.getHours() + ":" + dt.getMinutes() + ":" + dt.getSeconds();

                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                let downloadElement = document.createElement('a');
                downloadElement.href = url;
                downloadElement.target = '_self';
                // use .csv as extension on below line if you want to export data as csv
                var filnm = 'Pay_Slip_Details_' + time + '.xls';
                downloadElement.download = filnm;
                document.body.appendChild(downloadElement);
                downloadElement.click();
                return false
            })
        })
    </script>

<style media="print" type='text/css'>
	.noPrnCtrl{display:none;}
</style>
</head>
<body>
    <form id="form1" runat="server">
        
        <ucl:Menu ID="menu1" runat="server" />
        <br />
        <div>
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <br />
                        <h2 class="text-center" id="hHeading" runat="server"></h2>

                        <div class="single-des clearfix">
                                <div style="float: left; width: 45%">
                                    <asp:Label ID="lblMonth" runat="server" CssClass="label" Text="Month"></asp:Label>
                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="nice-select">
                                        <asp:ListItem Value="1" Text="Jan"></asp:ListItem>
                                        <asp:ListItem Value="2" Text="Feb"></asp:ListItem>
                                        <asp:ListItem Value="3" Text="Mar"></asp:ListItem>
                                        <asp:ListItem Value="4" Text="Apr"></asp:ListItem>
                                        <asp:ListItem Value="5" Text="May"></asp:ListItem>
                                        <asp:ListItem Value="6" Text="Jun"></asp:ListItem>
                                        <asp:ListItem Value="7" Text="Jul"></asp:ListItem>
                                        <asp:ListItem Value="8" Text="Aug"></asp:ListItem>
                                        <asp:ListItem Value="9" Text="Sep"></asp:ListItem>
                                        <asp:ListItem Value="10" Text="Oct"></asp:ListItem>
                                        <asp:ListItem Value="11" Text="Nov"></asp:ListItem>
                                        <asp:ListItem Value="12" Text="Dec"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                <div style="float: right; width: 45%">
                                    <asp:Label ID="lblYear" runat="server" CssClass="label" Text="Year"></asp:Label>
                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="nice-select">
                                    </asp:DropDownList>
                                </div>
                            </div>

                        <div class="designation-area clearfix">
                             
                            <div class="single-des clearfix">
                                <asp:Label ID="lblmde" runat="server" CssClass="label">Mode</asp:Label>
                                <asp:DropDownList ID="idmode" runat="server" Width="100px">
                                    <asp:ListItem Text="---Select---" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Insert" Value="Insert"></asp:ListItem>
                                    <asp:ListItem Text="Delete and Insert" Value="Delete_Insert"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="lblExcel" runat="server" CssClass="label">Excel file</asp:Label>
                                <asp:FileUpload ID="FlUploadcsv" runat="server" CssClass="input" />
                            </div><br /><asp:Label runat="server" ID="displbl" Text="" Font-Bold="true" Font-Size="Larger" ForeColor="Red"></asp:Label>
                            <div class="w-100 designation-submit-button text-center clearfix">
                                <br />
                                <asp:Button ID="Button1" runat="server" Text="Upload" CssClass="savebutton" OnClick="btnUpload_Click" />
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="lblIns" runat="server" CssClass="label" ForeColor="Red">Note:</asp:Label>
                                <asp:Label ID="Label1" runat="server" CssClass="label">1) Sheet Name Must be 'Pay_Slip_Details'<br />2) In Mode (Delete and Insert) Insert any one row for particualr (Marketing Representative). Delete Previous all Pay Slip data for that Particluar (Marketing Representative) then insert Excel sheet Data.  </asp:Label>
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="lblExc" runat="server" CssClass="label">Excel Format File</asp:Label>
                                <asp:LinkButton ID="lnkDownload" runat="server" Text="Download Here" OnClick="lnkDownload_Click"> 
                                </asp:LinkButton>
                            </div>

                             <div class="single-des clearfix" id="errdiv" runat="server" visible="false">
                                <asp:Label ID="Label2" runat="server" CssClass="label" Font-Size="Larger" Font-Bold="true" ForeColor="Red">Error File</asp:Label>
                                 <table>
                                    <tr>
                              
                                        <td> 
                                            <input type="submit" name="btnExcel" value="Download Error File" id="btnExcel" style="color:blue;border-color:blueviolet;border-width:1px;border-style:Solid;font-family:Verdana;font-size:20px;height:35px;width:260px;" />
                                        </td>
                                        <td>
                                    
                                        </td>
                                        <td style="visibility:hidden">
                                            <input type="submit" name="btnClose" value="Close" onclick="RefreshParent();" id="btnClose" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                        </td>
                                    </tr>
                                </table>
                            </div>
                        </div>
                    </div><br /><div id="pnlContents" style="width:100%;visibility:visible">
                                 <asp:GridView ID="grd1" runat="server" OnRowDataBound="Gv_RowDataBound" CssClass="mGridImg"></asp:GridView>
                            </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
