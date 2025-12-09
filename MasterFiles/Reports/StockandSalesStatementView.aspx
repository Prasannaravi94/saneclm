<%@ Page Language="C#" AutoEventWireup="true" CodeFile="StockandSalesStatementView.aspx.cs" Inherits="MasterFiles_Reports_StockandSalesStatementView" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>SS Entry - Stockistwise</title>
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
    <style>
				a:link {color: "blue"}
				a:active {color: "abbb20"}
				a:visited {color: "#000080"}
				a{text-decoration:none}
				a:hover{color:red; text-decoration:overline}
				a:hover {color:red; text-decoration:underline;}	

				TABLE.Tbl{border:1px solid black;}
				TD.Tb{border:1px solid black;}
				TR.color {
			  border-top-width:1px;
			  border-top-style:solid;
			  border-top-color:black;
			  
			  }

			Td.color {
			  border-top-width:1px;
			  border-top-style:solid;
			  border-top-color:black;
			  
			  }
			.Sh{border:dotted 1px #000000;}
			.ShR{border-right:dotted 1px #000000;}
			.ShL{border-left:dotted 1px #000000;}
			.ShT{border-top:dotted 1px #000000;}
			.ShB{border-bottom:dotted 1px #000000;}
			.fnCur{font-family: Courier New;}
		</style>

		<style>
		    
            @page{
                margin: 1.5cm;
                width:21cm;
            }
            .alR{text-align:right}
            .alC{text-align:center}
            .alL{text-align:Left}
            .bLR{border-left:solid 1px;border-right:solid 1px;padding-top:3px;padding-Bottom:3px}
            .bTB{border-top:solid 1px;border-Bottom:solid 1px}
		    .HeadStr{font-size:15px;font-weight:bold;}
		    .SubHeadStr{font-size:10px;font-weight:bold;}
		    td{padding:5px}
		</style>
		<style>
			div.ex
			{
			width:250px;
			height:75px;
			padding:1px;
			border:1px solid gray;
			margin:0px;
			}
		</style>
    <script type="text/javascript">
        $(function () {
            $('#btnExcel').click(function () {
                //var ddlfield = $("#spn_doc")["text"]();
                //var ddlfield_text = $("#ddlFieldForce option:selected").text();
                var ddlfield_text = '<%=pfldnm%>';
                var mn = '<%=pmonstr%>';
                var yr = '<%=pyr%>';
                var stknm = '<%=pstknm%>';
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                let downloadElement = document.createElement('a');
                downloadElement.href = url;
                downloadElement.target = '_self';
                // use .csv as extension on below line if you want to export data as csv
                var filnm = 'Stock_and_Sales_Statement_View_' + ddlfield_text + '_' + stknm + '_'  + mn + '_' + yr + '.xls';
                downloadElement.download = filnm;
                document.body.appendChild(downloadElement);
                downloadElement.click();
                return false
            })
        })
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
    <style media="print" type='text/css'>
	.noPrnCtrl{display:none;}
</style>
</head>
<body ondblclick="printout()">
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
    
        <br />
        <div id="pnlContents" style="width:100%;">
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                         
                        <center> 
                       <Table align="center" width="70%">
			 
			                <Tr align="center">
				                <td align="center" colspan="12"><font size="3" style="font-family: Courier New"><b>Stock and Sales Statement For ( <%=pfldnm %> ) (Stockist - <%=pstknm %>) For The Month Of : <%=pmonstr %>&nbsp;&nbsp;&nbsp;<%=pyr %></b></font></Td>
			                </Tr>
		                </Table>
                            <asp:GridView ID="grdvw" runat="server" Width="100%" HorizontalAlign="Center"
                                            EmptyDataText="No Records Found" AutoGenerateColumns="false" AllowPaging="True"
                                             CssClass="mGridImg" PagerStyle-CssClass="pgr" OnRowCreated="grdvw_RowCreated" 
                                            AllowSorting="True" PageSize="10000" OnRowDataBound="OnRowDataBound"> 
                                            <rowstyle Height="32px" />
                                            <HeaderStyle Font-Bold="False" />
                                            <PagerStyle CssClass="gridview1"></PagerStyle>

                                            <Columns>
                                                <asp:TemplateField HeaderText="#">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" Text='<%#  (grdvw.PageIndex * grdvw.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                               
                                                <asp:TemplateField HeaderText="PRODUCT NAME" HeaderStyle-CssClass="ParamVisible"
                                                    ItemStyle-CssClass="ParamVisible">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProduct_Detail_Name" runat="server" Text='<%#Eval("Product_Detail_Name")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="PACK" ItemStyle-HorizontalAlign="Left"
                                                    HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblProduct_Sale_Unit" runat="server" Text='<%#Eval("Product_Sale_Unit")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField HeaderText="SALE" ItemStyle-HorizontalAlign="Left"
                                                    HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOpn_Sal" runat="server" Text='<%#Eval("Opn_Sal")%>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="FREE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblOpn_Free" runat="server" Text='<%# Bind("Opn_Free") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SALE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRec_Sal" runat="server" Text='<%# Bind("Rec_Sal") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="FREE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblRec_Free" runat="server" Text='<%# Bind("Rec_Free") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SALE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStock_Sal" runat="server" Text='<%# Bind("Stock_Sal") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="FREE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStock_Free" runat="server" Text='<%# Bind("Stock_Free") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SALE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSal_Qty" runat="server" Text='<%# Bind("Sal_Qty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="FREE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFree_Qty" runat="server" Text='<%# Bind("Free_Qty") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SALE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSal_Value" runat="server" Text='<%# Bind("Sal_Value") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                  <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="FREE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblFree_Value" runat="server" Text='<%# Bind("Free_Value") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SALE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBal_Stock_Sal" runat="server" Text='<%# Bind("Bal_Stock_Sal") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="FREE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblBal_Stock_Free" runat="server" Text='<%# Bind("Bal_Stock_Free") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SALE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStock_Transit_Sal" runat="server" Text='<%# Bind("Stock_Transit_Sal") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="FREE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblStock_Transit_Free" runat="server" Text='<%# Bind("Stock_Transit_Free") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SALE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblClo_Stock_Sal" runat="server" Text='<%# Bind("Clo_Stock_Sal") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="FREE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblClo_Stock_Free" runat="server" Text='<%# Bind("Clo_Stock_Free") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="SALE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblClo_Stock_Sal_Val" runat="server" Text='<%# Bind("Clo_Stock_Sal_Val") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="FREE" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblClo_Stock_Free_Val" runat="server" Text='<%# Bind("Clo_Stock_Free_Val") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                 <asp:TemplateField ItemStyle-HorizontalAlign="Left" HeaderText="DETAILS OF SHORT DATED STOCK (BATCH NO & QTY)
" HeaderStyle-ForeColor="White">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblDet_Short_Dt_Stock" runat="server" Text='<%# Bind("Det_Short_Dt_Stock") %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                                
                                               
                               </Columns>
                                </asp:GridView>
                            </center>
                    </div>
                </div>
            </div>
        </div>
        
    </form>
</body>
</html>