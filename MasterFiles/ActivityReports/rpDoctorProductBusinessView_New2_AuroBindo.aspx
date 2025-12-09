<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rpDoctorProductBusinessView_New2_AuroBindo.aspx.cs" Inherits="MasterFiles_ActivityReports_rpDoctorProductBusinessView_New2_AuroBindo" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Sanfms.info</title>
</head>
<style type="text/css">
    .tblCellFont
    {
        font-size: 9pt;
        font-family: Calibri;
    }
    #loading
    {
        display: block;
        position: absolute;
        top: 0;
        left: 0;
        z-index: 100;
        width: 100vw;
        height: 100vh;
        background-color: rgba(192, 192, 192, 0.5);
        background-image: url("../../Images/loader.gif");
        background-repeat: no-repeat;
        background-position: center;
    }
    #page
    {
        display: none;
    }
</style>
<script type="text/javascript" language="Javascript">
    function RefreshParent() {
        window.opener.document.getElementById('form1').click();
        window.close();
    }
</script>
<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
<script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
<script type="text/javascript">
    $(function () {
        $('#btnExcel').click(function () {
            var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
            location.href = url
            return false
        })
    })
</script>
<script language="javascript" type="text/javascript">
    function callServerButtonEvent(a, b) {
        document.getElementById('<%=lblMonthExc.ClientID%>').value = a;
        document.getElementById("LinkBtn").click();
    }   
</script>


    <script type="text/javascript" src="https://code.jquery.com/jquery-1.12.4.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/4.0.0-beta.3/js/bootstrap.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/dataTables.bootstrap4.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.5.1/js/dataTables.buttons.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/responsive/2.2.1/js/dataTables.responsive.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.5.1/js/buttons.flash.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/pdfmake.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/vfs_fonts.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.5.1/js/buttons.html5.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.5.1/js/buttons.print.min.js"></script>
    <script type="text/javascript">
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

 <script type="text/javascript" src="http://malsup.github.io/jquery.blockUI.js"></script>
    <script type="text/javascript">
        function blockUI() {
            $('#docBusPrd').block({
                message: '<h1>Please Wait...</h1>',
                css: {
                    border: '3px solid #a00',
                    padding: '10px',
                    fontWeight: 'bold'
                }
            });
        }
    </script>
<body>
    <form id="form1" runat="server">
    <table>
        <tr>
            <td>
                <asp:TextBox ID="lblMonthExc" runat="server" ForeColor="White" Width="1px" Height="1px"
                    BackColor="White" Visible="false"></asp:TextBox>
                <asp:Button ID="LinkBtn" runat="server" Font-Names="Verdana" Font-Size="10px" BorderColor="Black"
                    BorderStyle="Solid" Width="1px" Height="1px" OnClick="LinkBtn_Click"  Visible="false"/>
            </td>
        </tr>
    </table>
    <div>
        <br />
        <center>
            <table width="100%">
          
                <tr>
                    <td width="80%">
                    </td>
                    <td align="right">
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnPrint" runat="server" Text="Print" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClick="btnPrint_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        />
                                </td>
                                <td>
                                    <asp:Button ID="btnPDF" runat="server" Text="PDF" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClick="btnPDF_Click" Visible="false" />
                                </td>
                                <td>
                                    <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="RefreshParent();" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <center>
                <asp:Panel ID="pnlContents" runat="server">
                    <div>
                            <div align="center">
                            </div>
                            <div>
                                <table width="80%">
                                    <tbody>
                                    <tr>
                                            <td align="center">
                                    <asp:Label ID="lblProd" runat="server" Text="Listed Doctor Business Entry View" Font-Bold="True"
                                Font-Underline="True" ForeColor="#CC33FF" SkinID="lblMand"></asp:Label>
                                <br />
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Label ID="lblfieldname" runat="server" Font-Size="14px" Text="Fieldforce Name:"
                                                    Font-Bold="true"></asp:Label>
                                                <asp:Label ID="lblname" runat="server" SkinID="lblMand"></asp:Label>
                                                <br />
                                                <br />
                                            </td>
                                        </tr>
                                        <tr>
                                            <td align="center">
                                                <asp:Label ID="lblReport" runat="server" Font-Size="14px" Text="Report Based On:"
                                                    Font-Bold="true"></asp:Label>
                                                <asp:RadioButtonList ID="rbtnBased" RepeatDirection="Horizontal" runat="server" AutoPostBack="true"
                                                    OnSelectedIndexChanged="rbtnBased_SelectedIndexChanged" Onclick="blockUI();">
                                                    <asp:ListItem Value="1" Selected="True" Text=" LISTED DOCTOR BUISNESS VALUE&nbsp;&nbsp;&nbsp;"></asp:ListItem>
                                                    <asp:ListItem Value="2" Text=" PRODUCTWISE LISTED DOCTORS&nbsp;&nbsp;&nbsp;"></asp:ListItem>
                                                    <asp:ListItem Value="3" Text=" LISTED DOCTORWISE PRODUCTS&nbsp;&nbsp;&nbsp;"></asp:ListItem>
                                                   <%-- <asp:ListItem Value="4" Text=" TERRITORY WISE"></asp:ListItem>--%>
                                                </asp:RadioButtonList>
                                            </td>
                                        </tr>
                                    </tbody>
                                </table>
                            </div>
                        <table width="50%">
                            <tr>
                                <td style="width: 15%"></td>
                                <td>
                                    <asp:Label ID="lblFilter" runat="server" Text="Filter By"></asp:Label>
                                    &nbsp;
                                    <asp:DropDownList ID="ddlSrch" runat="server" SkinID="ddlRequired" AutoPostBack="true"
                                        TabIndex="1" OnSelectedIndexChanged="ddlSrch_SelectedIndexChanged">
                                        <asp:ListItem Text="--All--" Value="0" Selected="True"></asp:ListItem>
                                        <asp:ListItem Text="Category" Value="1"></asp:ListItem>
                                        <asp:ListItem Text="Speciality" Value="2"></asp:ListItem>
                                        <asp:ListItem Text="Class" Value="3"></asp:ListItem>
                                        <%--<asp:ListItem Text=" Campaign Wise" Value="5"></asp:ListItem>--%>
                                    </asp:DropDownList>
                                   
                                    &nbsp;
                                    <asp:DropDownList ID="ddlCodeGrp" runat="server" SkinID="ddlRequired" TabIndex="4">
                                    </asp:DropDownList>

                                    &nbsp;
                                    <asp:Button ID="Btnsrc" runat="server" CssClass="BUTTON" Width="30px" Height="25px"
                                        Text="Go" OnClick="Btnsrc_Click"/>
                                </td>
                            </tr>

                        </table>
                            <br />
                    <table id="docBusPrd"  style="width: 100%" align="center">                      
                        <tr>
                            <td>
                                <%--<asp:Table ID="tblhq" runat="server" BorderStyle="Solid" BorderWidth="1" GridLines="Both"
                                    Width="95%">
                                </asp:Table>--%>
                                <asp:GridView ID="GrdFixation" runat="server" AlternatingRowStyle-CssClass="alt"
                                        AutoGenerateColumns="true" CssClass="mGrids" EmptyDataText="No Records Found"
                                        GridLines="Both" HorizontalAlign="Center" BorderWidth="1" OnRowCreated="GrdFixation_RowCreated"
                                         ShowHeader="False" Width="95%" Font-Names="calibri" OnRowDataBound="GrdFixation_RowDataBound" 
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

                                     <asp:GridView ID="GrdFixation1" runat="server" AlternatingRowStyle-CssClass="alt"
                                        AutoGenerateColumns="true" CssClass="mGrids" EmptyDataText="No Records Found"
                                        GridLines="Both" HorizontalAlign="Center" BorderWidth="1" OnRowCreated="GrdFixation1_RowCreated"
                                         ShowHeader="False" Width="95%" Font-Names="calibri" OnRowDataBound="GrdFixation1_RowDataBound" 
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

                                     <asp:GridView ID="GrdFixation2" runat="server" AlternatingRowStyle-CssClass="alt"
                                        AutoGenerateColumns="true" CssClass="mGrids" EmptyDataText="No Records Found"
                                        GridLines="Both" HorizontalAlign="Center" BorderWidth="1" OnRowCreated="GrdFixation2_RowCreated"
                                         ShowHeader="False" Width="95%" Font-Names="calibri" OnRowDataBound="GrdFixation2_RowDataBound" 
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

                                    <asp:GridView ID="GrdFixation3" runat="server" AlternatingRowStyle-CssClass="alt"
                                        AutoGenerateColumns="true" CssClass="mGrids" EmptyDataText="No Records Found"
                                        GridLines="Both" HorizontalAlign="Center" BorderWidth="1" OnRowCreated="GrdFixation3_RowCreated"
                                         ShowHeader="False" Width="95%" Font-Names="calibri" OnRowDataBound="GrdFixation3_RowDataBound" 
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

                                    
                            </td>
                        </tr>
                    </table>
                    </div>
                </asp:Panel>
            </center>
        </center>
    </div>
    </form>
</body>
</html>
