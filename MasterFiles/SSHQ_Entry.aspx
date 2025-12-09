<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="SSHQ_Entry.aspx.cs" Inherits="MasterFiles_SSHQ_Entry" EnableEventValidation="false" EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>--%>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.10.16/css/dataTables.bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <style>
        .tbSSBFS {
            background: white;
        }

            .tbSSBFS thead {
                background: #666699;
                color: white;
            }

        table tr td {
            padding: 5px;
        }
     
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div id="Divid" runat="server">
    </div>
    <div class="container home-section-main-body position-relative clearfix">
        <div class="row justify-content-center">
            <div class="col-lg-10">
                <asp:ScriptManager ID="ScriptManager1" runat="server">
                </asp:ScriptManager>
                <asp:UpdatePanel ID="upSaleBifurcation" runat="server">
                    <ContentTemplate>
                        <center>
                            <table>
                                <tr>
                                    <td align="center" style="color: #8A2EE6; font-family: Verdana; font-weight: bold; text-transform: capitalize; font-size: 14px; text-align: center;">
                                        <asp:Label ID="lblHead" runat="server" Text=" SS-HQ Entry" Font-Underline="True" Font-Bold="True"></asp:Label>
                                    </td>
                                </tr>
                            </table>
                            <br />
                        </center>
                        <center>
                            <table>
                                <tr>
                                    <td align="left" class="single-des clearfix">
                                        <asp:Label ID="lblMonth" runat="server" Text="Month " CssClass="label" SkinID="lblMand"></asp:Label>
                                    </td>
                                    <td align="left" class="single-des clearfix">
                                        <asp:DropDownList ID="ddlMonth" runat="server" SkinID="ddlRequired" CssClass="nice-select">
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
                                    </td>
                                </tr>
                                <tr>
                                    <td align="left" class="single-des clearfix">
                                        <asp:Label ID="lblYear" runat="server" Text="Year " CssClass="label" SkinID="lblMand"></asp:Label>
                                    </td>
                                    <td align="left" class="single-des clearfix">
                                        <asp:DropDownList ID="ddlYear" runat="server" SkinID="ddlRequired" CssClass="nice-select">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                                <tr>
                                    <td colspan="4" align="center">
                                        <asp:Button ID="btnGo" runat="server" Text="Go" CssClass="savebutton"
                                            OnClick="btnGo_Click" />&nbsp;
                    <asp:Button ID="btnClear" runat="server" Text="Clear" OnClick="btnClear_Click" CssClass="savebutton" />
                                    </td>
                                </tr>
                                <tr>
                                    <td>
                                        <br />
                                    </td>
                                </tr>
                            </table>
                        </center>
                        <center>
                            <div id="dvSSBFS" runat="server" visible="false" align="right">
                                <table>
                                    <tr>
                                        <td>
                                            <asp:Label ID="lblTHQSales" runat="server" Font-Bold="true" Font-Size="14px" Text="HQ-Sales" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txtTHQSales" runat="server" Font-Bold="true" Font-Size="Large" ClientIDMode="Static"
                                                CssClass="dtxt" BorderColor="#666699" Width="100px" Enabled="false"
                                                BackColor="White" Text="0" ForeColor="Red" />
                                        </td>

                                        <td>
                                            <asp:Label ID="lblGTotal" runat="server" Font-Bold="true" Font-Size="14px" Text="Total Value:" />
                                        </td>
                                        <td>
                                            <asp:TextBox ID="txttGTotal" runat="server" Font-Bold="true" Font-Size="Large" ClientIDMode="Static"
                                                CssClass="dtxt" BorderColor="#666699" Width="100px" Enabled="false"
                                                BackColor="White" Text="0" ForeColor="Red" />
                                        </td>
                                    </tr>
                                </table>
                                <asp:GridView ID="gvProduct" runat="server" OnDataBound="gvProduct_DataBound"
                                    AutoGenerateColumns="false" CssClass="table table-striped table-bordered table-hover tbSSBFS"
                                    ShowFooter="true" EmptyDataText="No Records Found" CellSpacing="0">
                                    <Columns>
                                        <asp:TemplateField HeaderText="Sl No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSlNo" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Product Name">
                                            <ItemTemplate>
                                                <asp:Label ID="lblProductName"  width="350px" runat="server" Text='<%# Eval("Product_Detail_Name") %>' />
                                                <asp:HiddenField ID="hdnProductCode" runat="server" Value='<%# Eval("Product_Detail_Code") %>' />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Pack">
                                            <ItemTemplate>
                                                <asp:Label ID="lblprd_sale" runat="server" Text='<%#Eval("Product_Sale_Unit")%>'></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="PTS">
                                            <ItemTemplate>
                                                <asp:Label runat="server" CssClass="lblMRP_Price" ID="lblMRP_Price" Text='<%# Eval("MRP_Price") %>' Visible="false" />
                                                <asp:Label runat="server" CssClass="lblRetailor_Price" ID="lblRetailor_Price" Text='<%# Eval("Retailor_Price") %>' Visible="false" />
                                                <asp:Label runat="server" CssClass="lblDistributor_Price" ID="lblDistributor_Price" Text='<%# Eval("Distributor_Price") %>' />
                                                <asp:Label runat="server" CssClass="lblNSR_Price" ID="lblNSR_Price" Text='<%# Eval("NSR_Price") %>' Visible="false" />
                                                <asp:Label runat="server" CssClass="lblTarget_Price" ID="lblTarget_Price" Text='<%# Eval("Target_Price") %>' Visible="false" />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="HQ-Sales(Units)" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtHQSales" runat="server" Width="150px" onpaste="return false"
                                                    CssClass="form-control txtHQSales" onkeyup="FetchData(this)"
                                                    BackColor="#E3FDF8" onkeypress="return IsNumeric(event);" ondrop="return false;"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>

                                        <asp:TemplateField HeaderText="Total-Value" ItemStyle-HorizontalAlign="Center">
                                            <ItemTemplate>
                                                <asp:TextBox ID="txtTotalSales" runat="server" Width="150px" onpaste="return false"
                                                    CssClass="form-control total" 
                                                    BackColor="#E3FDF8" onkeypress="return IsNumeric(event);" ondrop="return false;"></asp:TextBox>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                    </Columns>
                                </asp:GridView>
                         

                                <br />
                                <div align="center">
                                    <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="savebutton"
                                                OnClick="btnSave_Click" />
                                </div>
                            </div>
                        </center>
                    </ContentTemplate>
                    <Triggers>
                        <asp:PostBackTrigger ControlID="btnGo" />
                        <asp:PostBackTrigger ControlID="btnSave" />
                    </Triggers>
                </asp:UpdatePanel>
            </div>
        </div>
    </div>
    <script type="text/javascript" src="https://code.jquery.com/jquery-1.12.4.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/dataTables.bootstrap.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.2/js/bootstrap.min.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/js/bootstrap-select.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $('.tbSSBFS').DataTable({
                "paging": false,
                "ordering": false,
                "paging": false,
                "searching": false,
                "info": false,
                "scrollX": true,
                "scrollY": "400px",
                "scrollCollapse": true
            });

            $('#<%=btnGo.ClientID%>').click(function () {
                var st = $('#<%=ddlMonth.ClientID%> :selected').text();
                if (st == "--Select--") { alert("Select Month"); $('ddlMonth').focus(); return false; }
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
            var txtHQSales = GetChildControl(row, "txtHQSales").value;
            var txtTotalSales = GetChildControl(row, "txtTotalSales").value;

            var Current_Price = GetChildControl(row, "lblMRP_Price") != undefined ? GetChildControl(row, "lblMRP_Price").innerHTML :
                GetChildControl(row, "lblRetailor_Price") != undefined?GetChildControl(row, "lblRetailor_Price").innerHTML:
                GetChildControl(row, "lblDistributor_Price") != undefined?GetChildControl(row, "lblDistributor_Price").innerHTML:
                GetChildControl(row, "lblNSR_Price") != undefined?GetChildControl(row, "lblNSR_Price").innerHTML:
                GetChildControl(row, "lblTarget_Price") != undefined?GetChildControl(row, "lblTarget_Price").innerHTML:""
                ;

            if (txtTotalSales == "") {
                var Multi = (parseInt(txtHQSales) || 0);

                GetChildControl(row, "txtTotalSales").value = Multi * Current_Price;
                $("#" + GetChildControl(row, "txtTotalSales").id).val(Multi * Current_Price);
                if (!isNaN(Multi) && Multi.length != 0) {
                    sum += parseInt(Multi);
                }
            }
            else {

                if (!isNaN(txtTotalSales) && txtTotalSales.length != 0) {
                    sum -= parseInt(txtTotalSales);
                }
                var Multi = (parseInt(txtHQSales) || 0);

                GetChildControl(row, "txtTotalSales").value = Multi * Current_Price;
                $("#" + GetChildControl(row, "txtTotalSales").id).val(Multi * Current_Price);
                if (!isNaN(Multi) && Multi.length != 0) {
                    sum += parseInt(Multi);
                }
            }

            var col1;
            var val1;
            var totalcol1 = 0;
            var grid = document.getElementById('<%=gvProduct.ClientID %>');

            for (i = 0; i < grid.rows.length; i++) {
                val1 = grid.rows[i].cells[3];
                col1 = grid.rows[i].cells[4];

                for (j = 0; j < col1.childNodes.length; j++) {
                    if (col1.childNodes[j].type == "text") {
                        if (!isNaN(col1.childNodes[j].value) && col1.childNodes[j].value != "") {
                            totalcol1 += parseFloat(col1.childNodes[j].value).toFixed(2) * parseFloat(val1.innerText).toFixed(2)
                        }
                    }
                }
            }
            document.getElementById('<%= txtTHQSales.ClientID %>').value = totalcol1.toString();

            var col2;
            var val2;
            var totalcol2 = 0;
            var grid = document.getElementById('<%=gvProduct.ClientID %>');

            for (i = 0; i < grid.rows.length; i++) {
                val2 = grid.rows[i].cells[3];
                col2 = grid.rows[i].cells[5];

                for (j = 0; j < col2.childNodes.length; j++) {
                    if (col2.childNodes[j].type == "text") {
                        if (!isNaN(col2.childNodes[j].value) && col2.childNodes[j].value != "") {
                            //totalcol2 += parseFloat(col2.childNodes[j].value).toFixed(2) * parseFloat(val2.innerText).toFixed(2)
                            totalcol2 += parseFloat(col2.childNodes[j].value).toFixed(2) * parseFloat(1).toFixed(2)
                        }
                    }
                }
            }


            document.getElementById('<%= txttGTotal.ClientID %>').value = totalcol2.toString();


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

    </script>
</asp:Content>

