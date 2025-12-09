<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Upload_SDN_GDN.aspx.cs" Inherits="MasterFiles_Options_Upload_SDN_GDN" %>


<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Upload SDN / GDN</title>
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
                var filnm = 'SDN_GDN_Details_' + time + '.xls';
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
 
                        <div class="designation-area clearfix">

                            <div class="single-des clearfix" style="display:none">
                                <asp:Label ID="Label3" runat="server" CssClass="label">Type</asp:Label>
                                <asp:DropDownList ID="idtype" runat="server" Width="100px">
                                    <asp:ListItem Text="SDN / GDN" Value="SDN_GDN"></asp:ListItem>
                                    <asp:ListItem Text="SDN (Sample)" Value="SDN"></asp:ListItem>
                                    <asp:ListItem Text="GDN (Gift/Input)" Value="GDN"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                             
                            <div class="single-des clearfix" style="display:none">
                                <asp:Label ID="lblmde" runat="server" CssClass="label">Mode</asp:Label>
                                <asp:DropDownList ID="idmode" runat="server" Width="100px">
                                    <asp:ListItem Text="Insert" Value="Insert"></asp:ListItem>
                                    <asp:ListItem Text="Delete and Insert" Value="Delete_Insert"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="lblExcel" runat="server" CssClass="label">Excel file</asp:Label>
                                <asp:FileUpload ID="FlUploadcsv" runat="server" CssClass="input"  Width="500px" />
                            </div><br /><asp:Label runat="server" ID="displbl" Text="" Font-Bold="true" Font-Size="Larger" ForeColor="Red"></asp:Label>
                            <div class="w-100 designation-submit-button text-center clearfix">
                                <br />
                                <asp:Button ID="Button1" runat="server" Text="Upload" CssClass="savebutton" OnClick="btnUpload_Click" />
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="lblIns" runat="server" CssClass="label" ForeColor="Red">Note:</asp:Label>
                                <asp:Label ID="Label1" runat="server" CssClass="label">1) Sheet Name Must be 'SDN_GDN_Details'<br />2) Every Time Insert New Data. For example alredy any thing upload wrong means. Please Delete the Previous data for the Particular Month and Upload New.  </asp:Label>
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
                             
                    </div></div> <br /><div id="pnlContents" style="width:100%;visibility:visible">
                                 <asp:GridView ID="grd1" runat="server" OnRowDataBound="Gv_RowDataBound" CssClass="mGridImg"></asp:GridView>
                            </div>
                </div>
            </div>
        </div>
    </form>
</body>
</html>
