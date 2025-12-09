<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Listed_Dr_Ccl_Approval_Change_Admin.aspx.cs" Inherits="MasterFiles_MR_Listed_Dr_Ccl_Approval_Change_Admin" %>


<%@ Register Src="~/UserControl/pnlMenu.ascx" TagName="Menu3" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CCL Changes Proposal Approval</title>
    <script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <link rel="Stylesheet" type="text/css" href="../../../css/common_form_1.css" />
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <style>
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
                    border-width: 1px;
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

        
        .GridHeader
{
    text-align:left !important;    
}
        table, th, td {
            /*border-width: 1px !important;
                 border: 1px solid black;
            border-collapse: collapse;
            */
            border: 1px;
        }
    </style>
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
        $(function () {
           <%-- $('#btnExcel').click(function () {

                //var sf = document.getElementById('<%//=ddlFieldForce.ClientIDMode%>')
                //var ddlfield = $("#ddlFieldForce")["text"]();
                var ddlfield_text = $("#ddlFieldForce option:selected").text();
                
                var dt = new Date();
                var time = dt.getHours() + ":" + dt.getMinutes() + ":" + dt.getSeconds();

                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                let downloadElement = document.createElement('a');
                downloadElement.href = url;
                downloadElement.target = '_self';
                // use .csv as extension on below line if you want to export data as csv
                var filnm = 'Doctor_Additional_Status_Report_' + ddlfield_text+'_'+ time + '.xls';
                downloadElement.download = filnm;
                document.body.appendChild(downloadElement);
                downloadElement.click();
                return false
            })--%>
            $('#btnExcel').click(function () {
                var ddlfield_text = 'Admin';
                var dt = new Date();
                var time = dt.getHours() + ":" + dt.getMinutes() + ":" + dt.getSeconds();
                //var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                //location.href = url
                var myBlob = new Blob([pnlContents.innerHTML], { type: 'application/vnd.ms-excel' });
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                var a = document.createElement("a");
                document.body.appendChild(a);
                a.href = url;
                //a.download = "Doctor_Additional_Approval_Report.xls";
                a.download = 'CCL_Changes_Proposal_Approval_Report_' + ddlfield_text+'_'+ time + '.xls';
                a.click();
                setTimeout(function () { window.URL.revokeObjectURL(url); }, 0);
                return false
            })
        })
    </script>

<style media="print" type='text/css'>
	.noPrnCtrl{display:none;}
</style>
</head>
<body>
    <form id="form1" runat="server">
        
        <div id="Divid" runat="server"></div>
        <br />

        <div id="pnlbutton">
	
            <table width="100%">
                <tr>
                    <td width="80%">
                    </td>
                    <td align="right">
                        <table>
                            <tr>
                                <td style="padding-right: 30px">
                                    <asp:LinkButton ID="btnPrint" ToolTip="Print" runat="server" OnClientClick="return PrintPanel();">
                                        <asp:Image ID="Image1" runat="server" ImageUrl="../../../assets/images/Printer.png" ToolTip="Print" Width="35px" Style="border-width: 0px;" />
                                    </asp:LinkButton>
                                    <asp:Label ID="Label2" runat="server" Text="Print" CssClass="label" Font-Size="14px"></asp:Label>
                                </td>
                                <td style="padding-right: 15px">
                                    <asp:LinkButton ID="btnExcel" ToolTip="Excel" runat="server">
                                        <asp:Image ID="Image2" runat="server" ImageUrl="../../../assets/images/Excel.png" ToolTip="Excel" Width="35px" Style="border-width: 0px;" />
                                    </asp:LinkButton>
                                    <asp:Label ID="Label3" runat="server" Text="Excel" CssClass="label" Font-Size="14px"></asp:Label>
                                </td>

                                <td style="padding-right: 40px;display:none">
                                    <asp:LinkButton ID="btnClose" ToolTip="Close" runat="server" OnClientClick="RefreshParent()">
                                        <asp:Image ID="Image4" runat="server" ImageUrl="../../../assets/images/Close.png" ToolTip="Close" Width="35px" Style="border-width: 0px;" />
                                    </asp:LinkButton>
                                    <asp:Label ID="Label4" runat="server" Text="Close" CssClass="label" Font-Size="14px"></asp:Label>
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
    </div>

        <div>
            <div class="container home-section-main-body position-relative clearfix">
                
                <div class="col-lg-12">
                    <div id="pnlContents" style="width:100%;">
                          <div class="row justify-content-center">
                                <div class="col-lg-5">
                                    <br />
                                    <h2 class="text-center" id="hHeading" runat="server">CCL Changes Proposal Approval</h2>
                                </div>
                            </div>
                        <asp:GridView ID="grddoccclchange" runat="server" Width="100%"  
                                                    AutoGenerateColumns="false" EmptyDataText="No Data found" GridLines="None" OnRowDataBound="Grddoccclchange_RowDataBound"
                                                    CssClass="mGridImg" PagerStyle-CssClass="gridview1" AlternatingRowStyle-CssClass="alt"  HeaderStyle-CssClass="GridHeader">
                            
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="S.No">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        <asp:TemplateField HeaderText="PSR Name" ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="GridHeader">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblpsr" runat="server" Text='<%#Eval("sf_desig_hq")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                          
                                                        <asp:TemplateField HeaderText="Doctor Name">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lbldocnm" runat="server" Text='<%#Eval("Doc_Name")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
   
                                                        <asp:TemplateField HeaderText="Processed Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblprseddt" runat="server" Text='<%#Eval("Processed_St_Dt")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="Approve/Reject"  >
                                                    <ItemTemplate>
                                                        <a href="#" id="btnViewPrintLink" onclick="window.open('Listed_Dr_Ccl_Approval_Change.aspx?Doc_Sln_Ccl_No=<%#Eval("Doc_Sln_Ccl_No")%>&appsf=<%#Eval("Sess_Id")%>&sf=<%=sfCode%>', 'newwindow', 'width=300, height=250'); return false;"> Approve/Reject</a>

                                                    </ItemTemplate>
                                                </asp:TemplateField>
 
                                                       
                                                    </Columns>
                                                    <EmptyDataRowStyle CssClass="no-result-area" />
                                                </asp:GridView>

                         </div>
                    </div>
            </div>
        </div>
        <script language="javascript">
            function Vw()
            {
                
                v<%--ar fld = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
                var mon = document.getElementById('<%=ddlMonth.ClientID%>').value;
                var yr = document.getElementById('<%=ddlYear.ClientID%>').value;
                var tURL = 'Upload_SDN_GDN_View_Detail.aspx?fld=' + fld + '&mon=' + mon + '&yr=' + yr;
                var x = screen.width;
                var y = screen.height;
                x = x - 250;
                y = y - 200;
                newsarticle = eval('window.open (tURL,"Result","location=no,memubar=no,Height=' + y + ',Width=' + x + ',resizable=no,scrollbars=yes,titlebar=no,toolbar=no,Left=0,top=0")');
                newsarticle.focus();
                return false;--%>
                return true;
            }
        </script>
    </form>
</body>
</html>