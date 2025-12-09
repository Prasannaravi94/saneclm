<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ProductView.aspx.cs" Inherits="MasterFiles_ProductView" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Product Details - View</title>
      <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
 <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
</head>
    <style>
           .display-table .table th {
            font-size: 12px !important;
        }
    </style>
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
<body style="overflow-x:scroll">
    <form id="form1" runat="server">
        <div>
            <ucl:Menu ID="menu1" runat="server" />

            <div class="home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                       <%-- <br />
                        <h2 class="text-center">Product Details - View</h2>--%>
                        <%---------------------------------%>
                         <div class="row justify-content-center">
                            <div class="col-lg-9">
                                <div align="center">
                                    <br />
                                    <asp:Label ID="lblHead" runat="server" Text="Product Details - View" CssClass="reportheader"></asp:Label>
                                    <%-- <br />
                            <asp:Label ID="LblForceName" runat="server" CssClass="reportheader" ForeColor="#696d6e" Font-Size="18px"></asp:Label>--%>
                                </div>
                            </div>
                            <div class="col-lg-3">
                                <br />
                                <table width="100%">
                                    <tr>
                                        <td></td>
                                        <td align="right">
                                            <table>
                                                <tr>
                                                    <%--    <td style="padding-right: 30px">
                                                        <asp:LinkButton ID="btnPrint" ToolTip="Print" runat="server" OnClientClick="return PrintPanel();">
                                                            <asp:Image ID="Image1" runat="server" ImageUrl="../../../assets/images/Printer.png" ToolTip="Print" Width="35px" Style="border-width: 0px;" />
                                                        </asp:LinkButton>
                                                        <asp:Label ID="Label1" runat="server" Text="Print" CssClass="label" Font-Size="14px"></asp:Label>

                                                    </td>--%>
                                                    <td style="padding-right: 15px">
                                                        <asp:LinkButton ID="btnExcel" ToolTip="Excel" runat="server">
                                                            <asp:Image ID="Image2" runat="server" ImageUrl="../../../assets/images/Excel.png" ToolTip="Excel" Width="35px" Style="border-width: 0px;" />
                                                        </asp:LinkButton>
                                                        <asp:Label ID="Label2" runat="server" Text="Excel" CssClass="label" Font-Size="14px"></asp:Label>
                                                    </td>
                                                    <%--  <td style="padding-right: 15px">
                                                        <asp:LinkButton ID="btnPDF" ToolTip="PDF" runat="server" Visible="false" OnClick="btnPDF_Click">
                                                            <asp:Image ID="Image3" runat="server" ImageUrl="../../../assets/images/pdf.png" ToolTip="Excel" Width="35px" Style="border-width: 0px;" />
                                                        </asp:LinkButton>
                                                        <asp:Label ID="Label3" runat="server" Text="PDF" CssClass="label" Font-Size="14px" Visible="false"></asp:Label>

                                                    </td>--%>
                                                    <%--   <td style="padding-right: 50px">
                                                        <asp:LinkButton ID="btnClose" ToolTip="Close" runat="server" OnClientClick="RefreshParent();">
                                                            <asp:Image ID="Image4" runat="server" ImageUrl="../../../assets/images/Close.png" ToolTip="Close" Width="35px" Style="border-width: 0px;" />
                                                        </asp:LinkButton>
                                                        <asp:Label ID="Label4" runat="server" Text="Close" CssClass="label" Font-Size="14px"></asp:Label>
                                                    </td>--%>
                                                </tr>
                                            </table>
                                        </td>
                                    </tr>
                                </table>
                                <br />
                            </div>
                        </div>
                        <%-----------------------%>
                        <div class="row justify-content-center">
                            <div class="col-lg-3">
                                <asp:Label ID="lblGiftType" runat="server" Text="Search By" CssClass="label"></asp:Label>
                                <asp:DropDownList ID="ddlSrch" runat="server" CssClass="custom-select2 nice-select" SkinID="ddlRequired" AutoPostBack="true"
                                    TabIndex="1" OnSelectedIndexChanged="ddlSrch_SelectedIndexChanged">
                                    <asp:ListItem Text="All" Value="1" Selected="True"></asp:ListItem>
                                    <asp:ListItem Text="Product Name" Value="2"></asp:ListItem>
                                    <asp:ListItem Text="Product Category" Value="3"></asp:ListItem>
                                    <asp:ListItem Text="Product Group" Value="4"></asp:ListItem>
                                    <asp:ListItem Text="Product Brand" Value="5"></asp:ListItem>
                                    <asp:ListItem Text="Sub Division" Value="6"></asp:ListItem>
                                    <asp:ListItem Text="State" Value="7"></asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="col-lg-3">
                                <div class="single-des clearfix" style="padding-top: 18px">
                                    <asp:TextBox ID="TxtSrch" runat="server" Width="100%" CssClass="input" Visible="false"></asp:TextBox>
                                </div>
                                <div style="margin-top:-18px">
                                    <asp:DropDownList ID="ddlProCatGrp" runat="server" AutoPostBack="false" OnSelectedIndexChanged="ddlProCatGrp_SelectedIndexChanged"
                                        CssClass="nice-select" TabIndex="4" Visible="false">
                                    </asp:DropDownList>
                                      
                                </div>

                            </div>
                              <div class="col-lg-6" style="margin-top: 19px">
                                   <asp:Button ID="Btnsrc" runat="server" CssClass="savebutton" Width="50px"  
                                    Text="Go" OnClick="Btnsrc_Click" Visible="false" />
                                  </div>
                        </div>
                        <br />
      
                        <div class="display-table clearfix">
                            <div class="table-responsive" style="overflow:inherit">
                                    <asp:Panel ID="pnlContents" runat="server" Width="100%">
                                <asp:GridView ID="grdProduct" runat="server" Width="100%" HorizontalAlign="Center" EmptyDataText="No Records Found"
                                    AutoGenerateColumns="false" GridLines="None" CssClass="table"
                                    AllowSorting="True" OnSorting="grdProduct_Sorting">

                                    <Columns>
                                        <asp:TemplateField HeaderText="#">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="Product_Detail_Code"  HeaderText="Product Code" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProdCode" runat="server" Width="60px" Text='<%#Eval("Product_Detail_Code")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="Product_Detail_Name" HeaderText="Product Name" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProName" runat="server" Width="60px" Text='<%# Bind("Product_Detail_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Product Description" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProDes" runat="server" Text='<%# Bind("Product_Description") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sale Unit" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSaleUn" Width="60px" runat="server" Text='<%# Bind("Product_Sale_Unit") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sample Unit">
                                            <ItemStyle Width="100px" />
                                            <ItemTemplate>
                                                <asp:Label ID="lblsam1" runat="server" Width="50px" Text='<%# Bind("Product_Sample_Unit_One") %>'></asp:Label>
                                                <%-- </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample Unit2">
                                <ItemTemplate>--%>
                                                <asp:Label ID="lblsam2" runat="server" Width="50px" Text='<%# Bind("Product_Sample_Unit_Two") %>'></asp:Label>
                                                <%--</ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Sample Unit3">
                                <ItemTemplate>--%>
                                                <asp:Label ID="lblsam3" runat="server" Width="50px" Text='<%# Bind("Product_Sample_Unit_Three") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="Product_Grp_Name" HeaderText="Product Group">
                                            <ItemTemplate>
                                                <asp:Label ID="lblgr" runat="server" Width="80px" Text='<%# Bind("Product_Grp_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField SortExpression="Product_Cat_Name" HeaderText="Product Category">

                                            <ItemTemplate>
                                                <asp:Label ID="lblcar" runat="server" Width="80px" Text='<%# Bind("Product_Cat_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField SortExpression="Product_Brd_Name" HeaderText="Product Brand">

                                            <ItemTemplate>
                                                <asp:Label ID="lblbrd" runat="server" Width="80px" Text='<%# Bind("Product_Brd_Name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                       <asp:TemplateField HeaderText="Map Product Code">
                                    <ItemTemplate>
                                        <asp:Label ID="lblmap" runat="server" Text='<%# Bind("Map_Product_Code") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                        <asp:TemplateField HeaderText="subdivision name" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblsubdivision_name" Width="60px" runat="server" Text='<%# Bind("subdivision_name") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sample ERP Code" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSample_Erp_Code" Width="60px" runat="server" Text='<%# Bind("Sample_Erp_Code") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Sale ERP Code" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSale_Erp_Code" Width="60px" runat="server" Text='<%# Bind("Sale_Erp_Code") %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                </asp:GridView>
</asp:Panel>
                            </div>
                            <br />
                            <br />

                        </div>
                    </div>
                       <asp:Button ID="btnBack" runat="server" CssClass="backbutton" Text="Back" OnClick="btnBack_Click" />
                </div>
            </div>

            <br />
            <br />
        </div>
         <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js"></script>
    </form>
</body>
</html>
