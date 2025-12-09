<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Joining_Intimation_View.aspx.cs"
    Inherits="MasterFiles_Options_Joining_Intimation_View" %>
<%@ Register Src="~/UserControl/pnlMenu.ascx" TagName="Menu3" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu4" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Joining Intimation</title>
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
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("pnlContents");
            var printWindow = window.open('', '', 'height=400,width=800');
            printWindow.document.write('<html><head>');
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
    <script language="Javascript"  type="text/javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    <script type="text/javascript">
        var popUpObj;
        function showModalPopUp(sfcode, Sf_Name, Division_Code, Mode, FrmDate, ToDate) {
            popUpObj = window.open("New_Window.aspx?sf_code=" + sfcode + "&Sf_Name=" + Sf_Name + "&Division_Code=" + Division_Code + "&Mode=" + Mode + "&FrmDate=" + FrmDate + "&ToDate=" + ToDate,
                "_blank",
                "ModalPopUp", +
                "toolbar=no," +
                "scrollbars=yes," +
                "location=no," +
                "statusbar=no," +
                "menubar=no," +
                "addressbar=no," +
                "resizable=yes," +
                "width=800," +
                "height=600," +
                "left = 0," +
                "top=0"
            );
            popUpObj.focus();
            // LoadModalDiv();
        }
    </script>
    <script type="text/javascript">
        $(function () {
            $('#btnExcel').click(function () {
                //var ddlfield = $("#spn_doc")["text"]();
                var ddlfield_text = $("#ddlFieldForce option:selected").text();

                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                let downloadElement = document.createElement('a');
                downloadElement.href = url;
                downloadElement.target = '_self';
                // use .csv as extension on below line if you want to export data as csv
                var filnm = 'Joining_Intimation_Report_View_' + ddlfield_text + '.xls';
                downloadElement.download = filnm;
                document.body.appendChild(downloadElement);
                downloadElement.click();
                return false
            })
        })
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
                       
                        <div id="pnlbutton">
	
            <table width="100%">
                <tr>
                    <td width="80%">
                    </td>
                    <td align="right">
                        <table>
                            <tr>
                                <td>
                                    <input type="submit" name="btnPrint" value="Print" onclick="return PrintPanel();" id="btnPrint" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                </td>
                                <td>
                                    <input type="submit" name="btnExcel" value="Excel" id="btnExcel" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                </td>
                                <td>
                                    
                                </td>
                                <td style="visibility:hidden">
                                    <input type="submit" name="btnClose" value="Close" onclick="RefreshParent();" id="btnClose" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
    </div> <div>
                            <p><center>Joining Intimation</center></p>
                        <asp:Button ID="btndivback" runat="server" Text="Back" OnClick="btndivback_OnClick" CssClass="savebutton" />
                        </div>
                        <div class="single-des clearfix" id="clsdiv" runat="server">
                            <asp:Label ID="lbldiv" runat="server" CssClass="label" Text="Division Name"></asp:Label>

                            <asp:DropDownList ID="ddldiv" CssClass="custom-select2 nice-select" runat="server" SkinID="ddlRequired" OnSelectedIndexChanged="ddldiv_OnSelectedIndexChanged" AutoPostBack="true" >
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <asp:Label ID="lblFieldForce" runat="server" CssClass="label" Text="Field Force Name"></asp:Label>

                            <asp:DropDownList ID="ddlFieldForce" CssClass="custom-select2 nice-select" runat="server" SkinID="ddlRequired">
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                                <div style="float: left; width: 45%">
                                    <asp:Label ID="lblFMonth" runat="server" CssClass="label" Text="From Month"></asp:Label>
                                    <asp:DropDownList ID="ddlFMonth" runat="server" CssClass="nice-select">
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
                                <div style="float: right; width: 45%">
                                    <asp:Label ID="lblFYear" runat="server" CssClass="label" Text="From Year"></asp:Label>
                                    <asp:DropDownList ID="ddlFYear" runat="server" CssClass="nice-select">
                                    </asp:DropDownList>
                                </div>
                            </div>

                         <div class="single-des clearfix">
                                <div style="float: left; width: 45%">
                                    <asp:Label ID="lbltomon" runat="server" CssClass="label" Text="To Month"></asp:Label>
                                    <asp:DropDownList ID="ddlTMonth" runat="server" CssClass="nice-select">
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
                                <div style="float: right; width: 45%">
                                    <asp:Label ID="lbltoyr" runat="server" CssClass="label" Text="To Year"></asp:Label>
                                    <asp:DropDownList ID="ddlTYear" runat="server" CssClass="nice-select">
                                    </asp:DropDownList>
                                </div>
                            </div>
                             
                         
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <asp:CheckBox ID="chkid" runat ="server" /> Joining Date
                            <asp:Button ID="btnGo" runat="server" Text="Go" CssClass="savebutton"
                                Width="60px" Height="25px" OnClick="btnGo_Click" />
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
                        </table>
                            
                            <br />
                        <table width="100%" align="center">
                            <tbody>
                                <tr>
                                    <td colspan="2" align="center">
                                        <asp:GridView ID="grdJoin" runat="server" Width="100%" HorizontalAlign="Center"
                                            EmptyDataText="No Records Found" AutoGenerateColumns="false" AllowPaging="True"
                                            OnRowDataBound="grdJoin_RowDataBound" PageSize="1000"  
                                            OnRowCreated="grdJoin_RowCreated" CssClass="mGridImg" PagerStyle-CssClass="pgr"
                                            AllowSorting="True" Visible="false">
                                            <HeaderStyle Font-Bold="False" />
                                            <PagerStyle CssClass="gridview1"></PagerStyle>

                                            <Columns>
                                                <asp:TemplateField HeaderText="#">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%#  (grdJoin.PageIndex * grdJoin.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="Fieldforce Name" HeaderStyle-CssClass="ParamVisible"
                                                    ItemStyle-CssClass="ParamVisible">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHq" runat="server" Text='<%#Eval("sf_name") + "- " + Eval("sf_hq") + "- " + Eval("sf_designation_short_name") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="HQ Name" ItemStyle-HorizontalAlign="Left"
                                                    HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblHqname" runat="server" Text='<%#Eval("sf_hq")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Submitted Date" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSpl" runat="server" Text='<%# Bind("Subdatetime") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                               
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Print" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <a href="#" id="btnViewPrintLink" onclick="window.open('Joining_Intimation_View_Detail.aspx?jngcode=<%#Eval("Sf_Code")%>&div=<%=ddldiv.SelectedValue %>&typ=view', 'newwindow', 'width=300, height=250'); return false;"> Print</a>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Edit" HeaderStyle-ForeColor="White" Visible="false">
                                                    <ItemTemplate>
                                                        <a href="#" id="btnViewPrintLink" onclick="window.open('Joining_Intimation_View_Detail.aspx?jngcode=<%#Eval("Sf_Code")%>&div=<%=ddldiv.SelectedValue %>&typ=edit', 'newwindow', 'width=300, height=250'); return false;"> Edit</a>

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
                            
                            
                            <asp:Label ID="lbldsp" runat="server" CssClass="label" Text="" Visible="false" Font-Size="Larger" ForeColor="Red"></asp:Label>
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
                var x = screen.width;
                var y = screen.height;
                x = x - 250;
                y = y - 200;
                newsarticle = eval('window.open (tURL,"Result","location=no,memubar=no,Height=' + y + ',Width=' + x + ',resizable=no,scrollbars=yes,titlebar=no,toolbar=no,Left=0,top=0")');
                newsarticle.focus();
            }
</script>
    </form>
</body>
</html>
