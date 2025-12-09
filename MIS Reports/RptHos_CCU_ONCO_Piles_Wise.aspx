<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RptHos_CCU_ONCO_Piles_wise.aspx.cs"
    Inherits="MasterFiles_MIS_Reports_RptHos_CCU_ONCO_Piles_Wise" %>
<%@ Register Src="~/UserControl/pnlMenu.ascx" TagName="Menu3" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu4" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Hospital/CCU/ONCO/Piles Wise Analysis</title>
    <%--    <link type="text/css" rel="stylesheet" href="../../../css/style.css" />--%>
    <%-- <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />--%>
    <link href="../../../JScript/BootStrap/dist/css/jquerysctipttop.css" rel="stylesheet" type="text/css" />
    <link href="../../../JScript/BootStrap/dist/css/ServiceCSS.css" rel="stylesheet" type="text/css" />
    <link href="../../../JScript/ModelPopUpCSS.css" rel="stylesheet" type="text/css" />
    <script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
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
                margin: auto 1%;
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

            .mGridTd {
                background-color:LightGray;
            }

        .mGridImg {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
        }

            .mGridImg td {
                padding: 2px;
                border-color: #c1b6b6;
                border-width: 1px !important;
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
                    border: 1px solid #666;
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
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        }
        $('form').live("submit", function () {
            ShowProgress();
        });
    </script>
        

<style media="print" type='text/css'>
	.noPrnCtrl{display:none;}
</style>
    <script type="text/javascript">
        $(document).ready(function () {
            //   $('input:text:first').focus();
            $('input:text').bind("keydown", function (e) {
                var n = $("input:text").length;
                if (e.which == 13) { //Enter key
                    e.preventDefault(); //to skip default behavior of the enter key
                    var curIndex = $('input:text').index(this);
                    if ($('input:text')[curIndex].attributes['onfocus'].value != "this.style.backgroundColor='LavenderBlush'" && ($('input:text')[curIndex].value == '')) {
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
                            $('#btnSubmit').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });
             $('#btnGo').click(function () {
                var st = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (st == "---Select---") { alert("Select Field Force Name."); $('ddlFieldForce').focus(); return false; }

            });

        });
    </script>
     
    <link href="/assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
</head>
<body ondblclick="printout()">
    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server">
            </div>

            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">

                        <div class="designation-area clearfix" style="display:none">
                            <div class="single-des clearfix">
                                <asp:Label ID="lblFinanYear" runat="server" Text="Financial Year" CssClass="label"
                                    Height="19px" Width="100px"></asp:Label>

                                &nbsp;
                                        <asp:DropDownList ID="ddlFinancial" runat="server"
                                            SkinID="ddlRequired" Width="150px">
                                        </asp:DropDownList>
                            </div>

                        </div>
                       
                         <div>
                            <p><center>Hospital/CCU/ONCO/Piles wise Analysis</center></p>
                        <asp:Button ID="btndivback" runat="server" Text="Back" OnClick="btndivback_OnClick" CssClass="savebutton" />
                        </div>
                        <div class="single-des clearfix" id="clsdiv" runat="server">
                            <asp:Label ID="lbldiv" runat="server" CssClass="label" Text="Division Name"></asp:Label>

                            <asp:DropDownList ID="ddldiv" CssClass="custom-select2 nice-select" runat="server" SkinID="ddlRequired" OnSelectedIndexChanged="ddldiv_OnSelectedIndexChanged" AutoPostBack="true" >
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <asp:Label ID="lblFieldForce" runat="server" CssClass="label" Text="Field Force Name"></asp:Label>

                            <asp:DropDownList ID="ddlFieldForce" CssClass="custom-select2 nice-select" runat="server" SkinID="ddlRequired" AutoPostBack="true" OnSelectedIndexChanged="ddlFieldForce_OnSelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                                <div style="float: left; width: 45%">
                                    <asp:Label ID="lblFMonth" runat="server" CssClass="label" Text="From Date"></asp:Label><br />
                                     <asp:TextBox maxlength="10" id="txtfrmdt" type="date" runat="server" Width="140px" CssClass="Txtbx_2" onkeyup="DateFormat(this,this.value,event,false)" onpaste="return false" onDrag="return false" onDrop="return false" autocomplete=off onfocus="setonfocus_1(this)" onblur="DateFormat(this,this.value,event,true);setofffocus_1(this)" TabIndex="1" />
                                </div>
                                <div style="float: left; width: 45%">
                                    <asp:Label ID="lblTMonth" runat="server" CssClass="label" Text="To Date"></asp:Label><br />
                                     <asp:TextBox maxlength="10" id="txttodt" type="date" runat="server" Width="140px" CssClass="Txtbx_2" onkeyup="DateFormat(this,this.value,event,false)" onpaste="return false" onDrag="return false" onDrop="return false" autocomplete=off onfocus="setonfocus_1(this)" onblur="DateFormat(this,this.value,event,true);setofffocus_1(this)" TabIndex="1" />
                                </div>
                            </div>
                           <div class="single-des clearfix">
                            <asp:Label ID="Label1" runat="server" CssClass="label" Text="Hospital"></asp:Label>

                            <asp:DropDownList ID="ddlhos" CssClass="custom-select2 nice-select" runat="server" SkinID="ddlRequired">
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <asp:Label ID="Label2" runat="server" CssClass="label" Text="CCU"></asp:Label>

                            <asp:DropDownList ID="ddlccu" CssClass="custom-select2 nice-select" runat="server" SkinID="ddlRequired">
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <asp:Label ID="Label3" runat="server" CssClass="label" Text="ONCO"></asp:Label>

                            <asp:DropDownList ID="ddlonco" CssClass="custom-select2 nice-select" runat="server" SkinID="ddlRequired">
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <asp:Label ID="Label4" runat="server" CssClass="label" Text="Piles Clinic"></asp:Label>

                            <asp:DropDownList ID="ddlpilesclinic" CssClass="custom-select2 nice-select" runat="server" SkinID="ddlRequired">
                            </asp:DropDownList>
                        </div>
                         
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <asp:Button ID="btnGo" runat="server" Text="Go" CssClass="savebutton"
                                Width="60px" Height="25px" OnClientClick="javascript:showresult('RptHos_CCU_ONCO_Piles_Wise_View.aspx')" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="savebutton"
                                Width="60px" Height="25px" OnClick="btnClear_Click" />
                            <asp:HiddenField ID="hsfdiv" runat="server" />
                        </div>
                    </div>
                    <div class="col-lg-12">
                         
                        
                        <br /><div id="pnlContents" style="width:100%;">
                        <table width="100%" align="center">
                            <tbody>
                                <tr>
                                    <td><asp:Label runat="server" ID="iddiv" ></asp:Label></td>
                                </tr>
                                <tr>
                                    <td colspan="2" align="center">
                                        <div style="width:100%;">
                                        <asp:PlaceHolder id="ph" runat="server"/>
                                     </div>
                                         
                                    </td>
                                     
                                </tr>
                            </tbody>
                        </table><asp:Label ID="lbldsp" runat="server" CssClass="label" Text="" Visible="false" Font-Size="Larger" ForeColor="Red"></asp:Label>
                        </div>
                    </div>
                    <div class="loading" align="center">
                        Loading. Please wait.<br />
                        <br />
                        <img src="../../../Images/loader.gif" alt="" />
                    </div>
                     
                </div>
            </div>
        </div>
        <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
        <script language="javascript">
            function showresult(tURL) {
                var sf = document.getElementById('<%=ddlFieldForce.ClientID%>').value
                var fdt = document.getElementById('<%=txtfrmdt.ClientID%>').value
                var tdt = document.getElementById('<%=txttodt.ClientID%>').value

                if (fdt == '') { alert('Select from date'); return false; }
                if (tdt == '') { alert('Select to date'); return false; }

                var hos = document.getElementById('<%=ddlhos.ClientID%>').value
                var ccu = document.getElementById('<%=ddlccu.ClientID%>').value
                var onco = document.getElementById('<%=ddlonco.ClientID%>').value
                var picl = document.getElementById('<%=ddlpilesclinic.ClientID%>').value

                tURL = tURL + '?sf=' + sf + '&fdt=' + fdt + '&tdt=' + tdt + '&hos=' + hos + '&ccu=' + ccu + '&onco=' + onco + '&picl=' + picl;
                var x = screen.width;
                var y = screen.height;
                x = x - 250;
                y = y - 200;
                newsarticle = eval('window.open (tURL,"Report","location=no,memubar=no,Height=' + y + ',Width=' + x + ',resizable=no,scrollbars=yes,titlebar=no,toolbar=no,Left=0,top=0")');
                newsarticle.focus();
                return false;
            }
</script>
    </form>
</body>
</html>
