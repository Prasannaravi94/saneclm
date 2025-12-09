<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true"
    EnableEventValidation="false" CodeFile="DoctorProductBusinessEntry.aspx.cs" Inherits="DoctorBusinessEntry" EnableViewState="true" %>


<%@ Register Src="~/UserControl/MenuUserControl_TP.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <%--<link type="text/css" rel="stylesheet" href="../../../css/style.css" />--%>
    <link href="../../css/Font-Awesome-4.7.0/css/font-awesome.css" rel="stylesheet" />
    <link href="//maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css"
        rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.12.2/css/bootstrap-select.min.css" />
    <link rel="stylesheet" type="text/css" href="//cdn.datatables.net/1.10.16/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="//cdn.datatables.net/buttons/1.5.1/css/buttons.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="//cdn.datatables.net/responsive/2.2.1/css/responsive.dataTables.css" />
    <link type="text/css" rel="stylesheet" href="//cdn.jsdelivr.net/npm/bootstrap-select@1.13.10/dist/css/bootstrap-select.min.css" />
    <link href="//fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap" rel="stylesheet" />
    <link rel="stylesheet" href="../../assets/css/font-awesome.min.css" />
    <link rel="stylesheet" href="../../assets/css/nice-select.css" />
    <link rel="stylesheet" href="../../assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="../../assets/css/style.css" />
    <link rel="stylesheet" href="../../assets/css/responsive.css" />
    <link rel="stylesheet" href="../../assets/css/responsive.css" />
    <style type="text/css">
        .divgrid {
            height: 315px;
            width: 700px;
        }

            .divgrid table {
                width: 350px;
            }

                .divgrid table th {
                    background-color: #666699;
                    color: #fff;
                }

        .dtxt {
            border: 1px solid #ffffFF;
            border-radius: 4px;
            margin: 2px;
            width: 70px;
            text-align: center;
            background-image: url('css/download%20(2).png');
            background-position: 88px;
            background-repeat: no-repeat;
            text-indent: 0.01px; /*In Firefox*/
        }

        .dd {
            border: 1px solid #1E90FF;
            border-radius: 4px;
            margin: 2px;
            width: 70px;
            background-image: url('css/download%20(2).png');
            background-position: 88px;
            background-repeat: no-repeat;
            text-indent: 0.01px; /*In Firefox*/
        }

        .tbListedDr {
            width: 100%;
            background-color: white;
        }

        /*.tbListedDr th span {
                color: white !important;
            }*/

        body {
            font-size: 62.5%;
            background: none !important;
            background-color: #fafdff !important;
        }

        .bodycolor {
            background: none !important;
            background-color: #fafdff !important;
        }

        .chklabel {
            color: #636d73;
            font-size: 12px;
            font-weight: 401;
            text-transform: uppercase;
            text-align: center;
            padding-left: 10px;
        }

        .textbox {
            border-radius: 8px !important;
            border: 1px solid #d1e2ea !important;
            background-color: #f4f8fa !important;
            color: #90a1ac !important;
            font-size: 14px !important;
            padding-right: 10px !important;
            height: 30px !important;
            text-align: right !important;
        }

        .tbRCPAth {
            background-color: #f1f5f8;
            height: 50px;
            width: 20%;
            text-align: center;
        }

        .display-table .table th:first-child {
            border-radius: 0px 0 0 0px !important;
            background-color: #f1f5f8 !important;
            color: #636d73 !important;
            font-size: 12px !important;
            font-weight: 401 !important;
            border-left: 0px solid #F1F5F8 !important;
        }

        .display-table .table th {
            font-size: 12px !important;
            font-weight: 401 !important;
        }

        .display-table .table tr:nth-child(2) td:first-child {
            background-color: #fff !important;
            color: #ffffff !important;
            border: 1px solid #dee2e6 !important;
        }

        .display-table .table tr td:first-child {
            background-color: #fff !important;
            border: 1px solid #dee2e6 !important;
        }

        .display-table .table td {
            border: 1px solid #DCE2E8 !important;
        }

        .display-table .table tr:nth-child(2) td:first-child {
            color: #636d73 !important;
        }

        .rptCellBorder {
            border: 1px solid;
            border-color: #999999;
        }

        .remove {
            text-decoration: none;
        }

        .mGrid1 {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
            margin-right: 18px;
        }

            .mGrid1 td {
                padding: 2px;
                border: solid 1px Black;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                font-size: small;
                font-family: Calibri;
            }

            .mGrid1 th {
                padding: 4px 2px;
                color: white;
                background: #666699;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                border-bottom: solid 1px Black;
                font-weight: normal;
                font-size: small;
                font-family: Calibri;
            }


        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }

        .footer td {
            border: none;
        }

        .footer th {
            border: none;
        }

        .tbListedDr {
            width: 100%;
            background-color: white;
        }
    </style>
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
   <%-- <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>--%>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div id="Divid" runat="server">
    </div>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="upSaleBifurcation" runat="server" UpdateMode="Conditional">
           
        <ContentTemplate>
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <center>
                            <table>
                                <tr>
                                    <td align="center" style="color: #8A2EE6; font-family: Verdana; font-weight: bold; text-transform: capitalize; font-size: 14px; text-align: center;">
                                        <asp:HiddenField ID="hdnChild" runat="server" />
                                        <asp:Label ID="lblHead" runat="server" Text="Doctor Business - Entry" Font-Underline="True"
                                            Font-Bold="True"></asp:Label>
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                    &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                         <asp:Button ID="btnLogout" runat="server" Width="90px" Height="30px" Visible="false" CssClass="roundCorner" Text="Logout" OnClick="btnLogout_Click" BackColor="Red" ForeColor="White" />
                                    </td>
                                </tr>
                            </table>
                            <br />
                        </center>

                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">
                                <asp:HiddenField ID="hdnBasedOn" runat="server" />
                                <asp:Label ID="lblFieldForceName" runat="server" CssClass="label" Text="FieldForce Name"></asp:Label>
                                <asp:DropDownList ID="ddlFieldForce" runat="server" Width="300px" class="custom-select2 nice-select" >
                                </asp:DropDownList>
                            </div>

                            <div class="single-des clearfix">
                                <asp:Label ID="lblMonth" runat="server" Text="Month " CssClass="label"></asp:Label>

                                <asp:DropDownList ID="ddlMonth" runat="server" >
                                    <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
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

                            <div class="single-des clearfix">
                                <asp:Label ID="lblYear" runat="server" Text="Year " CssClass="label" ></asp:Label>
                                <asp:DropDownList ID="ddlYear" runat="server" >
                                </asp:DropDownList>
                            </div>

                            <div class="w-100 designation-submit-button text-center clearfix">
                                <asp:Button ID="btnGo" runat="server" Text="Go" CssClass="savebutton"
                                    OnClick="btnGo_Click" />&nbsp;
                            <asp:Button ID="btnClear" CssClass="savebutton" runat="server"
                                Text="Clear" OnClick="btnClear_Click" />
                            </div>
                            <center><asp:Label runat="server" ID="iddiv" Text="" Visible="false" Font-Bold="true" Font-Size="20px" ForeColor="Red"></asp:Label></center>
                        </div>

                        <br />
                    </div>
                    <div class="col-lg-12">
                        <center>
                            <div id="dvGridProduct" style="width: 100%;">
                                <table id="tblTerr" runat="server" visible="false">
                                    <tr>
                                        <td align="left" class="stylespc">
                                            <asp:Label ID="lblTerr" runat="server" CssClass="label" Text="Territory "></asp:Label>
                                        </td>
                                        <td align="left" class="stylespc">
                                            <asp:DropDownList ID="ddlTerr" runat="server" SkinID="ddlRequired">
                                            </asp:DropDownList>
                                        </td>
                                        <td align="left" class="stylespc">
                                            <asp:Button ID="btnGoTerr" CssClass="savebutton" runat="server"
                                                Text="Go" OnClick="btnGoTerr_Click" />
                                        </td>
                                    </tr>
                                </table>


                                <div id="dvProduct" runat="server" style="width: 80%;" visible="false">
                                    <br />
                                    <br />
                                    <div class="table-responsive" style="scrollbar-width: thin; overflow: inherit">
                                        <asp:GridView ID="gvProductVal" runat="server" AutoGenerateColumns="false" GridLines="None"
                                            HorizontalAlign="Center" Width="100%" AlternatingRowStyle-CssClass="alt" CssClass="mGrid1 table table-bordered tbSSBFS" 
                                            RowStyle-HorizontalAlign="Center" ShowFooter="false" FooterStyle-HorizontalAlign="Center">
                                            <HeaderStyle Font-Bold="False" ForeColor="White" HorizontalAlign="Center" />
                                            <SelectedRowStyle BackColor="BurlyWood" />
                                            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                            <Columns>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <asp:LinkButton ID="lblbtnEdit" runat="server" ToolTip="Expand/Collapse" OnClientClick="showLoader('Search1')"
                                                            class='imgdiv<%# Eval("ListedDrCode") %>' OnClick="lblbtnEdit_Click"
                                                            CommandName="Show" SkinID="lblMand"><i class="fa fa-plus"></i></asp:LinkButton>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="S.No">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%# ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Listed Doctor Name" ItemStyle-HorizontalAlign="Left">
                                                    <ItemTemplate>
                                                        <asp:Label ID="ddlListedDr" runat="server" Text='<%# Eval("ListedDr_Name") %>' SkinID="ddlRequired"></asp:Label>
                                                        <asp:Label ID="lblListedDrCode" runat="server" Text='<%# Eval("ListedDrCode") %>'
                                                            Visible="false" SkinID="ddlRequired"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Specialty" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSpecName" ForeColor="Black" runat="server" Text='<%# Eval("Doc_Spec_ShortName") %>'
                                                            SkinID="lblMand"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Category" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblCatName" ForeColor="Black" runat="server" Text='<%# Eval("Doc_Cat_ShortName") %>'
                                                            SkinID="lblMand"></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Sub Area" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblTrName" ForeColor="Black" runat="server" Text='<%# Eval("territory_Name") %>'
                                                            SkinID="lblMand"></asp:Label>
                                                        <asp:HiddenField ID="hdnTrCode" runat="server" Value='<%# Eval("Territory_Code") %>' />
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Value" ItemStyle-HorizontalAlign="Center">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDrValue" ForeColor="Black" runat="server" Text='<%# Eval("Value") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField>
                                                    <ItemTemplate>
                                                        <tr>
                                                            <td colspan="100%">
                                                                <asp:GridView ID="gvProduct" runat="server" AutoGenerateColumns="false" GridLines="None" Visible="false"
                                                                    HorizontalAlign="Center" Width="98%" CssClass="table" AlternatingRowStyle-CssClass="alt"
                                                                    RowStyle-HorizontalAlign="Center" ShowFooter="true" FooterStyle-HorizontalAlign="Center">
                                                                    <HeaderStyle Font-Bold="False" />
                                                                    <FooterStyle CssClass="footer" BorderStyle="None" BackColor="#333" />
                                                                    <SelectedRowStyle BackColor="BurlyWood" />
                                                                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                                                    <Columns>
                                                                        <asp:TemplateField HeaderText="Sl No" HeaderStyle-Width="10%" ItemStyle-Width="10%">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblSlNo" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Product Name" HeaderStyle-Width="30%" ItemStyle-Width="30%"
                                                                            HeaderStyle-HorizontalAlign="Center">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblProductName" runat="server" Text='<%# Eval("Product_Detail_Name") %>' />
                                                                                <asp:HiddenField ID="hdnProductCode" runat="server" Value='<%# Eval("Product_Detail_Code") %>' />
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Pack" HeaderStyle-Width="19%" ItemStyle-Width="20%">
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblprd_sale" runat="server" Text='<%# Eval("Product_Sale_Unit")%>'></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Potential Qty" HeaderStyle-Width="15%" ItemStyle-Width="15%" Visible="false">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtPotentialQty" runat="server" MaxLength="5" onpaste="return false"
                                                                                    CssClass="dd form-control" rel="<%# Container.DataItemIndex  %>"
                                                                                    BackColor="#E3FDF8" onkeypress="return IsNumeric(event);" ondrop="return false;"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Business Qty" HeaderStyle-Width="15%" ItemStyle-Width="15%">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtQty" runat="server" MaxLength="5" onpaste="return false"
                                                                                    CssClass="dd form-control" onkeyup="FetchData(this)" rel="<%# Container.DataItemIndex  %>"
                                                                                    BackColor="#E3FDF8" onkeypress="return IsNumeric(event);" ondrop="return false;"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField HeaderText="Value" HeaderStyle-Width="23%" ItemStyle-Width="20%">
                                                                            <ItemTemplate>
                                                                                <asp:TextBox ID="txtValue" runat="server" CssClass="dtxt form-control" onkeyup="FetchData(this)"
                                                                                    rel="<%# Container.DataItemIndex %>"></asp:TextBox>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                        <asp:TemplateField>
                                                                            <ItemTemplate>
                                                                                <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("Retailor_Price") %>' ForeColor="White"></asp:Label>
                                                                            </ItemTemplate>
                                                                        </asp:TemplateField>
                                                                    </Columns>
                                                                </asp:GridView>
                                                                <%--</div>--%>
                                                            </td>
                                                        </tr>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            </Columns>
                                        </asp:GridView>
                                    </div>
                                    <br />
                                    <div class="w-100 designation-submit-button text-center clearfix">
                                        <asp:Button ID="btnSave" CssClass="savebutton" runat="server" CommandName="Save"
                                            Text="Save" OnClick="btnSave_Click" />&nbsp;
                        <asp:Button ID="btnCancel" CssClass="savebutton" runat="server"
                            Text="Clear" OnClick="btnCancel_Click" />&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                                        <asp:Button ID="btnFinal" CssClass="savebutton" runat="server" CommandName="Save"
                                            Text="Final Submit" OnClick="btnFinal_Click" Visible="false" />
                                    </div>
                                </div>
                            </div>
                        </center>
                    </div>
                </div>

                <br />
                <br />
                <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
                <script type="text/javascript" src="//code.jquery.com/jquery-3.3.1.min.js" ></script>
                <script type="text/javascript" src="//maxcdn.bootstrapcdn.com/bootstrap/3.3.2/js/bootstrap.min.js"></script>
                <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.12.2/js/bootstrap-select.min.js"></script>
                <script type="text/javascript" src="//malsup.github.io/jquery.blockUI.js"></script>
                <script src="//cdn.datatables.net/1.10.16/js/jquery.dataTables.min.js"></script>
                <script src="//cdn.datatables.net/1.10.16/js/dataTables.bootstrap4.min.js"></script>
                <script src="//cdn.datatables.net/buttons/1.5.1/js/dataTables.buttons.js"></script>
                <script src="//cdn.datatables.net/responsive/2.2.1/js/dataTables.responsive.js"></script>
                <script src="//cdn.datatables.net/buttons/1.5.1/js/buttons.flash.min.js"></script>
                <script src="//cdnjs.cloudflare.com/ajax/libs/jszip/3.1.3/jszip.min.js"></script>
                <script src="//cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/pdfmake.min.js"></script>
                <script src="//cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.32/vfs_fonts.js"></script>
                <script src="//cdn.datatables.net/buttons/1.5.1/js/buttons.html5.min.js"></script>
                <script src="//cdn.datatables.net/buttons/1.5.1/js/buttons.print.min.js"></script>
                <script type="text/javascript">
                    function showLoader(loaderType) {
                        if (loaderType == "Search1") {
                            $('#dvGridProduct').block({
                                message: '<h1>Please Wait...</h1>',
                                css: {
                                    border: '3px solid #a00',
                                    padding: '10px',
                                    fontWeight: 'bold'
                                }
                            });
                        }
                    }
                    $(document).ready(function () {
                        $('.tbSSBFS').DataTable({
                            dom: 'Bfrtip',
                            paging: false,
                            searching: false,
                            ordering: false,
                            processing: true,
                            info: false,
                            buttons: []
                        });

                        $('.selectpicker').selectpicker();
                        $('#btnGo').click(function () {
                            var st1 = $('#ddlFieldForce :selected').text();
                            if (st1 == "---Select---") { alert("Select Field Force"); $('ddlFieldForce').focus(); return false; }
                            var st = $('#ddlMonth :selected').text();
                            if (st == "--Select--") { alert("Select Month"); $('ddlMonth').focus(); return false; }
                            $('#dvGridProduct').block({
                                message: '<h1>Please Wait...</h1>',
                                css: {
                                    border: '3px solid #a00',
                                    padding: '10px',
                                    fontWeight: 'bold'
                                }
                            });
                        });

                        $('#btnGoTerr').click(function () {
                            $('#dvGridProduct').block({
                                message: '<h1>Please Wait...</h1>',
                                css: {
                                    border: '3px solid #a00',
                                    padding: '10px',
                                    fontWeight: 'bold'
                                }
                            });
                        });

                        $('#btnSave').click(function () {
                            $('body').block({
                                message: '<h1>Please Wait...</h1>',
                                css: {
                                    border: '3px solid #a00',
                                    padding: '10px',
                                    fontWeight: 'bold'
                                }
                            });
                        });

                        $('#btnFinal').click(function () {
                            $('body').block({
                                message: '<h1>Please Wait...</h1>',
                                css: {
                                    border: '3px solid #a00',
                                    padding: '10px',
                                    fontWeight: 'bold'
                                }
                            });
                        });

                        
                    });

                    var specialKeys = new Array();
                    specialKeys.push(8); //Backspace
                    specialKeys.push(9); //Tab
                    function IsNumeric(e) {
                        var keyCode = e.which ? e.which : e.keyCode
                        var ret = ((keyCode >= 48 && keyCode <= 57) || specialKeys.indexOf(keyCode) != -1);
                        return ret;
                    }
                    var sum = 0;
                    function FetchData(button) {
                        var cell = button.parentNode;
                        var row = button.parentNode.parentNode;
                        var Roow = cell.getAttribute("rel");
                        var Roow1 = button.getAttribute("rel");
                        var label = GetChildControl(row, "lblPrice").innerHTML;
                        var label1 = GetChildControl(row, "txtQty").value;
                        var label2 = GetChildControl(row, "txtValue").value;

                        if (label2 == "") {
                            var Multi = Math.round((parseFloat(label) * parseFloat(label1))*100)/100;

                            GetChildControl(row, "txtValue").value = Multi;

                            if (!isNaN(Multi) && Multi.length != 0) {
                                sum += parseFloat(Multi);

                            }
                        }
                        else {

                            if (!isNaN(label2) && label2.length != 0) {
                                sum -= parseFloat(label2);
                            }
                            var Multi = Math.round((parseFloat(label) * parseFloat(label1)) * 100) / 100;

                            GetChildControl(row, "txtValue").value = Multi;
                            if (!isNaN(Multi) && Multi.length != 0) {
                                sum += parseFloat(Multi);
                            }
                        }
                        return false;
                    };

                    function GetChildControl(element, id) {
                        var child_elements = element.getElementsByTagName("*");
                        for (var i = 0; i < child_elements.length; i++) {
                            if (child_elements[i].id.indexOf(id) != -1) {
                                return child_elements[i];
                            }
                        }
                    };
                    function divexpandcollapse(divname) {
                        //var btn = document.getElementsByClassName(divname);
                        var div = document.getElementById(divname);
                        var img = document.getElementsByClassName('img' + divname);

                        if (div.style.display == "none") {
                            div.style.display = "inline";
                            img.src = "../../Images/minus.png";
                        } else {
                            div.style.display = "none";
                            img.src = "../../Images/plus.png";
                        }
                    }
                </script>
        </ContentTemplate>
        <Triggers>
            <asp:PostBackTrigger ControlID="btnGo" />
            <asp:PostBackTrigger ControlID="btnClear" />
            <asp:PostBackTrigger ControlID="ddlTerr" />
            <asp:PostBackTrigger ControlID="btnGoTerr" />
            <asp:PostBackTrigger ControlID="btnSave" />
            <asp:PostBackTrigger ControlID="btnCancel" />
            <asp:PostBackTrigger ControlID="btnFinal" />
        </Triggers>

    </asp:UpdatePanel>

</asp:Content>
