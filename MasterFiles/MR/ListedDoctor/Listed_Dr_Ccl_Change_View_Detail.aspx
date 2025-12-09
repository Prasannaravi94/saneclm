<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Listed_Dr_Ccl_Change_View_Detail.aspx.cs" Inherits="MasterFiles_Options_MR_ListedDoctor_Listed_Dr_Ccl_Change_View_Detail" %>
 

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">  
    <link type="text/css" rel="stylesheet" href="../../../css/common_form_1.css" />
    <title>Doctor Details</title>
      
    <style>
        .Grid th
        {
            color: #fff;
            background-color: #3AC0F2;
        }
        /* CSS to change the GridLines color */
        .Grid, .Grid th, .Grid td
        {
            border:1px solid #808080;
        }
        .buttonblack {
            width: 100px;
            height: 32px;
            border-radius: 8px;
            /*background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);*/
            background-color:black;
            cursor: pointer;
            border: 0px;
            color: #ffffff;
            font-size: 14px;
            font-weight: 600;
            margin: 0 3px;
            padding: 0px;
            margin-top: 5px;
            margin-bottom: 5px;
        }
       .buttongreen {
        width: 100px;
        height: 32px;
        border-radius: 8px;
        /*background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);*/
        background-color: green;
        cursor: pointer;
        border: 0px;
        color: #ffffff;
        font-size: 14px;
        font-weight: 600;
        margin: 0 3px;
        padding: 0px;
        margin-top: 5px;
        margin-bottom: 5px;
    }
    .buttonorange {
        width: 100px;
        height: 32px;
        border-radius: 8px;
        /*background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);*/
        background-color: orangered;
        cursor: pointer;
        border: 0px;
        color: #ffffff;
        font-size: 14px;
        font-weight: 600;
        margin: 0 3px;
        padding: 0px;
        margin-top: 5px;
        margin-bottom: 5px;
    }
    </style>
    
    <script type="text/javascript" src="../../../JsFiles/jquery-1.10.1.js"></script>
  
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
     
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
 
                var ddlfield_text = '<%=pdocnm1%>';

                var dt = new Date();
                var time = dt.getHours() + ":" + dt.getMinutes() + ":" + dt.getSeconds();

                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                let downloadElement = document.createElement('a');
                downloadElement.href = url;
                downloadElement.target = '_self';
                // use .csv as extension on below line if you want to export data as csv
                var filnm = 'Doctor_Additional_Status_Report_' + ddlfield_text + '_' + time + '.xls';
                downloadElement.download = filnm;
                document.body.appendChild(downloadElement);
                downloadElement.click();
                return false
            })
        })
    </script>
   
</head>
<body style="overflow-x:scroll">
    <form id="form1" runat="server">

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
             <div id="Divid" runat="server"></div>
            <div class="home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-10">
                         
                <div  align=center  >
                    <div id="pnlContents" style="width:100%;">
                    
                    <table style="width:90%;border-collapse:collapse;" border="1"> 
                         <tr style="background-color: #005800;" height="30"><td colspan="4" align="center" class="Spn2"><font color="white">Existing Proposed Doctor Details</font></td></tr>
                   
                        <tr height="25">
                            <td colspan="2"><span class="Spn2">Fieldforce Name : <%=phsf_name%></span></td>
                            <td colspan="2" align="right"><span class="Spn2"><font color="red">Status : <%=pappstus%></font></span></td>
                            </tr>
                       
                    <tr height="25">
                        <td class="Spn2" style="width:20%">Doctor Name</td>
                        <td  style="width:25%"><span class="Spn2"><%=pdocnm1%></span>

                            <asp:HiddenField ID="hdiv" runat="server" />
                                    <asp:HiddenField ID="hsf" runat="server" />
                                    <asp:HiddenField ID="hsf_name" runat="server" />
                                    <asp:HiddenField ID="hprolen" runat="server" /> 
                                    <asp:HiddenField ID="hpstate" runat="server" />
                                    <asp:HiddenField ID="hRowSln" runat="server" />
                        </td>

                        <td class="Spn2" style="width:20%">Address</td>
                        <td style="width:25%"><span class="Spn2"><%=pdocaddr1%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Phone No</td>
                        <td><span class="Spn2"><%=pphno1%></span></td>

                        <td class="Spn2">Email</td>
                        <td><span class="Spn2"><%=pemail1%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">DOB</td>
                        <td><span class="Spn2"><%=pdob1%></span></td>

                        <td class="Spn2">DOW</td>
                        <td><span class="Spn2"><%=pdow1%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Degree / Qualificaton</td>
                        <td><span class="Spn2"><%=pqua1%></span></td>

                        <td class="Spn2">Speciality</td>
                        <td><span class="Spn2"><%=pspec1%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Category</td>
                        <td><span class="Spn2"><%=pcat1%></span></td>

                        <td class="Spn2">Territory</td>
                        <td><span class="Spn2"><%=pter1%></span></td>
                    </tr>
                        <tr height="25">
                        <td class="Spn2">Class</td>
                        <td><span class="Spn2"><%=pclass1%></span></td>
                     </tr>
                        <tr><td colspan="4">&nbsp;</td></tr>
                        <tr>
                            <td colspan="2" valign="top">
                                <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr>
                                            <td style="background-color:#3AC0F2" class="Spn2">Products Promoted</td>
                                        </tr>
                                        <tr>
                                            <td>

                                        <asp:GridView ID="grdprodpromo1" runat="server" Width="70%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowDataBound="grdprodpromo1_RowDataBound"
                                        GridLines="None" CssClass="Grid"  EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="true">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" Height="50px" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt Spn2"></AlternatingRowStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Products Promoted">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblprodprom" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Priority">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpriority" runat="server" CssClass="Spn2" Text='<%# Bind("No_Of_Priority") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        </asp:GridView>
                                                </td>
                                        </tr>
                                        </table>
                            </td>
                            <td colspan="2" valign="top">
                                
                                         <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr>
                                                <td style="background-color:#3AC0F2" class="Spn2">Product Prescribed Count</td>
                                            </tr>
                                            <tr>
                                                <td class="Spn2"><%=prescnt1 %></td>
                                            </tr>
                                        </table><br />
                                        <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr >
                                                <td style="background-color:#3AC0F2" class="Spn2">Product Prescribed</td>
                                            </tr>
                                             <tr>
                                            <td>

                                        <asp:GridView ID="grdprodprescribe1" runat="server" Width="70%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowDataBound="grdprodprescribe1_RowDataBound"
                                        GridLines="None" CssClass="Grid"  EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="true">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" Height="50px" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Products">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblprodprescribe" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                        </Columns>
                                        </asp:GridView>
                                                </td>
                                        </tr>
                                        </table><br />
                                    
                            </td>
                        </tr>
                        <tr height="50px">
                            <td class="Spn2" colspan="4">Remarks : - <%=prem1 %></td>
                        </tr>
                </table>



                        <br />




                        <table style="width:90%;border-collapse:collapse;" border="1"> 
                         <tr style="background-color: #005800;" height="30"><td colspan="4" align="center" class="Spn2"><font color="white">Proposed Doctor Details</font></td></tr>
                   
                        <tr height="25">
                            <td colspan="2"><span class="Spn2">Fieldforce Name : <%=phsf_name%></span></td>
                            <td colspan="2" align="right"><span class="Spn2"><font color="red">Status : <%=pappstus%></font></span></td>
                            </tr>
                       
                    <tr height="25">
                        <td class="Spn2" style="width:20%">Doctor Name</td>
                        <td  style="width:25%"><span class="Spn2"><%=pdocnm2%></span>

                            <asp:HiddenField ID="HiddenField1" runat="server" />
                                    <asp:HiddenField ID="HiddenField2" runat="server" />
                                    <asp:HiddenField ID="HiddenField3" runat="server" />
                                    <asp:HiddenField ID="HiddenField4" runat="server" /> 
                                    <asp:HiddenField ID="HiddenField5" runat="server" />
                                    <asp:HiddenField ID="HiddenField6" runat="server" />
                        </td>

                        <td class="Spn2" style="width:20%">Address</td>
                        <td style="width:25%"><span class="Spn2"><%=pdocaddr2%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Phone No</td>
                        <td><span class="Spn2"><%=pphno2%></span></td>

                        <td class="Spn2">Email</td>
                        <td><span class="Spn2"><%=pemail2%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">DOB</td>
                        <td><span class="Spn2"><%=pdob2%></span></td>

                        <td class="Spn2">DOW</td>
                        <td><span class="Spn2"><%=pdow2%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Degree / Qualificaton</td>
                        <td><span class="Spn2"><%=pqua2%></span></td>

                        <td class="Spn2">Speciality</td>
                        <td><span class="Spn2"><%=pspec2%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Category</td>
                        <td><span class="Spn2"><%=pcat2%></span></td>

                        <td class="Spn2">Territory</td>
                        <td><span class="Spn2"><%=pter2%></span></td>
                    </tr>
                        <tr height="25">
                        <td class="Spn2">Class</td>
                        <td><span class="Spn2"><%=pclass2%></span></td>
                     </tr>
                        <tr><td colspan="4">&nbsp;</td></tr>
                        <tr>
                            <td colspan="2" valign="top">
                                <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr>
                                            <td style="background-color:#3AC0F2" class="Spn2">Products Promoted</td>
                                        </tr>
                                        <tr>
                                            <td>

                                        <asp:GridView ID="grdprodpromo2" runat="server" Width="70%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowDataBound="grdprodpromo2_RowDataBound"
                                        GridLines="None" CssClass="Grid"  EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="true">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" Height="50px" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt Spn2"></AlternatingRowStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Products Promoted">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblprodprom" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Priority">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpriority" runat="server" CssClass="Spn2" Text='<%# Bind("No_Of_Priority") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        </asp:GridView>
                                                </td>
                                        </tr>
                                        </table>
                            </td>
                            <td colspan="2" valign="top">
                                
                                         <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr>
                                                <td style="background-color:#3AC0F2" class="Spn2">Product Prescribed Count</td>
                                            </tr>
                                            <tr>
                                                <td class="Spn2"><%=prescnt2 %></td>
                                            </tr>
                                        </table><br />
                                        <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr >
                                                <td style="background-color:#3AC0F2" class="Spn2">Product Prescribed</td>
                                            </tr>
                                             <tr>
                                            <td>

                                        <asp:GridView ID="grdprodprescribe2" runat="server" Width="70%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowDataBound="grdprodprescribe2_RowDataBound"
                                        GridLines="None" CssClass="Grid"  EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="true">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" Height="50px" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Products">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblprodprescribe" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                        </Columns>
                                        </asp:GridView>
                                                </td>
                                        </tr>
                                        </table><br />
                                    
                            </td>
                        </tr>
                        <tr height="50px">
                            <td class="Spn2" colspan="4">Remarks : - <%=prem2 %></td>
                        </tr>
                </table>


                        </div>
                </div>
                  

                   
         
    </form>
</body>
</html>