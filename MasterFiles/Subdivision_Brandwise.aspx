<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Subdivision_Brandwise.aspx.cs" Inherits="MasterFiles_Subdivision_Brandwise" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Subdivision - Brandwise View</title>
    <%-- <link type="text/css" rel="stylesheet" href="../css/style.css" />--%>
    <script type="text/javascript">
        function PrintGridData() {

            var prtGrid = document.getElementById('<%=grdProduct.ClientID %>');

            prtGrid.border = 1;
            var prtwin = window.open('', 'PrintGridViewData', ''); //left = 0, top = 0, width = 800, height = 500, tollbar = 0, scrollbars = 1, status = 0, resizable = yes
            prtwin.document.write(prtGrid.outerHTML);
            prtwin.document.close();
            prtwin.focus();
            prtwin.print();
            prtwin.close();
        }

    </script>
    <script type="text/javascript" src="../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../JsFiles/jquery-1.10.1.js"></script>

    <script type="text/javascript">
        $(document).ready(function () {
            // $('input:text:first').focus();
            $('input:text').bind("keydown", function (e) {
                var n = $("input:text").length;
                if (e.which == 13) { //Enter key
                    e.preventDefault(); //to skip default behavior of the enter key
                    var curIndex = $('input:text').index(this);

                    if ($('input:text')[curIndex].value == '') {
                        $('input:text')[curIndex].focus();
                    }
                    else {
                        var nextIndex = $('input:text').index(this) + 1;

                        if (nextIndex < n) {
                            e.preventDefault();
                            $('input:text')[nextIndex].focus();
                        }
                        else {
                            $('input:text')[nextIndex - 1].blur();
                            $('#btnProduct').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });
            $('#btnProduct').click(function () {
                var Prod = $('#<%=ddlProduct.ClientID%> :selected').text();
                if (Prod == "---Select---") { alert("Select Sub Division Name."); $('#ddlProduct').focus(); return false; }
            });
        });
    </script>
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
<body>
    <form id="form1" runat="server">
        <div>
            <ucl:Menu ID="menu1" runat="server" />

            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">

                    <div class="col-lg-12">
                        <h2 class="text-center">Subdivision - Brandwise View</h2>
                        <div class="designation-reactivation-table-area clearfix">
                            <div class="display-name-heading text-center clearfix">
                                <div class="d-inline-block division-name">
                                    <asp:Label ID="lblProduct" runat="server" Text="Sub Division Name"></asp:Label>
                                </div>
                                <div class="d-inline-block align-middle">
                                    <div class="single-des-option">
                                        <asp:DropDownList ID="ddlProduct" CssClass="custom-select2 nice-select" runat="server"></asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <br />
                            <div style="text-align: center">
                                <asp:Button ID="btnProduct" runat="server" Text="Go" CssClass="savebutton"
                                    OnClick="btnProduct_Click" />
                            </div>
                            <br />

                            <div class="row ">
                                <div class="col-lg-12">

                                    <asp:Panel ID="pnlprint" runat="server" CssClass="panelmarright" Visible="false">                                   
                                        <asp:LinkButton ID="lnkPrint" ToolTip="Print" runat="server" OnClientClick="PrintGridData()">
                                            <asp:Image ID="Image3" runat="server" ImageUrl="../../assets/images/Printer.png" ToolTip="Print" Width="30px" Style="border-width: 0px;" />
                                        </asp:LinkButton>                 
                                    </asp:Panel>

                                </div>
                            </div>

                            <div class="display-table clearfix" align="center">
                                <div class="table-responsive overflow-x-none" align="center">

                                    <asp:GridView ID="grdProduct" runat="server" Width="100%" HorizontalAlign="Center"
                                        AutoGenerateColumns="false" OnRowDataBound="grdproduct_RowDataBound" EmptyDataText="No Records Found"
                                        GridLines="None" CssClass="table">

                                        <Columns>
                                            <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# (grdProduct.PageIndex * grdProduct.PageSize) + ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Brand Name" SortExpression="Product_Detail_Code">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProBraName" runat="server" Text='<%#Bind("Product_Brd_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Product Name" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblProName" runat="server" Text='<%# Bind("Product_Detail_Name") %>'></asp:Label>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </asp:TemplateField>

                                        </Columns>
                                        <EmptyDataRowStyle CssClass="no-result-area" HorizontalAlign="Center" VerticalAlign="Middle" />
                                    </asp:GridView>

                                </div>
                            </div>
                        </div>
                    </div>                   
                </div>

            </div>
            <br />
            <br />

            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../Images/loader.gif" alt="" />
            </div>
        </div>
        <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js"></script>
    </form>
</body>
</html>
