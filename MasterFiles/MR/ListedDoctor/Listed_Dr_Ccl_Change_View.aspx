<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Listed_Dr_Ccl_Change_View.aspx.cs" Inherits="MasterFiles_MR_ListedDoctor_Listed_Dr_Ccl_Change_View" %>


<%@ Register Src="~/UserControl/pnlMenu.ascx" TagName="Menu3" TagPrefix="ucl" %>
<%@ Register Src ="~/UserControl/MenuUserControl.ascx" TagName ="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>CCl Changes Status Report</title>
    <script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <link rel="Stylesheet" type="text/css" href="../../../css/common_form_1.css" />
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

        table, th, td {
            border-width: 1px !important;
        }
        .GridHeader
{
    text-align:left !important;    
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
            $('#btnExcel').click(function () {

                //var sf = document.getElementById('<%=ddlFieldForce.ClientIDMode%>')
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
            })
        })
    </script>

<style media="print" type='text/css'>
	.noPrnCtrl{display:none;}
</style>
     <link href="../../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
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
                                <td>
                                    <input type="submit" name="btnPrint" value="Print" onclick="return PrintPanel();" id="btnPrint" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                </td>
                                <td>
                                    <input type="submit" name="btnExcel" value="Excel" id="btnExcel" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                </td>
                                <td>
                                    
                                </td>
                                <td>
                                    <input type="submit" name="btnClose" value="Close" onclick="RefreshParent();" id="btnClose" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
    </div>

        <div>
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <br />
                        <h2 class="text-center" id="hHeading" runat="server">CCl Changes Status Report</h2>

                        <div class="single-des clearfix">
                                <asp:Label ID="lblFieldForce" runat="server" CssClass="label">Fieldforce Name</asp:Label>
                                <asp:DropDownList ID="ddlFieldForce" runat="server" Width="450px" CssClass="custom-select2 nice-select">
                                    <asp:ListItem Text="---Select---" Value=""></asp:ListItem>
                                 </asp:DropDownList>
                            </div>

                       
                        <div class="single-des clearfix" >
                                 <div style="float: left; width: 45%;display:none">
                                    <asp:Label ID="lblMonth" runat="server" CssClass="label" Text="Month" Visible="false"></asp:Label>
                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="nice-select">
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
                                <div style="float: left; width: 45%">
                                    <asp:Label ID="lblYear" runat="server" CssClass="label" Text="Year"></asp:Label>
                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="nice-select">
                                    </asp:DropDownList>
                                </div>
                            </div>

                        <div class="designation-area clearfix">
                              
                          
                            <div class="w-100 designation-submit-button text-center clearfix">
                                <br />
                                <asp:Button ID="btnview" runat="server" Text="View" CssClass="savebutton" OnClientClick="return Vw()" OnClick="btnview_Onclick"/>
                            </div>
                               
                        </div>
                        
                    </div>
                </div><br />
                <div class="col-lg-12">
                    <div id="pnlContents" style="width:100%;">
                         <span class="Spn3" id="h2_sub" runat="server"><b>CCl Changes Status Report for <%=ddlFieldForce.SelectedItem.Text %> for the Year of <%=ddlYear.SelectedItem.Value %></b></span>
                        <asp:GridView ID="grddocproposal" runat="server" Width="100%"  
                                                    AutoGenerateColumns="false" EmptyDataText="No Data found" OnRowDataBound="grddocproposal_RowDataBound"
                                                    CssClass="mGridImg"  PagerStyle-CssClass="gridview1" AlternatingRowStyle-CssClass="alt"  HeaderStyle-CssClass="GridHeader">
                            
                                                    <Columns>
                                                        <asp:TemplateField HeaderText="#">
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

                                                         <asp:TemplateField HeaderText="Process Started Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblprseddt_st" runat="server" Text='<%#Eval("Processed_St_Dt")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Status">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblstus" runat="server" Text='<%#Eval("Status")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Rejected By">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblrej" runat="server" Text='<%#Eval("Reject_ByName")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Reject Reason">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblrejres" runat="server" Text='<%#Eval("Reject_Reason")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>

                                                        <asp:TemplateField HeaderText="Processed Date">
                                                            <ItemTemplate>
                                                                <asp:Label ID="lblprseddt" runat="server" Text='<%#Eval("Processed_end_Dt")%>'></asp:Label>
                                                            </ItemTemplate>
                                                        </asp:TemplateField>
                                                        
                                                        <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="View"  >
                                                    <ItemTemplate>
                                                        <a href="#" id="btnViewPrintLink" onclick="window.open('Listed_Dr_Ccl_Change_View_Detail.aspx?Doc_Sln_Ccl_No=<%#Eval("Doc_Sln_Ccl_No")%>&sf=<%#Eval("Sf_Code")%>', 'newwindow', 'width=300, height=250'); return false;"> View</a>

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
        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>
</body>
</html>