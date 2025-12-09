<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rpDDProductBrand_Detail_MR.aspx.cs" Inherits="MIS_Reports_dcview" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Doctor_Productwise_Business_FieldForce</title>
    <link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />
    <script type="text/javascript">
        var popUpObj1;
        function showModalPopUp(sfcode, sf_name, fmonth, fyear, tmonth, tyear, basadOn) {
            popUpObj1 = window.open("rpDoctorProductBusinessView1.aspx?sf_code=" + sfcode + "&sf_name=" + sf_name + "&Year=&Month=&sCurrentDate=&MR=0&FMonth=" + fmonth + "&FYear=" + fyear + "&TMonth=" + tmonth + "&TYear=" + tyear + "&basedOn=" + basadOn,
                     "_blank",
                    "ModalPopUp," +
                    "toolbar=no," +
                    "scrollbars=yes," +
                    "location=no," +
                    "statusbar=no," +
                    "menubar=no," +
                    "addressbar=no," +
                    "resizable=yes," +
                    "width=700," +
                    "height=500," +
                    "left = 0," +
                    "top=0"
                    );
            popUpObj1.focus();

            $(popUpObj1.document.body).ready(function () {
                var ImgSrc = "https://s3.postimg.org/h5u7rfuvn/08_spinner.gif"
                $(popUpObj1.document.body).append('<div><p style="color:blue;margin-top:10%;margin-left:40%;">Loading Please Wait....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:310px; height: 300px;position: fixed;top: 20%;left: 30%;"  alt="" /></div>');
            });
        }

        var popUpObj2;
        function showModalPopUp1(sfcode, sf_name, fmonth, fyear, tmonth, tyear, basadOn) {
            popUpObj2 = window.open("rpDoctorProductBusinessTerrView.aspx?sf_code=" + sfcode + "&sf_name=" + sf_name + "&Year=&Month=&sCurrentDate=&MR=0&FMonth=" + fmonth + "&FYear=" + fyear + "&TMonth=" + tmonth + "&TYear=" + tyear + "&basedOn=" + basadOn,
                     "_blank",
                    "ModalPopUp," +
                    "toolbar=no," +
                    "scrollbars=yes," +
                    "location=no," +
                    "statusbar=no," +
                    "menubar=no," +
                    "addressbar=no," +
                    "resizable=yes," +
                    "width=700," +
                    "height=500," +
                    "left = 0," +
                    "top=0"
                    );
            popUpObj2.focus();

            $(popUpObj2.document.body).ready(function () {
                var ImgSrc = "https://s3.postimg.org/h5u7rfuvn/08_spinner.gif"
                $(popUpObj2.document.body).append('<div><p style="color:blue;margin-top:10%;margin-left:40%;">Loading Please Wait....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:310px; height: 300px;position: fixed;top: 20%;left: 30%;"  alt="" /></div>');
            });
        }
    </script>
    <script language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    <style type="text/css">
        .rptCellBorder {
            border: 1px solid;
            border-color: #999999;
        }

        .remove {
            text-decoration: none;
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
    <link rel="stylesheet" type="text/css" href="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0-beta.3/css/bootstrap.min.css">
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.16/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.5.1/css/buttons.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/responsive/2.2.1/css/responsive.dataTables.css" />
    <link href="../../css/Font-Awesome-4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <link href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.3.0/css/datepicker.css" rel="stylesheet" type="text/css" />
</head>
<body>
    <form id="form1" runat="server">
        <asp:Panel ID="pnlbutton" runat="server">
            <table width="100%">
                <tr>
                    <td width="20%"></td>
                    <td width="80%" align="center">
                        <asp:Label ID="lblHead" Text="Listed Doctor - Product Business View" SkinID="lblMand"
                            Font-Bold="True" Font-Underline="True"
                            runat="server" ForeColor="#CC33FF"></asp:Label>
                    </td>
                    <td align="right">
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnPrint" runat="server" Text="Print" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="return PrintPanel();" />
                                </td>
                                <td>
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClick="btnExcel_Click" />
                                </td>

                                <td>
                                    <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="RefreshParent();" OnClick="btnClose_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </asp:Panel>
        <div>
            <center>
                <br />
                <br />
            </center>
            <center>
                <asp:Panel ID="pnlContents" runat="server" Width="100%">
                    <div>
                        <div align="center">
                        </div>
                        <div>
                            <table width="100%" align="center">
                                <tr>
                                    <td width="2.5%"></td>
                                    <td align="left">
                                        <asp:Label ID="lblIdRegionName" Text="Filed Force Name :" runat="server" SkinID="lblMand"></asp:Label>
                                        <asp:Label ID="lblRegionName" runat="server" SkinID="lblMand" Font-Bold="true"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="lblIDMonth" Text="Month :" runat="server" SkinID="lblMand"></asp:Label>
                                        <asp:Label ID="lblMonth" runat="server" SkinID="lblMand"></asp:Label>
                                    </td>
                                    <td align="left">
                                        <asp:Label ID="lblIDYear" Text="Year :" runat="server" SkinID="lblMand"></asp:Label>
                                        <asp:Label ID="lblYear" runat="server" SkinID="lblMand"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                        </div>
                        <br />
                        <table width="100%" align="center">
                            <tbody>
                                <tr>
                                    <td align="center">
                                        <%--<asp:Table ID="tbl" runat="server" Style="border-collapse: collapse; border: solid 1px Black; font-family: Calibri"
                                            Font-Size="8pt" GridLines="Both" Width="95%">
                                        </asp:Table>--%>
                                        <asp:GridView ID="grdDD" runat="server" HorizontalAlign="Center" OnRowDataBound="grdDD_RowDataBound"
                                            AutoGenerateColumns="False" EmptyDataText="No Records Found" CssClass="table table-bordered tbSSBFS"
                                            HeaderStyle-BackColor="White">
                                            <Columns>
                                                <asp:TemplateField HeaderText="S.No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# (grdDD.PageIndex * grdDD.PageSize) + ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="FieldForce Name">
                                                    <ItemTemplate>
                                                        <asp:Label runat="server" ID="Values" Text='<%# Bind("sf_Name") %>'>
                                                        </asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HQ Name" Visible="true">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSf_HQ" runat="server" Text='<%# Bind("Sf_HQ") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="No of Drs detailed">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblcount" runat="server" Text='<%# Bind("count") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Total Time spent for each product detailing(hh:mm:ss)">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lbltime" runat="server" Text='<%# Bind("time") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Average time spent for each product detailing(hh:mm:ss)">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblavg" runat="server" Text='<%# Bind("avg") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                            <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                                BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                                VerticalAlign="Middle" />
                                        </asp:GridView>
                                    </td>
                                </tr>
                            </tbody>
                        </table>
                    </div>
                </asp:Panel>
            </center>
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
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap-datepicker/1.3.0/js/bootstrap-datepicker.js"></script>
</body>
</html>
