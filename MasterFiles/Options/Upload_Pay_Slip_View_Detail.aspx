<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Upload_Pay_Slip_View_Detail.aspx.cs" Inherits="MasterFiles_Options_Upload_Pay_Slip_View_Detail" %>


<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Upload Pay Slip</title>
    <script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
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
                var ddlfield_text = '<%=sfName%>'
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                let downloadElement = document.createElement('a');
                downloadElement.href = url;
                downloadElement.target = '_self';
                // use .csv as extension on below line if you want to export data as csv
                var filnm = 'Pay_Slip_View_' + ddlfield_text + '.xls';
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
                        <br />
                        <h2 class="text-center" id="hHeading" runat="server"></h2>
                        <center>
<br>

		<Table align="center" width="70%">
			<Tr align="center">
				<td class="ShT" align="center"><font size="5" style="font-family: Courier New"><b>STRASSENBURG PHARMACEUTICALS LIMITED.</b></font></Td>
			</Tr>
			<Tr align="center">
				<td align="center"><font size="3" style="font-family: Courier New"><b>70, HAZRA ROAD              ,&nbsp;KOLKATA                   -&nbsp;700019         </b></font></Td>
			</Tr>
			<Tr align="center">
				<td align="center"><font size="3" style="font-family: Courier New"><b>PAYSLIP FOR THE MONTH OF : <%=pmonstr %>&nbsp;&nbsp;&nbsp;<%=pyr %></b></font></Td>
			</Tr>
		</Table>
		<Table align="center" width="80%">
			<Tr>
				<td class="ShB ShT"><font size="3" style="font-family: Courier New">PSR</font></Td>
				<Td class="ShB ShT" ><font size="3" style="font-family: Courier New">:</font></Td>
				<Td class="ShB ShT" ><font size="3" style="font-family: Courier New"><b><%=pempid %></b></font></Td>
				<Td class="ShB ShT" ><font size="3" style="font-family: Courier New">Name</font></Td>
				<Td class="ShB ShT" ><font size="3" style="font-family: Courier New">:</font></Td>
				<Td class="ShB ShT" ><font size="3" style="font-family: Courier New"><b><%=pfldnm %></b></font></Td>
				<Td class="ShB ShT" >&nbsp;</td>
				<Td class="ShB ShT" >&nbsp;</td>
				<Td class="ShB ShT" ><font size="3" style="font-family: Courier New">Days</font></Td>
				<Td class="ShB ShT" ><font size="3" style="font-family: Courier New">(<%=pdaywrk %>+ <%=pholiday %>+ <%=pernleave %>+ <%=psickleave %>+ <%=pclleave %>)</font></Td>
			</Tr>
		</Table>
		<Table align="center" width="80%">
			<Tr>
				<Td><font size="3" class="fnCur">Basic Salary</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=pbasic %></font></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td><font size="3" class="fnCur">Provident Fund</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=ppf %></font></td>
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">VDA</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=pvda %></font></td>				
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td><font size="3" class="fnCur">Professional Tax</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=ppt %></font></td>
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">H.R.A</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=phra %></font></td>
				
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td><font size="3" class="fnCur">E.S.I</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=pesi %></font></td>
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">Special Pay</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right" class="ShB"><font size="3" class="fnCur"><%=psppay %></font></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td><font size="3" class="fnCur">Advance</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=padv2 %></font></td>
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">Gross Earnings</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td class="ShB" align="right"><font size="3" class="fnCur"><%=pgrossearnings %></font></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td><font size="3" class="fnCur">Deductions</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td  class="ShT ShB" align="right"><font size="3" class="fnCur"><%=pdet %></font></td>
			</Tr>
			<Tr>
				<Td class="ShB"><font size="3" class="fnCur">Net Payment (RS.)</font></td>
				<Td class="ShB"><font size="3" class="fnCur">:</font></td>
				<Td class="ShB" align="right"><font size="3" class="fnCur"><%=pnet %></FONT></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">Advance</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=padv1 %></FONT></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur"><b>Reimbursments</b></font></td>
				<Td><font size="3" class="fnCur">&nbsp;</font></td>
				<Td align="right">&nbsp;</td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">Travelling</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=ptravl %></FONT></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>	
				<Td  colspan="3" align="center"></td>		
				
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">Postage</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=ppost %></font></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td  colspan="3" align="center"></td>		
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">Rewards</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right" align="right"><font size="3" class="fnCur"><%=prew %></font></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td  colspan="3" align="center"></td>		
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">Bonus</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=pbonus %></FONT></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td >&nbsp;</td>
				<Td >&nbsp;</td>
				<Td >&nbsp;</td>
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">Arrear Salary</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=parrearsalary %></font></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
			</Tr>
            <Tr>
				<Td><font size="3" class="fnCur">Arrear Expense</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td align="right"><font size="3" class="fnCur"><%=parrearexp %></font></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
			</Tr>
			 
            <Tr>
				<Td><font size="3" class="fnCur">Coin Adjustment</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td  align="right"><font size="3" class="fnCur"><%=pcoinadjust %></font></td>
				<Td>&nbsp;</td><Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
			</Tr>
			<Tr>
				<Td><font size="3" class="fnCur">Grand Total (RS.)</font></td>
				<Td><font size="3" class="fnCur">:</font></td>
				<Td class="ShT ShB" align="right"><font size="3" class="fnCur"><%=pgrandtot %></font></td>
				<Td>&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</td><Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
				<Td>&nbsp;</td>
			</Tr>
			<Tr style="display:none">
				<Td colspan="7"><font size="3" class="fnCur">&nbsp;</font></Td>
				<Td>&nbsp;</td>
			</tr>
			<Tr>
				<Td colspan="5">&nbsp;</td>
				<Td colspan="3" class="ShT"><font size="3" class="fnCur">General Manager (Finance)</font></td>
			</Tr>
			<Tr align="center">
				<Td colspan="8" align="center"  class="ShT"><font size="3" class="fnCur">THIS IS A COMPUTER GENERATED DOCUMENT AND DOES NOT REQUIRE SIGNATURE:</font></td>
			</tr>
		</Table>
                        
                    </div>
                </div>
            </div>
        </div>
        
    </form>
</body>
</html>