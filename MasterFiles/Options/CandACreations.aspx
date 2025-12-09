<%@ Page Language="C#" AutoEventWireup="true" CodeFile="CandACreations.aspx.cs"
    Inherits="MasterFiles_Options_CandACreations" %>
<%@ Register Src="~/UserControl/pnlMenu.ascx" TagName="Menu3" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu4" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>CA Creation</title>
    <%--    <link type="text/css" rel="stylesheet" href="../../../css/style.css" />--%>
    <%-- <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />--%>
    <link href="../../../JScript/BootStrap/dist/css/jquerysctipttop.css" rel="stylesheet" type="text/css" />
    <link href="../../../JScript/BootStrap/dist/css/ServiceCSS.css" rel="stylesheet" type="text/css" />
    <!--<link href="../../../JScript/ModelPopUpCSS.css" rel="stylesheet" type="text/css" />-->
    <script src="../../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../JsFiles/common_form_1.js"></script>
       
    <link href="/assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
    <script type="text/javascript">
        function validclear() {
            if (confirm('Do you want to clear?') == false) {
                return false;
            }
            return true
        }
        function validsav() {
            var val_get = document.getElementById('<%=txtcaname.ClientID%>')
            if (val_get.value.trim() == '') {
                alert('Enter C&A Name');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=txtcode.ClientID%>')
            if (val_get.value.trim() == '') {
                alert('Enter CA Code');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=txtaddr1.ClientID%>')
            if (val_get.value.trim() == '') {
                alert('Enter Address1');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=txtaddr2.ClientID%>')
            if (val_get.value.trim() == '') {
                alert('Enter Address2');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=txtcity.ClientID%>')
            if (val_get.value.trim() == '') {
                alert('Enter City');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=ddlstate.ClientID%>')
            if (val_get.value == '0' || val_get.value == '') {
                alert('Select State Name');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=ddltype.ClientID%>')
            if (val_get.value == '') {
                alert('Select Type');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=txtpincode.ClientID%>')
            if (val_get.value.trim() == '') {
                alert('Enter Pin Code');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=txtfax.ClientID%>')
            if (val_get.value.trim() == '') {
                alert('Enter Fax NO');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=txtphno.ClientID%>')
            if (val_get.value.trim() == '') {
                alert('Enter Phone No');
                val_get.focus();
                return false;
            }
            val_get = document.getElementById('<%=txtmob.ClientID%>')
            if (val_get.value.trim() == '') {
                alert('Enter Mobile No');
                val_get.focus();
                return false;
            }
            if (confirm('Do you want to save?') == false) {
                return false;
            }
            return true
        }
   </script>
 
  
</head>
<body ondblclick="printout()">
    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server">
            </div>

            <div class="w-100 designation-submit-button text-center clearfix">
                            <asp:Button ID="btnView" runat="server" Text="View" CssClass="savebutton"
                                Width="60px" Height="25px" OnClick="btnView_Click" />
                           <asp:HiddenField ID="HiddenField1" runat="server" />
                <asp:HiddenField ID="hpCA_Sl_No" runat="server" />
                        </div>

            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
 
                       
                         <div>
                            <p><center><asp:Label ID="lblstr" runat="server" Text="C&A MASTER - ENTRY"></asp:Label></center></p>
                        </div>
                        <div class="single-des clearfix" runat="server">
                            <asp:Label ID="Label1" runat="server" CssClass="label" Text="C&A Name * "></asp:Label><br />
                                <asp:TextBox size="150" style="width:270px;" maxlength="25" ID="txtcaname" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,25,this)" onpaste="onlyAlphabets(event,25,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" />
                        </div>
                        <div class="single-des clearfix" runat="server">
                            <asp:Label ID="Label2" runat="server" CssClass="label" Text="CA Code * "></asp:Label><br />
                                <asp:TextBox size="150" style="width:270px;" maxlength="10" ID="txtcode" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,10,this)" onpaste="onlyAlphabets(event,10,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" />
                        </div>
                         <div class="single-des clearfix" runat="server">
                            <asp:Label ID="txtaddress1" runat="server" CssClass="label" Text="Address1 * "></asp:Label><br />
                                <asp:TextBox size="150" style="width:370px;" maxlength="350" ID="txtaddr1" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,350,this)" onpaste="onlyAlphabets(event,350,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" />
                        </div>
                         <div class="single-des clearfix" runat="server">
                            <asp:Label ID="txtaddress2" runat="server" CssClass="label" Text="Address2 * "></asp:Label><br />
                                <asp:TextBox size="150" style="width:370px;" maxlength="350" ID="txtaddr2" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,350,this)" onpaste="onlyAlphabets(event,350,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" />
                        </div>
                         <div class="single-des clearfix" runat="server">
                            <asp:Label ID="Label3" runat="server" CssClass="label" Text="City * "></asp:Label><br />
                                <asp:TextBox size="150" style="width:270px;" maxlength="25" ID="txtcity" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,25,this)" onpaste="onlyAlphabets(event,25,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" />
                        </div>
                        <div class="single-des clearfix" runat="server">
                            <asp:Label ID="lblstate" runat="server" CssClass="label" Text="State Name * "></asp:Label><br />
                            <asp:DropDownList ID="ddlstate" CssClass="custom-select2 nice-select" runat="server" SkinID="ddlRequired" Width="300px"  >
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                                <div style="float: left; width: 45%">
                                    <asp:Label ID="lblFMonth" runat="server" CssClass="label" Text="Type :- * "></asp:Label>
                                    <asp:DropDownList ID="ddltype" runat="server" CssClass="nice-select">
                                        <asp:ListItem Value="CA" Text="CA"></asp:ListItem>
                                        <asp:ListItem Value="HO" Text="HO"></asp:ListItem>
                                        <asp:ListItem Value="SS" Text="SS"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                                
                            </div>
                         <div class="single-des clearfix" runat="server">
                            <asp:Label ID="Label4" runat="server" CssClass="label" Text="Pin Code * "></asp:Label><br />
                                <asp:TextBox size="150" style="width:270px;" maxlength="6" ID="txtpincode" runat="server" onkeypress="return isNumberKey(event,this)" onkeydown="onlyNumbers(event,10)" onpaste="onlyNumbers(event,10)" onDrag="return false" onDrop="return false" autocomplete=off onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" />
                        </div>
                        <div class="single-des clearfix" runat="server">
                            <asp:Label ID="Label5" runat="server" CssClass="label" Text="Fax No * "></asp:Label><br />
                                <asp:TextBox size="150" style="width:270px;" maxlength="25" ID="txtfax" runat="server" onkeypress="AlphaNumeric_NoSpecialChars_New_Fax(event)" onkeydown="onlyAlphabets(event,25,this)" onpaste="return false" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" />
                        </div>
                        <div class="single-des clearfix" runat="server">
                            <asp:Label ID="Label6" runat="server" CssClass="label" Text="Phone No * "></asp:Label><br />
                                <asp:TextBox size="150" style="width:270px;" maxlength="15" ID="txtphno" runat="server" onkeypress="return isNumberKey(event,this)" onkeydown="onlyNumbers(event,15)" onpaste="onlyNumbers(event,15)" onDrag="return false" onDrop="return false" autocomplete=off onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" />
                        </div>
                         <div class="single-des clearfix" runat="server">
                            <asp:Label ID="Label7" runat="server" CssClass="label" Text="Mobile No * "></asp:Label><br />
                                <asp:TextBox size="150" style="width:270px;" maxlength="15" ID="txtmob" runat="server" onkeypress="return isNumberKey(event,this)" onkeydown="onlyNumbers(event,15)" onpaste="onlyNumbers(event,15)" onDrag="return false" onDrop="return false" autocomplete=off onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" Text="" isdatepicker="true" />
                        </div>
                         
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="savebutton"
                                Width="60px" Height="25px" OnClick="btnSave_Click" OnClientClick="return validsav()" />
                            <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="savebutton"
                                Width="60px" Height="25px" OnClick="btnClear_Click"  OnClientClick="return validclear()" />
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
       
    </form>
</body>
</html>
