<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Upload_SDN_GDN_View.aspx.cs" Inherits="MasterFiles_Options_Upload_SDN_GDN_View" %>


<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Upload SDN / GDN View</title>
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
                                <asp:Label ID="lblFieldForce" runat="server" CssClass="label">Fieldforce Name</asp:Label>
                                <asp:DropDownList ID="ddlFieldForce" runat="server" Width="100px">
                                    <asp:ListItem Text="---Select---" Value=""></asp:ListItem>
                                 </asp:DropDownList>
                            </div>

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
                             
                            
                          
                            <div class="w-100 designation-submit-button text-center clearfix">
                                <br />
                                <asp:Button ID="Button1" runat="server" Text="View" CssClass="savebutton" OnClientClick="return Vw()"/>
                            </div>
                               
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <script language="javascript">
            function Vw()
            {
                var fld = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
                var mon = document.getElementById('<%=ddlMonth.ClientID%>').value;
                var yr = document.getElementById('<%=ddlYear.ClientID%>').value;
                var tURL = 'Upload_SDN_GDN_View_Detail.aspx?fld=' + fld + '&mon=' + mon + '&yr=' + yr;
                var x = screen.width;
                var y = screen.height;
                x = x - 250;
                y = y - 200;
                newsarticle = eval('window.open (tURL,"Result","location=no,memubar=no,Height=' + y + ',Width=' + x + ',resizable=no,scrollbars=yes,titlebar=no,toolbar=no,Left=0,top=0")');
                newsarticle.focus();
                return false;
            }
        </script>
    </form>
</body>
</html>