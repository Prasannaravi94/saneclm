<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Joining_Intimation_View_Detail.aspx.cs" Inherits="MasterFiles_Options_Joining_Intimation_View_Detail" %>

 
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
    <head runat="server">
         <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
     <script type="text/javascript" src="../../JsFiles/common_form_1.js"></script>
    <script>
        $(document).keyup(function (event) {

            //DPC_date1.value = 'dd / mm / yyyy'
            //DPC_date2.value = 'dd / mm / yyyy'
        });
        function fnonkeyup($x)
        {
            if ($x == '1')
            {
                DPC_date1.value = 'dd / mm / yyyy'
            }
            if ($x == '2') {
                DPC_date2.value = 'dd / mm / yyyy'
            }
        }
    </script>
<style media="print" type="text/css">
	.noPrnCtrl{display:none;}
</style>
 

<meta http-equiv="Content-Type" content="text/html; charset=iso-8859-1">

    <title>Joining Intimation</title>
    <script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {
            $('#btnExcel').click(function () {
                //var ddlfield = $("#spn_doc")["text"]();
                var ddlfield_text = $("#ddlFieldForce option:selected").text();
                //var ddlfield_text = '<%//=pfldnm%>';
                var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                location.href = url
                let downloadElement = document.createElement('a');
                downloadElement.href = url;
                downloadElement.target = '_self';
                // use .csv as extension on below line if you want to export data as csv
                var filnm = 'Joining_Intimation_View_' + ddlfield_text + '.xls';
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
<body>
    
    <form id="form1" runat="server" width="90%" name="Personal_Detail" method="post" onpaste=" return false">
      
       
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
          
                        <table>
                            <tr>
                                <td>
                                    <input type="submit" name="btnPrint" value="Print" onclick="return PrintPanel();" id="btnPrint" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                </td>
                                <td>
                                    <input type="submit" name="btnExcel" value="Excel" id="btnExcel" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                </td>
                                
                                <td>
                                    <input type="submit" name="btnClose" value="Close" onclick="RefreshParent();" id="btnClose" style="border-color:Black;border-width:1px;border-style:Solid;font-family:Verdana;font-size:10px;height:25px;width:60px;" />
                                </td>
                            </tr>
                        </table><br /><center>
                         
                                
                                <div class="col-lg-5"   id="idfld" runat="server">
                                <asp:Label ID="lblFieldForce" runat="server" CssClass="label"><font size="4">Fieldforce Name</font></asp:Label>
                                <asp:DropDownList ID="ddlFieldForce" runat="server" Width="100px" AutoPostBack="true" OnSelectedIndexChanged="ddlFieldForce_OnSelectedIndexChanged">
                                    <asp:ListItem Text="---Select---" Value=""></asp:ListItem>
                                 </asp:DropDownList>
                            </div>
                         </center>
	                 <div id="pnlContents"><br> 
		            <table align="center" width="80%">
			            <tbody>
                
                            <tr align="center">
				            <td><font size="3" class="center"><b><img src="../../Images/Stras.png"></b></font></td>
			            </tr><tr><td><br></td></tr>
			            <tr align="center">
				            <td align="center"><b><font size="5" face="Times New Roman"><u>INTER OFFICE MEMO</u></font></b></td>
			            </tr><tr><td><br></td></tr>
		            </tbody></table>
		            <table align="center" width="80%">
			            <tbody><tr>
				            <td align="left"><font size="3">From  : <span runat="server" id="fromid"></span></font></td>
				            <td align="right"><font size="3">To   : <span runat="server" id="toid"></span></font></td>
			            </tr>
                 
			            <tr>
				            <td align="left"><font size="3">Date  : </font><asp:TextBox type="date" id="DPC_date1" runat="server" onkeyup="fnonkeyup(1)" /><span>&nbsp;</span> </td>
				            <td align="right"><font size="3">Head Office (Kolkata)</font></td>
			            </tr><tr><td><br></td></tr><tr><td colspan="2"><hr></td></tr>
		            </tbody></table><br>
		
		            <table align="center" width="80%">
			            <tbody><tr align="center">
				            <td><b><font size="4" face="Tahoma"><u>Joining Intimation</u></font></b></td>
			            </tr>
		            </tbody></table><br>
		
		            <table align="center" width="80%">
			            <tbody><tr align="left">
				            <td><b><font size="3" face="Tahoma">Name</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="TxtName" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
			            </tr><tr><td><br></td></tr>
			            <tr align="left">
				            <td><b><font size="3" face="Tahoma">Designation</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="TxtDesig" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
			            </tr><tr><td><br></td></tr>
			            <tr align="left">
				            <td><b><font size="3" face="Tahoma">Headquarter</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="TxtHq" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
			            </tr><tr><td><br></td></tr>
			            <tr align="left">
                
				            <td><b><font size="3" face="Tahoma">Joined On</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
                            <td align="left"><font size="3"></font><asp:TextBox type="date" id="DPC_date2" runat="server" onkeyup="fnonkeyup(2)" /><span>&nbsp;</span> </td>
				 
			            </tr><tr><td><br></td></tr>
			            <tr align="left">
				            <td><b><font size="3" face="Tahoma">In presence of</font></b><br>(Mention name of DM / RSM<br>With designation)</td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox type="text" size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="Txtpre" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
			            </tr><tr><td><br></td></tr>
			            <tr align="left">
				            <td><b><font size="3" face="Tahoma">Mailing Address</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="TxtMail" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
			            </tr><tr><td><br></td></tr>
			            <tr align="left">
				            <td><b><font size="3" face="Tahoma">Mobile No.</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="10" ID="TxtmOB" runat="server" onkeypress="return isNumberKey(event,this)" onkeydown="onlyNumbers(event,10)" onpaste="onlyNumbers(event,10)" onDrag="return false" onDrop="return false" autocomplete=off onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
			            </tr><tr><td><br></td></tr>
			
			            <tr align="left">
				            <td><b><font size="3" face="Tahoma">PF No.</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="50" ID="TxtpF" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,50,this)" onpaste="onlyAlphabets(event,50,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
			            </tr><tr><td><br></td></tr>
			            <tr align="left">
				            <td><b><font size="3" face="Tahoma">UAN No.</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="50" ID="TxtUAn" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,50,this)" onpaste="onlyAlphabets(event,50,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
			            </tr><tr><td><br></td></tr>
		            </tbody></table>
		            <table align="center" width="80%">
			            <tbody><tr align="right">
				            <td align="right"><asp:TextBox  size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="TxtSig" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
			            </tr><tr align="right">
				            <td align="right"><b><font size="2" face="Tahoma">Signature in full with date&nbsp;&nbsp;&nbsp;&nbsp;</font></b></td>
			            </tr>
		            </tbody></table><br>

		            <table align="center" width="80%">
			            <tbody><tr>
				            <td align="center" class="ShT ShL ShR " colspan="6"><b><font size="4" face="Arial"><u>For Office Use Only</u></font></b>
			            </td></tr><tr><td class="ShL ShR" colspan="6"><br></td></tr>
			            <tr align="left">
				            <td class="ShL"><b><font size="3" face="Arial">Name</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="TxtOfName" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
				            <td class="ShR" colspan="3"><br></td>
			            </tr><tr><td class="ShL ShR" colspan="6"><br></td></tr>
			            <tr align="left">
				            <td class="ShL"><b><font size="3" face="Arial">A/C. No</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="TxtOfAcc" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
				            <td class="ShR" colspan="3"><br></td>
			            </tr><tr><td class="ShL ShR" colspan="6"><br></td></tr>
			            <tr align="left">
				            <td class="ShL"><b><font size="3" face="Arial">Branch Code</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="TxtOfBraC" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
				            <td class="ShR" colspan="3"><br></td>
			            </tr><tr><td class="ShL ShR" colspan="6"><br></td></tr>
			            <tr align="left">
				            <td class="ShL"><b><font size="3" face="Arial">Branch Name</font></b></td><td><b><font size="4" face="Tahoma">:</font></b></td>
				            <td><asp:TextBox size="150" style="width:270px;border:0px;border-bottom: dotted 1px" maxlength="100" ID="TxtOfBraN" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,100,this)" onpaste="onlyAlphabets(event,100,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" /></td>
				            <td class="ShR" colspan="3"><br></td>
			            </tr><tr><td class="ShL ShR" colspan="6"><br></td></tr>
			            <tr>
				            <td class="ShL ShT" colspan="2" align="center"><b><font size="3" face="Arial">Noted :</font></b></td>
				            <td class="ShL ShT" colspan="2" align="center"><b><font size="3" face="Arial">Branch code &amp; Name Verified :</font></b></td>
				            <td class="ShL ShT ShR" colspan="2" align="center"><b><font size="3" face="Arial">Released for Payment :</font></b></td>
			            </tr>
			            <tr>
				            <td class="ShL ShB" colspan="2" align="center"><b><font size="3" face="Arial"></font></b></td>
				            <td class="ShL ShB" colspan="2" align="center"><b><font size="3" face="Arial"></font></b></td>
				            <td class="ShL ShB ShR" colspan="2" align="center"><b><font size="3" face="Arial"></font></b></td>
			            </tr>
			            <tr>
				            <td class="ShL ShT" colspan="2" align="center"><b><font size="3" face="Arial"><br></font></b></td>
				            <td class="ShL ShT" colspan="2" align="center"><b><font size="3" face="Arial"><br></font></b></td>
				            <td class="ShL ShT ShR" colspan="2" align="center"><b><font size="3" face="Arial"><br></font></b></td>
			            </tr>
			            <tr>
				            <td class="ShL ShB" colspan="2" align="center"><b><font size="3" face="Arial"><br></font></b></td>
				            <td class="ShL ShB" colspan="2" align="center"><b><font size="3" face="Arial"><br></font></b></td>
				            <td class="ShL ShB ShR" colspan="2" align="center"><b><font size="3" face="Arial"><br></font></b></td>
			            </tr>
			            <tr>
				            <td class="ShL ShT" colspan="2" align="center"><b><font size="3" face="Arial">Executive (Sales Admn.)</font></b></td>
				            <td class="ShL ShT" colspan="2" align="center"><b><font size="3" face="Arial">Sr. Executive Accounts</font></b></td>
				            <td class="ShL ShT ShR" colspan="2" align="center"><b><font size="3" face="Arial">Manager (Sales Admn.)</font></b></td>
			            </tr>
			            <tr>
				            <td class="ShL ShB" colspan="2" align="center"><b><font size="3" face="Arial"></font></b></td>
				            <td class="ShL ShB" colspan="2" align="center"><b><font size="3" face="Arial"></font></b></td>
				            <td class="ShL ShB ShR" colspan="2" align="center"><b><font size="3" face="Arial"></font></b></td>
			            </tr>
		            </tbody></table>

                </div>
                    </div>
                </div>
            </div>
       
		<br>
		 <div class="w-100 designation-submit-button text-center clearfix">
                                <br /><center>
                                <asp:Button ID="btnsave" runat="server" Text="Save" CssClass="savebutton" OnClick="btnsave_OnClick" OnClientClick="return Vw()"/>
                                    </center>
                            </div><br /><br />
	<asp:HiddenField ID="hidmode" runat="server" Value="" />
        <script language="Javascript"  type="text/javascript">
            function Vw() {
               <%-- alert('test123')
                var gval = document.getElementByID('<%=fromid.ClientID%>').value
             alert(gval)

             if (gval == '') {
                 alert('Enter From Department')
                 return false;
             }--%>
                var gval = document.getElementById('<%=DPC_date1.ClientID%>').value
                if (gval == '') {
                    alert('Enter Date')
                    return false;
                }
                var gval = document.getElementById('<%=TxtName.ClientID%>').value
                if (gval == '') {
                    alert('Enter Name')
                    return false;
                }
                var gval = document.getElementById('<%=TxtDesig.ClientID%>').value
                if (gval == '') {
                    alert('Enter Designation')
                    return false;
                }
                var gval = document.getElementById('<%=TxtHq.ClientID%>').value
                if (gval == '') {
                    alert('Enter Headquarter')
                    return false;
                }
                var gval = document.getElementById('<%=DPC_date2.ClientID%>').value
                if (gval == '') {
                    alert('Enter Joined On')
                    return false;
                }
                var gval = document.getElementById('<%=Txtpre.ClientID%>').value
                if (gval == '') {
                    alert('Enter In presence of')
                    return false;
                }
                var gval = document.getElementById('<%=TxtMail.ClientID%>').value
                if (gval == '') {
                    alert('Enter Mailling Address')
                    return false;
                }
                var gval = document.getElementById('<%=TxtmOB.ClientID%>').value
                if (gval == '') {
                    alert('Enter Mobile No')
                    return false;
                }
                var gval = document.getElementById('<%=TxtpF.ClientID%>').value
                if (gval == '') {
                    alert('Enter PF No')
                    return false;
                }
                var gval = document.getElementById('<%=TxtUAn.ClientID%>').value
                if (gval == '') {
                    alert('Enter UAN No')
                    return false;
                }
                var gval = document.getElementById('<%=TxtSig.ClientID%>').value
                if (gval == '') {
                    alert('Enter Signature in full with date')
                    return false;
                }
             return true;
            }
        </script>
    </form>
</body>
</html>