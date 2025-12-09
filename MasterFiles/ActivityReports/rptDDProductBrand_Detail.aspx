<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptDDProductBrand_Detail.aspx.cs"
    Inherits="MasterFiles_ActivityReports_rptDDProductBrand_Detail" %>

<!DOCTYPE html>
<html lang="en">
<head id="Head1" runat="server">
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge">
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <title></title>
    <link rel="stylesheet" type="text/css" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0-beta.3/css/bootstrap.min.css">
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.16/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.5.1/css/buttons.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/responsive/2.2.1/css/responsive.dataTables.css" />
    <script>
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    <style>
        div.container
        {
            max-width: 1200px;
        }

        #GrdFixation th, td
        {
            font-size: small;
        }
    </style>
         <script type="text/javascript">
        function PrintPanel() {
          var panel = document.getElementById("<%=pnlContents.ClientID %>");
            var printWindow = window.open('', '', 'height=400,width=800');
            printWindow.document.write('<html><head><style type="text/css"> h3, h5 { margin: 0px; }body {font-family: Arial !important;}.signPanel {border: 3px solid #000000;width: 200px;margin-left: 0px;text-align:center;}#GrdSubActiviy > tbody > tr:nth-child(1) {border: 1px solid #000000;}#pnlContents > div > center > table  {border-collapse: collapse;}</style>');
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
</head>
<body>
    <form id="form1" runat="server">
        <div class="container-fluid">
            <table style="width: 100%;">
                <tr>
                    <td style="width: 80%;"></td>
                    <td>
                        <table>
                            <tr>
                                <td>
                                    <br />
                                </td>
                                <td align="right">
                                    <table>
                                        <tr>
                                            <td>
                                                <asp:Button ID="btnPrint" runat="server" Text="Print" Font-Names="Verdana" Font-Size="10px"
                                                    BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                                    OnClientClick="return PrintPanel();"/>
                                            </td>
                                            <td>
                                                <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                                    BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                                    OnClick="btnExcel_Click" />
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="pnlContents" runat="server" Width="100%">
                <div style="text-align: center; width: 90%;">
                    <br />
                    <asp:Label ID="lblHead" runat="server" Font-Underline="True" Font-Bold="True" Font-Names="Verdana" Font-Size="11pt"></asp:Label>
                    <br />
                    <asp:Label ID="lblSfName" runat="server" Font-Underline="True" Font-Bold="True" Font-Names="Verdana" Font-Size="11pt"></asp:Label>
                    <br />
                </div>
                <br />
                <asp:Repeater runat="server" ID="rowRepeaterDD" OnItemDataBound="rowRepeaterDD_ItemBound">
                    <HeaderTemplate>
                        <table id="tbSSBFS" class="table table-bordered tbSSBFS" style="width: 100%">
                            <thead>
                                <tr>
                                    <th>
                                        <asp:Label runat="server" ID="lblHSl_No" Text="Sl No" />
                                    </th>
                                    <th>
                                        <asp:Label runat="server" ID="lblActivity_Date" Text="Date" />
                                    </th>
                                    <th>
                                        <asp:Label runat="server" ID="lblFF" Text="Fieldforce Name" />
                                    </th>
                                    <th>
                                        <asp:Label runat="server" ID="lblDoctor" Text="Doctor Name" />
                                    </th>
                                    <th>
                                        <asp:Label runat="server" ID="lblSpecialty" Text="Specialty" />
                                    </th>
                                    <th>
                                        <asp:Label runat="server" ID="lblCategory" Text="Category" />
                                    </th>
                                    <asp:Repeater runat="server" ID="headerRepeater1">
                                        <ItemTemplate>
                                            <th style="text-align: center">
                                                <asp:Label runat="server" ID="lblProd_Detail_Sl_No" Text='<%# Eval("id") %>' Visible="false" />
                                                <asp:Label runat="server" ID="lblProduct_Brd_Code" Text='<%# Eval("cateid") %>' Visible="false" />
                                                <asp:Label runat="server" ID="lblProduct" Text='<%# Eval("name") %>' />
                                            </th>
                                        </ItemTemplate>
                                    </asp:Repeater>
                                    <th>
                                        <asp:Label runat="server" ID="lblTotalTSpent" Text="Total Time Spent - Doctorwise (hh:mm:ss)" />
                                    </th>
                                </tr>
                            </thead>
                    </HeaderTemplate>
                    <ItemTemplate>
                        <tr>
                            <td>
                                <asp:Label runat="server" ID="lblSl_No" Text='<%# Container.ItemIndex + 1 %>' />
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblActivity_Date" Text='<%# Eval("Activity_Date") %>' />
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblsf_name" Text='<%# Eval("sf_name") %>' />
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblDrCode" Text='<%# Eval("ListedDrCode") %>' Visible="false" />
                                <asp:Label runat="server" ID="lblDrName" Text='<%# Eval("ListedDr_Name") %>' />
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblSpeciality" Text='<%# Eval("Doc_Spec_ShortName") %>' />
                            </td>
                            <td>
                                <asp:Label runat="server" ID="lblCategory" Text='<%# Eval("Doc_Cat_ShortName") %>' />
                            </td>
                            <asp:Repeater runat="server" ID="columnRepeater">
                                <ItemTemplate>
                                    <td>
                                        <asp:Label runat="server" ID="lblProd_Detail_Sl_No" Text='<%# Eval("id") %>' Visible="false" />
                                        <asp:Label runat="server" ID="lblProduct_Brd_Code" Text='<%# Eval("cateid") %>' Visible="false" />
                                        <asp:Label runat="server" ID="lblTime" />
                                        <%--<asp:Label runat="server" ID="lblTime" Text='<%# Eval("Time") %>' />--%>
                                    </td>
                                </ItemTemplate>
                            </asp:Repeater>
                            <td>
                                <asp:Label runat="server" ID="lblTotal" />
                            </td>
                        </tr>
                    </ItemTemplate>
                    <FooterTemplate>
                        <tr>
                            <td style="font-weight: bold;" colspan="6">NO. OF DOCTORS DETAILED FOR EACH PRODUCT</td>
                            <asp:Repeater runat="server" ID="columnRepeater1">
                                <ItemTemplate>
                                    <td>
                                        <asp:Label runat="server" ID="lblProd_Detail_Sl_No" Text='<%# Eval("id") %>' Visible="false" />
                                        <asp:Label runat="server" ID="lblProduct_Brd_Code" Text='<%# Eval("cateid") %>' Visible="false" />
                                        <asp:Label runat="server" ID="lblCount" />
                                    </td>
                                </ItemTemplate>
                            </asp:Repeater>
                            <td>
                                <asp:Label runat="server" ID="lblCountTotal" />
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold;" colspan="6">TOTAL TIME SPENT FOR EACH PRODUCT DETAILING (hh:mm:ss)</td>
                            <asp:Repeater runat="server" ID="columnRepeater2">
                                <ItemTemplate>
                                    <td>
                                        <asp:Label runat="server" ID="lblProd_Detail_Sl_No" Text='<%# Eval("id") %>' Visible="false" />
                                        <asp:Label runat="server" ID="lblProduct_Brd_Code" Text='<%# Eval("cateid") %>' Visible="false" />
                                        <asp:Label runat="server" ID="lblSum" />
                                    </td>
                                </ItemTemplate>
                            </asp:Repeater>
                            <td>
                                <asp:Label runat="server" ID="lblSumTotal" />
                            </td>
                        </tr>
                        <tr>
                            <td style="font-weight: bold;" colspan="6">AVERAGE TIME SPENT FOR EACH PRODUCT DETAILING (hh:mm:ss)</td>
                            <asp:Repeater runat="server" ID="columnRepeater3">
                                <ItemTemplate>
                                    <td>
                                        <asp:Label runat="server" ID="lblProd_Detail_Sl_No" Text='<%# Eval("id") %>' Visible="false" />
                                        <asp:Label runat="server" ID="lblProduct_Brd_Code" Text='<%# Eval("cateid") %>' Visible="false" />
                                        <asp:Label runat="server" ID="lblAvg" />
                                    </td>
                                </ItemTemplate>
                            </asp:Repeater>
                            <td>
                                <asp:Label runat="server" ID="lblAvgTotal" />
                            </td>
                        </tr>
                        </table>
                    </FooterTemplate>
                </asp:Repeater>
                <br />
            </asp:Panel>
        </div>
    </form>
    <script src="https://code.jquery.com/jquery-1.12.4.min.js"></script>
    <script src="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0-beta.3/js/bootstrap.min.js"></script>
    <script src="https://cdn.datatables.net/1.10.16/js/jquery.dataTables.min.js"></script>
    <script src="https://cdn.datatables.net/1.10.16/js/dataTables.bootstrap4.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.5.1/js/dataTables.buttons.js"></script>
    <script src="https://cdn.datatables.net/responsive/2.2.1/js/dataTables.responsive.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.5.1/js/buttons.flash.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/pdfmake.min.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/vfs_fonts.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.5.1/js/buttons.html5.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.5.1/js/buttons.print.min.js"></script>
    <script>
        $(document).ready(function () {
            $('#tbSSBFS').DataTable({
                dom: 'Bfrtip',
                paging: false,
                searching: false,
                ordering: false,
                processing: true,
                info: false,
                buttons: []
            });
        });
    </script>
</body>
</html>
