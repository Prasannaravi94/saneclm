<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SecSalesUpload.aspx.cs" Inherits="MasterFiles_MR_SecSales_SecSalesUpload" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Stockist Entry Upload Attachment</title>
    <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />
    <link href="../../../JScript/DateJs/AlertCSS.css" rel="stylesheet" type="text/css" />
    <script src="../../../JScript/DateJs/ValidationAlertJs.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../../JScript/DateJs/AlertJSBox.js"></script>
    <link href="../../../JScript/BootStrap/dist/css/bootstrap.css" rel="stylesheet" type="text/css" />
    <script type="text/javascript">
        function confirm_Submit() {
            if (confirm('Do you want to Submit?')) {
                return true;
            }
            else {
                return false;
            }
        }
    </script>
    <link href="../../../css/jquery-confirm.min.css" rel="stylesheet" />
    <link href="../../../JScript/Service_CRM/Crm_Dr_Css_Ob/SecondaryCSS.css" rel="stylesheet" type="text/css" />
    <style type="text/css">
        #grdStock tr td:nth-child(5) {
            display: flex;
        }
  
    </style>
       <style type="text/css">
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: black;
            z-index: 99;
            opacity: 0.8;
            filter: alpha(opacity=80);
            -moz-opacity: 0.8;
            min-height: 100%;
            width: 100%;
        }

        .loading {
            font-family: Arial;
            font-size: 10pt;
            border: 5px solid #67CFF5;
            width: 200px;
            height: 100px;
            display: none;
            position: fixed;
            background-color: White;
            z-index: 999;
        }

        .gridview1 {
            background-color: #336699;
            border-style: none;
            padding: 2px;
            margin: 2% auto;
        }

            .gridview1 a {
                
                border-style: none;
                border-radius: 50%;
                background-color: #444;
                padding: 5px 7px 5px 7px;
                color: #fff;
                text-decoration: none;
                -o-box-shadow: 1px 1px 1px #111;
                -moz-box-shadow: 1px 1px 1px #111;
                -webkit-box-shadow: 1px 1px 1px #111;
                box-shadow: 1px 1px 1px #111;
            }

                .gridview1 a:hover {
                    background-color: #1e8d12;
                    color: #fff;
                }

            .gridview1 td {
                border-style: none;
            }

            .gridview1 span {
                background-color: #ae2676;
                color: #fff;
                -o-box-shadow: 1px 1px 1px #111;
                -moz-box-shadow: 1px 1px 1px #111;
                -webkit-box-shadow: 1px 1px 1px #111;
                box-shadow: 1px 1px 1px #111;
                border-radius: 50%;
                padding: 5px 7px 5px 7px;
            }

        .mGridImg {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
        }

            .mGridImg td {
                padding: 2px;
                border-color: #c1b6b6;
                border-width:1px !important;
                font-size: small;
                font-family: Calibri;
            }

            .mGridImg th {
                padding: 4px 2px;
                color: white;
                background: #336699;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                border-bottom: solid 1px Black;
                font-weight: normal;
                font-size: small;
                font-family: Calibri;
            }

            .mGridImg .pgr {
                background: #336699;
            }

                .mGridImg .pgr table {
                    margin: 5px 0;
                }

                .mGridImg .pgr td {
                    /*border-width: 1px;*/
                    text-align: left;
                    padding: 0 6px;
                    border: 1px solid  #666;
                    font-weight: bold;
                    color: Red;
                    line-height: 12px;
                }

                .mGridImg .pgr a {
                    color: White;
                    text-decoration: none;
                }

                    .mGridImg .pgr a:hover {
                        color: #000;
                        text-decoration: none;
                    }

            table, th, td {
    border-width: 1px !important;
}
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="div1" style="font-weight: bold; font-size: 16px; text-align: center; color: Purple; text-decoration: underline;"
                runat="server">
            </div>
            <div id="Divid" runat="server">
            </div>
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <h2 class="text-center">Stockist Statement upload</h2>
                        <div>
                            <div class="designation-area clearfix">
                                <div class="single-des clearfix">
                                    <span id="lblMonth" class="lblText" style="width: 100px; height: 19px">
                                        <span style="color: Red">*</span>Month
                                    </span>

                                    <asp:DropDownList ID="ddlMonth" runat="server" SkinID="ddlRequired">
                                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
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
                                    <span id="lblYear" class="lblText" style="width: 100px; height: 19px">
                                        <span style="color: Red">*</span>Year
                                    </span>

                                    <asp:DropDownList ID="ddlFYear" runat="server" SkinID="ddlRequired"
                                        Width="60">
                                    </asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div>
                            <center>
                        <asp:Button ID="btnGo" runat="server" Text="Go" Style="width: 60px" CssClass="savebutton" OnClick="btnGo_Click" />
                        &nbsp;&nbsp;
                    <asp:Button ID="btnClear" runat="server" Text="Clear" Style="width: 70px" CssClass="savebutton" OnClick="btnClear_Click" />
                                 </center>
                    </div>
                    </div>
                    <br />
                    
                </div>
                <div class="row justify-content-center">
                <div class="col-lg-10">
                    <br />
                    <asp:GridView ID="grdStock" runat="server" Width="100%" HorizontalAlign="Center"
                        EmptyDataText="No Records Found" AutoGenerateColumns="false" AllowPaging="True" OnRowCommand="grdStock_RowCommand"
                        PageSize="10" GridLines="None" CssClass="mGridImg" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt" AllowSorting="True"  OnPageIndexChanging="grdStock_PageIndexChanging">
                        <HeaderStyle Font-Bold="true" />
                        <PagerStyle CssClass="gridview1"></PagerStyle>
                        <SelectedRowStyle BackColor="BurlyWood" />
                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                        <HeaderStyle HorizontalAlign="Center" />
                        <Columns>
                            <asp:TemplateField HeaderText="S.No">
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Text='<%#  (grdStock.PageIndex * grdStock.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField Visible="false">
                                <ItemTemplate>
                                    <asp:Label ID="lblStockist_Code" runat="server" Text='<%#Eval("Stockist_Code")%>'></asp:Label>
                                    <asp:HiddenField ID="lblStockist_ERP_Code" runat="server" Value='<%#Eval("Stockist_Designation")%>'></asp:HiddenField>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Stockist Name">
                                <ItemTemplate>
                                    <asp:Label ID="lblStockist_Name" runat="server" Text='<%#Eval("Stockist_Name")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HQ">
                                <ItemTemplate>
                                    <asp:Label ID="lblHQ" runat="server" Text='<%#Eval("Territory")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="State">
                                <ItemTemplate>
                                    <asp:Label ID="lblState" runat="server" Text='<%#Eval("State")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Upload">
                                <ItemTemplate>
                                    <asp:FileUpload ID="FileUpload1" runat="server" />
                                    <asp:Button runat="server" Text="Upload" CommandName="Upload" CommandArgument="<%# Container.DataItemIndex %>" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Status">
                                <ItemTemplate>
                                    <asp:Label ID="lblStatus" runat="server" Text='<%#Eval("Status")%>' Font-Bold="true" ForeColor="#2c8c2c"></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                        <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
                    </asp:GridView>
                </div>
                </div>
            </div>
            <div class="modal">
                <div class="timer">
                    <svg class="rotate" viewbox="0 0 250 250">
                        <path id="loader" transform="translate(125, 125)" />
                    </svg>
                    <div class="dots">
                        <span class="time deg0"></span><span class="time deg45"></span><span class="time deg90"></span><span class="time deg135"></span>
                    </div>
                </div>
            </div>
            <div>
                <style>
                    .timer {
                        width: 250px;
                        height: 250px;
                        overflow: hidden;
                        margin: 10% auto;
                        position: relative;
                    }

                        .timer .rotate {
                            width: 100%;
                            height: 100%;
                            display: block;
                            position: relative;
                            z-index: 10;
                        }

                            .timer .rotate #loader {
                                fill: #ff6d69;
                            }

                        .timer .dots {
                            width: 100%;
                            height: 100%;
                            position: absolute;
                            z-index: 15;
                            top: 0;
                            left: 0;
                        }

                            .timer .dots .time {
                                height: 100%;
                                width: 6%;
                                display: block;
                                background-image: -moz-linear-gradient(#ffc8c6, #ffc8c6 16%, rgba(0, 0, 0, 0) 16%, rgba(0, 0, 0, 0) 84%, #ffc8c6 84%, #ffc8c6);
                                background-image: -webkit-linear-gradient(#ffc8c6, #ffc8c6 16%, rgba(0, 0, 0, 0) 16%, rgba(0, 0, 0, 0) 84%, #ffc8c6 84%, #ffc8c6);
                                background-image: linear-gradient(#ffc8c6, #ffc8c6 16%, rgba(0, 0, 0, 0) 16%, rgba(0, 0, 0, 0) 84%, #ffc8c6 84%, #ffc8c6);
                                margin-left: -3%;
                                left: 50%;
                                position: absolute;
                            }

                                .timer .dots .time.deg45 {
                                    -moz-transform: rotate(45deg);
                                    -ms-transform: rotate(45deg);
                                    -webkit-transform: rotate(45deg);
                                    transform: rotate(45deg);
                                }

                                .timer .dots .time.deg90 {
                                    -moz-transform: rotate(90deg);
                                    -ms-transform: rotate(90deg);
                                    -webkit-transform: rotate(90deg);
                                    transform: rotate(90deg);
                                }

                                .timer .dots .time.deg135 {
                                    -moz-transform: rotate(135deg);
                                    -ms-transform: rotate(135deg);
                                    -webkit-transform: rotate(135deg);
                                    transform: rotate(135deg);
                                }
                </style>
                <link href="//www.cssscript.com/wp-includes/css/sticky.css" rel="stylesheet"
                    type="text/css">
                <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
                <script src="../../../JsFiles/jquery-confirm.min.js"></script>
                <script>
                    var seconds = 10;
                    var doPlay = true;
                    var loader = document.getElementById('loader')
                        , α = 0
                        , π = Math.PI
                        , t = (seconds / 360 * 1000);

                    (function draw() {
                        α++;
                        α %= 360;
                        var r = (α * π / 180)
                            , x = Math.sin(r) * 125
                            , y = Math.cos(r) * -125
                            , mid = (α > 180) ? 1 : 0
                            , anim = 'M 0 0 v -125 A 125 125 1 '
                                + mid + ' 1 '
                                + x + ' '
                                + y + ' z';
                        //[x,y].forEach(function( d ){
                        //  d = Math.round( d * 1e3 ) / 1e3;
                        //});

                        loader.setAttribute('d', anim);

                        if (doPlay) {
                            setTimeout(draw, t); // Redraw
                        }
                    })();

                </script>
            </div>
        </div>
       
    </form>
</body>
</html>
