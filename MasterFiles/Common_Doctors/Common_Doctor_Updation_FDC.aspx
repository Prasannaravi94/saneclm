<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Common_Doctor_Updation_FDC.aspx.cs"
    Inherits="MasterFiles_Common_Doctor_Updation_FDC" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Common Doctor Updation</title>
    <style type="text/css">
        .aclass
        {
            border: 1px solid lighgray;
        }
        .aclass
        {
            width: 50%;
        }
        .aclass tr td
        {
            background: White;
            font-weight: bold;
            color: Black;
            border: 1px solid black;
            border-collapse: collapse;
        }
        .aclass th
        {
            border: 1px solid black;
            border-collapse: collapse;
            background: LightBlue;
        }
        .lbl
        {
            color: Red;
        }
        
        
        .space
        {
            padding: 6px 6px;
        }
        .sp
        {
            padding-left: 11px;
        }
        
        .style6
        {
            padding: 3px 3px;
            height: 28px;
        }
        .marRight
        {
            margin-right: 35px;
        }
        
        .boxshadow
        {
            -moz-box-shadow: 3px 3px 5px #535353;
            -webkit-box-shadow: 3px 3px 5px #535353;
            box-shadow: 3px 3px 5px #535353;
        }
        .roundbox
        {
            -moz-border-radius: 6px 6px 6px 6px;
            -webkit-border-radius: 6px;
            border-radius: 6px 6px 6px 6px;
        }
        .grd
        {
            border: 1;
            border-color: Black;
        }
        .roundbox-top
        {
            -moz-border-radius: 6px 6px 0 0;
            -webkit-border-radius: 6px 6px 0 0;
            border-radius: 6px 6px 0 0;
        }
        .roundbox-bottom
        {
            -moz-border-radius: 0 0 6px 6px;
            -webkit-border-radius: 0 0 6px 6px;
            border-radius: 0 0 6px 6px;
        }
        .gridheader, .gridheaderbig, .gridheaderleft, .gridheaderright
        {
            padding: 6px 6px 6px 6px;
            background: #003399 url(images/vertgradient.png) repeat-x;
            text-align: center;
            font-weight: bold;
            text-decoration: none;
            color: khaki;
        }
        .gridheaderleft
        {
            text-align: left;
        }
        .gridheaderright
        {
            text-align: right;
        }
        .gridheaderbig
        {
            font-size: 135%;
        }
    </style>
     <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
     <script type="text/javascript">
         function validate() {
             var txtreject = document.getElementById('<%=txtreject.ClientID %>').value;
             if (txtreject == "") {
                 alert("Please Enter the Reason");
                 document.getElementById('<%=txtreject.ClientID %>').focus();
                 return false;
             }

             if (confirm('Do you want to Reject?')) {
                 return true;
             }
             else {
                 return false;
             }
         }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {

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
                            $('#btnsubmit').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });
            $('#btnsubmit').click(function () {
                var div_code = $("#hdndivCode").val();

              
                
                var cat = $('#<%=ddlCatg.ClientID%> :selected').text();
                if (cat == "---Select---") { alert("Select Category."); $('#ddlCatg').focus(); return false; }
               
                var terr = $('#<%=ddlterr.ClientID%> :selected').text();
                if (terr == "---Select---") { alert("Select Area Cluster Name."); $('#ddlterr').focus(); return false; }


            
            });
        }); 
    </script>
</head>
<body style="background-color: White" >
    <form id="form1" runat="server">
    <div>
    <asp:HiddenField runat="server" ID="hdndivCode" />
        <br />
        <center>
            <div align="center">
                <asp:Label ID="lblHead" runat="server" Text="Listed Dr - Addition" Font-Underline="True"
                    Font-Bold="True" Font-Names="Verdana" Font-Size="11pt"></asp:Label>
                <br />
                <br />
                <asp:Label ID="LblForceName" runat="server" Font-Bold="True" ForeColor="BlueViolet"
                    Font-Names="Verdana" Font-Size="9pt"></asp:Label>
            </div>
            <br />
        </center>
        <center>
            <div class="roundbox boxshadow" style="width: 1000px; border: solid 2px steelblue;">
                <div class="gridheaderleft">
                    Doctor Details
                </div>
                <div class="boxcontenttext" style="background: White;">
                    <div id="pnlPreviewSurveyData">
                        <br />
                        <table>
                            <tr>
                                <td valign="top">
                                    <table >
                                        <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblName" SkinID="lblMand" Width="180px" runat="server">Listed Doctor Name </asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                                <asp:Label ID="lbldr" runat="server" Width="200px" Font-Bold="true" Font-Names="Verdana"
                                                    Font-Size="12px" ForeColor="Red"> </asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblArea" runat="server" SkinID="lblMand">Area Name </asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                               <asp:Label ID="lblareaName" runat="server" Width="200px" Font-Bold="true" Font-Names="Verdana"
                                                    Font-Size="12px" ForeColor="Red"> </asp:Label>
                                            </td>
                                        </tr>
                                         <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="Label5" runat="server" SkinID="lblMand">Hospital Name</asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                               <asp:Label ID="lblHosp" runat="server" Width="200px" Font-Bold="true" Font-Names="Verdana"
                                                    Font-Size="12px" ForeColor="Red"> </asp:Label>
                                            </td>
                                        </tr>
                                         <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblqum" runat="server" SkinID="lblMand">Qualification (Based on UM) </asp:Label>
                                            </td>
                                            <td>
                                                 <asp:Label ID="lblcolQ" runat="server">:</asp:Label>
                                            </td>
                                            <td class="space" align="left">
                                               <asp:Label ID="lblQua" runat="server"  Font-Bold="true" Font-Names="Verdana" Font-Size="12px" ForeColor="Red" >
                                                </asp:Label>
                                               
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="Label9" runat="server" SkinID="lblMand">Category </asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                                <asp:DropDownList ID="ddlCatg" runat="server" SkinID="ddlRequired">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblAddress" runat="server" SkinID="lblMand">Residence Address </asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblRAddr" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                    ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                             <td valign="top">
                                    <table>
                                        <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="Label4" runat="server" Width="180px"  SkinID="lblMand" Text="Gender"></asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblgender" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                    ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblMobile" runat="server" SkinID="lblMand">Mobile No </asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblMob" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                    ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="Label1" runat="server" SkinID="lblMand">Clinic Address</asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblCliAddr" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                    ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                          <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblS" runat="server" SkinID="lblMand">Speciality (Based on UM)</asp:Label>
                                            </td>
                                            <td>
                                               <asp:Label ID="lblcol" runat="server"> :</asp:Label>
                                            </td>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblSpe" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px" ForeColor="Red">
                                                    </asp:Label>
                                              
                                            </td>
                                        </tr>
                                       <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="Label14" runat="server" SkinID="lblMand">Area Cluster Name </asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                                <%--   <asp:Label ID="lblSpe" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px" ForeColor="Red">
                                                    </asp:Label>--%>
                                                <asp:DropDownList ID="ddlterr" runat="server" SkinID="ddlRequired">
                                                </asp:DropDownList>
                                            </td>
                                        </tr>
                                        <tr>
                                            <td class="space" align="left">
                                                <asp:Label ID="Label7" runat="server" SkinID="lblMand" Text="Mail ID"></asp:Label>
                                            </td>
                                            <td>
                                                :
                                            </td>
                                            <td class="space" align="left">
                                                <asp:Label ID="lblMail" runat="server" Font-Bold="true" Font-Names="Verdana" Font-Size="12px"
                                                    ForeColor="Red"></asp:Label>
                                            </td>
                                        </tr>
                                    </table>
                                </td>
                            </tr>
                        </table>
                    </div>
                </div>
            </div>
        </center>
        <br />
        <asp:Panel ID="pnl" runat="server" align="Center" Visible="false">
        </asp:Panel>
        <br />
        <center>
            <asp:Button ID="btnsubmit" runat="server" BackColor="LightBlue" Text="Send to Approve"
                Width="130px" OnClick="btnsubmit_Click"  />
        </center>
          <br />
            <center>
            <asp:Button ID="btnApprove" runat="server" BackColor="LightBlue" CssClass="BUTTON" Text="Approve - Add Lst Drs" Width="170px" OnClick="btnApprove_Click" />&nbsp;
       <asp:Button ID="btnReject" BackColor="LightBlue" runat="server" CssClass="BUTTON" Text="Reject" Width="70px" OnClick="btnReject_Click"  />
          <asp:Label ID="lblRejectReason" Text="Reject Reason : " Visible="false" SkinID="lblMand" runat="server"></asp:Label>
            &nbsp;
        <asp:TextBox ID="txtreject" runat="server" TextMode="MultiLine" BorderStyle="Solid" BorderColor="Gray" Visible="false"  Height="70px" Width="350px"></asp:TextBox>
          &nbsp
          <asp:Button ID="btnConfirmRej" BackColor="LightBlue" CssClass="BUTTON" Width="140px" runat="server" Visible="false" OnClientClick="return validate();"
                Text="Confirm Reject" OnClick="btnConfirmRej_Click"  />
      
        </center>
    </div>
    </form>
</body>
</html>
