<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.master" AutoEventWireup="true" CodeFile="Hospital_BusEntry.aspx.cs" Inherits="MasterFiles_ActivityReports_Hospital_BusEntry" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl1" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link type="text/css" rel="stylesheet" href="../../../css/style.css" />
    <link href="../../css/Font-Awesome-4.7.0/css/font-awesome.css" rel="stylesheet" />
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css"
        rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.12.2/css/bootstrap-select.min.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/1.10.16/css/jquery.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/buttons/1.5.1/css/buttons.dataTables.css" />
    <link rel="stylesheet" type="text/css" href="https://cdn.datatables.net/responsive/2.2.1/css/responsive.dataTables.css" />
    <style type="text/css">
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


        .mGrid {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
        }

            .mGrid td {
                padding: 2px;
                border: solid 1px Black;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                font-size: small;
                font-family: Calibri;
            }

            .mGrid th {
                padding: 4px 2px;
                color: white;
                background: #A6A6D2;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                border-bottom: solid 1px Black;
                font-weight: normal;
                font-size: small;
                font-family: Calibri;
            }

            .mGrid .pgr {
                background: #A6A6D2;
            }

                .mGrid .pgr table {
                    margin: 5px 0;
                }

                .mGrid .pgr td {
                    border-width: 0;
                    padding: 0 6px;
                    text-align: left;
                    border-left: solid 1px #666;
                    font-weight: bold;
                    color: White;
                    line-height: 12px;
                }

                .mGrid .pgr th {
                    background: #A6A6D2;
                }

                .mGrid .pgr a {
                    color: #666;
                    text-decoration: none;
                }

                    .mGrid .pgr a:hover {
                        color: #000;
                        text-decoration: none;
                    }

        .bootstrap-select.btn-group:not(.input-group-btn), .bootstrap-select.btn-group[class*="col-"] {
            z-index: 0;
        }

        .loading {
            display: none !important;
        }
    </style>
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="Server">
    <div id="Divid" runat="server">
    </div>
    <asp:ScriptManager ID="ScriptManager1" runat="server">
    </asp:ScriptManager>
    <asp:UpdatePanel ID="upSaleBifurcation" runat="server" UpdateMode="Conditional">
        <ContentTemplate>
            </br></br>
            <center>
                <table>
                    <tr>
                        <td align="center" style="color: #8A2EE6; font-family: Verdana; font-weight: bold; text-transform: capitalize; font-size: 14px; text-align: center;">
                            <asp:HiddenField ID="hdnChild" runat="server" />
                            <asp:Label ID="lblHead" runat="server" Text="Hospital Business - Entry" Font-Underline="True" Font-Bold="True"></asp:Label>
                                
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            &nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;
                            
                            
                            <%--<asp:Button ID="btnLogout" runat="server" Width="90px" Height="30px"  CssClass="savebutton" Text="Back" OnClick="btnLogout_Click" BackColor="blue" ForeColor="White" />--%>
                            <asp:Button ID="btnLogout" runat="server" Width="90px" Height="30px" Text="Back" CssClass="savebutton" OnClick="btnLogout_Click"/>
                        </td>
                    </tr>
                </table>
                <br />
            </center>
            <center>
                <table>
                    <tr>
                        <td align="left" class="stylespc">
                            <asp:HiddenField ID="hdnBasedOn" runat="server" />
                            <asp:Label ID="lblFieldForceName" runat="server" Text="FieldForce Name"></asp:Label>
                        </td>
                        <td>
                            <asp:DropDownList ID="ddlFieldForce" runat="server" Width="300px" CssClass="selectpicker" data-live-search="true">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr><td></br></td></tr>
                    <tr>
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblMonth" runat="server" Text="Month " SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:DropDownList ID="ddlMonth" runat="server" SkinID="ddlRequired" >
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
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblYear" runat="server" Text="Year " SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:DropDownList ID="ddlYear" runat="server" SkinID="ddlRequired">
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="4" align="center">
                            <asp:Button ID="btnGo" runat="server" Text="Go" Width="30px" Height="25px" CssClass="savebutton"
                                OnClick="btnGo_Click" />&nbsp;
                            <asp:Button ID="btnClear" CssClass="savebutton" runat="server" Width="60px" Height="25px"
                                Text="Clear" OnClick="btnClear_Click" />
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
                <div id="dvGridProduct" style="width: 100%;">
                    <table id="tblTerr" runat="server" visible="false">
                        <tr>
                            <td align="left" class="stylespc">
                                <asp:Label ID="lblTerr" runat="server" Text="Territory " SkinID="lblMand"></asp:Label>
                            </td>
                            <td align="left" class="stylespc">
                                <asp:DropDownList ID="ddlTerr" runat="server" SkinID="ddlRequired">
                                </asp:DropDownList>
                            </td>
                            <td align="left" class="stylespc">
                                <asp:Button ID="btnGoTerr" CssClass="savebutton" runat="server" Width="60px" Height="25px"
                                    Text="Go" OnClick="btnGoTerr_Click" />
                            </td>
                        </tr>
                    </table>
                    <div id="dvProduct" runat="server" style="width: 80%;" visible="false">
                        <br />
                        <br />
                        <asp:GridView ID="gvProductVal" runat="server" AutoGenerateColumns="false" GridLines="None" 
                            HorizontalAlign="Center" Width="100%" CssClass="mGrid1 table table-bordered tbSSBFS" AlternatingRowStyle-CssClass="alt"
                            RowStyle-HorizontalAlign="Center" ShowFooter="false" FooterStyle-HorizontalAlign="Center">
                            <HeaderStyle Font-Bold="False" ForeColor="White" HorizontalAlign="Center" />
                            <SelectedRowStyle BackColor="BurlyWood" />
                            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                            <Columns>
                                <asp:TemplateField>
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lblbtnEdit" runat="server" ToolTip="Expand/Collapse" OnClientClick="showLoader('Search1')"
                                            class='imgdiv<%# Eval("Hospital_Code") %>' OnClick="lblbtnEdit_Click"
                                            CommandName="Show" SkinID="lblMand"><i class="fa fa-plus"></i></asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="S.No">
                                    <ItemTemplate>
                                        <asp:Label ID="lblSNo" runat="server" Text='<%# ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                                <asp:TemplateField HeaderText="Hospital Name" ItemStyle-HorizontalAlign="Left">
                                    <ItemTemplate>
                                        <asp:Label ID="ddlHospital_Name" runat="server" Text='<%# Eval("Hospital_Name") %>' SkinID="ddlRequired"></asp:Label>
                                        <asp:Label ID="lblHospital_Code" runat="server" Text='<%# Eval("Hospital_Code") %>'
                                            Visible="false" SkinID="ddlRequired"></asp:Label>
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
                                                <%--<div id='div<%# Eval("ListedDrCode") %>' style="display: none; position: relative;
                                                    left: 15px; overflow: auto">--%>
                                                <asp:GridView ID="gvProduct" runat="server" AutoGenerateColumns="false" GridLines="None" Visible="false"
                                                    HorizontalAlign="Center" Width="98%" CssClass="mGrid1 gvChild table table-bordered tbSSBFS" AlternatingRowStyle-CssClass="alt"
                                                    RowStyle-HorizontalAlign="Center" ShowFooter="true" FooterStyle-HorizontalAlign="Center">
                                                    <HeaderStyle Font-Bold="False" />
                                                    <FooterStyle CssClass="footer" BorderStyle="None" BackColor="#666699" />
                                                    <SelectedRowStyle BackColor="BurlyWood" />
                                                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="Sl No" HeaderStyle-Width="10%" ItemStyle-Width="10%">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSlNo" runat="server" Text='<%# Container.DataItemIndex + 1 %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Product Name" HeaderStyle-Width="35%" ItemStyle-Width="40%"
                                                            HeaderStyle-HorizontalAlign="Center">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblProductName" runat="server" Text='<%# Eval("Product_Detail_Name") %>' />
                                                                <asp:HiddenField ID="hdnProductCode" runat="server" Value='<%# Eval("Product_Detail_Code") %>' />
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Pack" HeaderStyle-Width="19%" ItemStyle-Width="20%">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblprd_sale" runat="server" Text='<%#Eval("Product_Sale_Unit")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Rate">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblPrice" runat="server" Text='<%# Eval("Retailor_Price") %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="Qty" HeaderStyle-Width="19%" ItemStyle-Width="20%">
                                                            <ItemTemplate>
                                                                <asp:TextBox ID="txtQty" runat="server" Width="45px" MaxLength="5" onpaste="return false"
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
                                                 
                                                    </Columns>
                                                </asp:GridView>
                                                <%--</div>--%>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:TemplateField>
                            </Columns>
                        </asp:GridView>
                        <br />
                        <br />
                        <asp:Button ID="btnSave" CssClass="BUTTON" runat="server" Width="60px" CommandName="Save"
                            Height="25px" Text="Save" OnClick="btnSave_Click" />&nbsp;
                        <asp:Button ID="btnCancel" CssClass="BUTTON" runat="server" Width="60px" Height="25px"
                            Text="Clear" OnClick="btnCancel_Click" />
                    </div>
                </div>
            </center>
            <br />
            <br />
            <script type="text/javascript" src="https://code.jquery.com/jquery-3.3.1.min.js" integrity="sha256-FgpCb/KJQlLNfOu91ta32o/NMZxltwRo8QtmkMRdAu8=" crossorigin="anonymous"></script>
            <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.2/js/bootstrap.min.js"></script>
            <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.12.2/js/bootstrap-select.min.js"></script>
            <script type="text/javascript" src="http://malsup.github.io/jquery.blockUI.js"></script>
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
                    $('#<%=btnGo.ClientID%>').click(function () {
                        var st1 = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                        if (st1 == "---Select---") { alert("Select Field Force"); $('ddlFieldForce').focus(); return false; }
                        var st = $('#<%=ddlMonth.ClientID%> :selected').text();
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

                    $('#<%=btnGoTerr.ClientID%>').click(function () {
                        $('#dvGridProduct').block({
                            message: '<h1>Please Wait...</h1>',
                            css: {
                                border: '3px solid #a00',
                                padding: '10px',
                                fontWeight: 'bold'
                            }
                        });
                    });

                    $('#<%=btnSave.ClientID%>').click(function () {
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
                        var Multi = parseFloat(label) * parseFloat(label1);

                        GetChildControl(row, "txtValue").value = Multi;

                        if (!isNaN(Multi) && Multi.length != 0) {
                            sum += parseFloat(Multi);

                        }
                    }
                    else {

                        if (!isNaN(label2) && label2.length != 0) {
                            sum -= parseFloat(label2);
                        }
                        var Multi = parseFloat(label) * parseFloat(label1);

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
        </Triggers>
    </asp:UpdatePanel>
</asp:Content>


