<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptTerritorytagging_View.aspx.cs" Inherits="MasterFiles_MR_rptOrder_Booking_View" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order Booking View</title>
    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="description" content="" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="https://fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap"
        rel="stylesheet" />
    <link rel="stylesheet" href="../../assets/css/font-awesome.min.css" />
    <link rel="stylesheet" href="../../assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="../../assets/css/style.css" />
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script language="Javascript">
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
    <style type="text/css">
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
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:Panel ID="pnlbutton" runat="server">
            <table width="100%">
                <tr>
                    <td width="80%"></td>
                    <td align="right">
                        <table>
                            <tr>
                                <td style="padding-right: 30px">
                                    <asp:LinkButton ID="btnPrint" ToolTip="Print" runat="server" OnClick="btnPrint_Click">
                                        <asp:Image ID="Image1" runat="server" ImageUrl="../../../assets/images/Printer.png" ToolTip="Print" Width="35px" Style="border-width: 0px;" />
                                    </asp:LinkButton>
                                    <asp:Label ID="Label2" runat="server" Text="Print" CssClass="label" Font-Size="14px" Font-Bold="true"></asp:Label>
                                </td>
                                <td style="padding-right: 15px">
                                    <asp:LinkButton ID="btnExcel" ToolTip="Excel" runat="server">
                                        <asp:Image ID="Image2" runat="server" ImageUrl="../../../assets/images/Excel.png" ToolTip="Excel" Width="35px" Style="border-width: 0px;" />
                                    </asp:LinkButton>
                                    <asp:Label ID="Label3" runat="server" Text="Excel" CssClass="label" Font-Size="14px" Font-Bold="true"></asp:Label>
                                </td>
                                <td style="padding-right: 50px">
                                    <asp:LinkButton ID="btnClose" ToolTip="Close" runat="server" OnClientClick="RefreshParent();" OnClick="btnClose_Click">
                                        <asp:Image ID="Image4" runat="server" ImageUrl="../../../assets/images/Close.png" ToolTip="Close" Width="35px" Style="border-width: 0px;" />
                                    </asp:LinkButton>
                                    <asp:Label ID="Label4" runat="server" Text="Close" CssClass="label" Font-Size="14px" Font-Bold="true"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <br />
        </asp:Panel>
        <asp:Panel ID="pnlContents" runat="server">
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <table width="0%" align="center">
                            <tr>
                                <td width="100%" align="center">
                                    <asp:Label ID="lblHead" runat="server" Text="Order Booking From " CssClass="reportheader"></asp:Label>
                                </td>
                            </tr>
                        </table>
                        <br />
                        <table width="100%" align="center">
                            <tr>
                                <td align="left">
                                    <asp:Label ID="lblIdRegionName" Text="Filed Force Name :" runat="server" Font-Size="14px" CssClass="label"></asp:Label>
                                    <asp:Label ID="lblRegionName" runat="server" Font-Size="14px" CssClass="label"></asp:Label>
                                </td>                               
                            </tr>
                        </table>
                        <div class="designation-reactivation-table-area clearfix">
                            <br />
                            <div class="display-table clearfix">
                                <div class="table-responsive" style="scrollbar-width: thin; max-height: 700px;">
                                   <%-- <asp:GridView ID="grddr" runat="server" AlternatingRowStyle-CssClass="alt"
                                        AutoGenerateColumns="false" CssClass="table" EmptyDataText="No Records Found"
                                        GridLines="None" HorizontalAlign="Center" RowStyle-HorizontalAlign="Center" OnRowCreated="grddr_RowCreated"
                                        OnRowDataBound="grddr_RowDataBound" ShowHeader="False" Width="100%">--%>
                                          <asp:GridView ID="grddr" runat="server" Width="100%" HorizontalAlign="Center"
                                        AutoGenerateColumns="false" EmptyDataText="No Records Found"
                                        GridLines="None" CssClass="table" PagerStyle-CssClass="gridview1" AlternatingRowStyle-CssClass="alt">
                                         <Columns>
                                            <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Listed Dr Code" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbldr_code" runat="server" Text='<%#Eval("ListedDrCode")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Listed Dr Name" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbldr_name" runat="server" Text='<%#Eval("ListedDr_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Territory Code" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblter_code" runat="server" Text='<%#Eval("territory_code")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Territory(As Per Master)(Present)">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblter_Name" runat="server" Text='<%#Eval("territory_name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Mapped Territory(Geo Tagged)">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblmap_ter" runat="server" Text='<%# Eval("addrs") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Latitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblmap_lat" runat="server" Text='<%# Eval("LAT") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Longitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblmap_long" runat="server" Text='<%# Eval("LONG") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Deviation">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblDevi" runat="server" Text='<%# Eval("Deviation") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="validated Territory(Old)">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblval_terr" runat="server" Text='<%# Eval("validated") %>'></asp:Label>
                                                   <%-- <asp:DropDownList ID="ddlTerritoryName" runat="server" SkinID="ddlRequired" AutoPostBack="true"
                                                        Width="210px" DataTextField="Territory_Name"
                                                        DataValueField="Territory_Name" >
                                                    </asp:DropDownList>--%>
                                                    <%-- OnSelectedIndexChanged="ddlTerritoryName_SelectedIndexChanged" <asp:Label ID="lblval_terr" runat="server" Text='<%# Eval("validated") %>'></asp:Label>--%>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Photo capture of Clinic">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblphoto" runat="server" Text='<%# Eval("Photo") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>                                            
                                        </Columns>
                                        <EmptyDataRowStyle BackColor="AliceBlue" BorderColor="Black" BorderStyle="Solid"
                                            BorderWidth="2" Font-Bold="True" ForeColor="Black" Height="5px" HorizontalAlign="Center"
                                            VerticalAlign="Middle" />
                                    </asp:GridView>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
        </asp:Panel>
    </form>
</body>
</html>




