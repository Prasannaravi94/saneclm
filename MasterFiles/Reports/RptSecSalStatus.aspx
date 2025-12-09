<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RptSecSalStatus.aspx.cs" Inherits="MasterFiles_Reports_RptSecSalStatus" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Secondary Sales Status Report</title>
    <style type="text/css">
        .padding {
            padding: 3px;
        }

        .chkboxLocation label {
            padding-left: 5px;
        }

        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }
    </style>
      
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>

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

              $('#btnSubmit').click(function () {

            var Name = $('#<%=ddlFieldForce.ClientID%> :selected').text();
            if (Name == "---Select---") { alert("Select Fieldforce Name."); $('#ddlFieldForce').focus(); return false; }
            var Year = $('#<%=ddlYear.ClientID%> :selected').text();
            if (Year == "---Select---") { alert("Select Year."); $('#ddlYear').focus(); return false; }
            var Month = $('#<%=ddlMonth.ClientID%> :selected').text();
            if (Month == "---Select---") { alert("Select Month."); $('#ddlMonth').focus(); return false; }

            var sf_Code = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
            var Year1 = document.getElementById('<%=ddlYear.ClientID%>').value;
            var Month1 = document.getElementById('<%=ddlMonth.ClientID%>').value;

         var div_code = "";
                var sf_type = '<%=Session["sf_type"] %>';

                if (sf_type == 1 || sf_type == 2) {
                    div_code = '<%=Session["div_code"] %>';
				}
				else {
				    div_code = '<%=Session["div_code"] %>';
				    if (div_code.includes(",")) {
				        div_code = div_code.substring(0, div_code.length - 1)
				    }
				}
                  //showModalPopUp(sf_Code, Month1, Year1, Name,div_code);
               var StockCheck1 = 0;
                var tURL = 'RptSecSalStatus_View.aspx?sf_code=' + sf_Code + '&sf_name=' + Name + '&div_code=' + div_code + '&FMonth=' + Month1 + '&Fyear=' + Year1+ '&StockCheck1=' + StockCheck1;

                var x = screen.width;
                var y = screen.height;
                x = x - 250;
                y = y - 200;
                newsarticle = eval('window.open (tURL,"Result","location=no,memubar=no,Height=' + y + ',Width=' + x + ',resizable=no,scrollbars=yes,titlebar=no,toolbar=no,Left=0,top=0")');
                newsarticle.focus();
                return false;
                
           
        });
        });
    </script>
     
    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />

    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
     <link rel="stylesheet" href="//cdn.jsdelivr.net/npm/select2@4.0.13/dist/css/select2.min.css"/>
        <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
        <script type="text/javascript" src="//cdn.jsdelivr.net/npm/select2@4.0.13/dist/js/select2.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            //$(".custom-select2").select2();
            $("#ddlFieldForce").select2();
        });
    </script>
    <script language="javascript" type="text/javascript">
        function btnclick()
        {
		//document.getElementById('testImg').style.display=''
		document.getElementById('testImg').style.display = 'none'
            return true;
        } function hidediv() {
            document.getElementById('testImg').style.display = 'none'
            return true;
        }
    </script>
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.5.1/jquery.min.js"></script>

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server">
            </div>
           
    <br />
    <center>
          <table style="width:50%" border="0">
               <tr height="50px">
                   <td align="center" style="width: 100%" colspan="3">
                                    <span id="ctl04_lblHeading" class="under" style="color:#8A2EE6;font-family:Verdana;font-weight:bold;text-transform: capitalize; font-size: 14px; text-align: center;">Secondary Sales Status Report</span>
                                </td>
               </tr>
              
                <tr>
                    <td align="left" class="stylespc" style="width:20%">
                        <asp:Label ID="lblFilter" runat="server" Text="Filed Force Name" SkinID="lblMand"></asp:Label>
                    </td>
                      <td align="left" class="stylespc" style="width:80%" colspan="2">
               <asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA" Visible="false"
            ToolTip="Enter Text Here"></asp:TextBox>
          <%--  <asp:LinkButton ID="linkcheck" runat="server" 
                            onclick="linkcheck_Click">
                          <img src="../../Images/Selective_Mgr.png" />
                            </asp:LinkButton>--%>
                    <asp:DropDownList ID="ddlFieldForce" runat="server" SkinID="ddlRequired" Width="400px" ></asp:DropDownList>
                    <asp:DropDownList ID="ddlSF" runat="server" Visible="false" SkinID="ddlRequired"></asp:DropDownList>

                </td>
                 <td>
                    
                          <div id="testImg" style="display:none" runat="server">
                                            <img id="Img1" alt="" src="~/Images/loading/loading19.gif" style="height:20px;" runat="server" /><span
                                                style="font-family: Verdana; color: Red; font-weight: bold; ">Loading Please Wait...</span>
                           </div>
                    </td>
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblMoth" runat="server" Text="Month" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc" style="width:30%">
                        <asp:DropDownList ID="ddlMonth" runat="server" SkinID="ddlRequired">
                            <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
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
                        
                    </td>
                    <td>&nbsp;</td>
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                      <asp:Label ID="lblToYear" runat="server" Text="Year" SkinID="lblMand"></asp:Label>
                    </td>
                 <td align="left" class="stylespc">                      
                     
                        <asp:DropDownList ID="ddlYear" runat="server" Width="80px" SkinID="ddlRequired">
                            <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                    <td><div id="iddiv" style="display:none">
                    <asp:Label ID="lblload" runat="server" Font-Bold="true" ForeColor="Red" Text="DownLoading....Please wait"></asp:Label>
                        </div></td>
                </tr>
                <tr><td>&nbsp;</td></tr>
                  <tr>
                       <td colspan="2" align="right"><asp:Button ID="btnSubmit"  runat="server" Width="70px" Height="35px" Text="View" 
                BackColor="LightBlue"  /></td><td align="center">
                                   <asp:LinkButton id="linkdownload" Text="Download Excel" OnClientClick="GetSecSalStusVw(); return false" runat="server"/>
                    <asp:LinkButton id="btndownload" Text="Download Excel" OnClientClick="return btnclick()" OnClick="btndownload_onclick" runat="server" Visible="false"/>
                    
                                              </td>
                  </tr>
                
            </table>
 
        <div id="result"></div>
        </center>
    </div>
 <script type="text/javascript">
        function GetSecSalStusVw() {
            document.getElementById('<%=linkdownload.ClientID%>').style.display = 'none'
            document.getElementById('iddiv').style.display = 'block'
            var sf = document.getElementById('<%=ddlFieldForce.ClientID%>').value
            var mon = document.getElementById('<%=ddlMonth.ClientID%>').value
            var yr = document.getElementById('<%=ddlYear.ClientID%>').value
            document.getElementById('<%=lblload.ClientID%>').innerHTML = 'DownLoading....Please wait'
            var ddlfield_text = $("#ddlFieldForce option:selected").text();
            var mon_text = $("#ddlMonth option:selected").text();
            var yr_text = $("#ddlYear option:selected").text();
            var div ='<%=div_code%>'
            $.ajax({
                type: "POST",
                url: "RptSecSalStatus.aspx/GetSecSalStus",
                data: JSON.stringify({ sfcode: sf, mon: mon, yr: yr, div: div }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    //alert('test123')
                    //$("#result").html("Server Time: " + response.d);
                    // Convert base64 string to blob
                    if (response.d == 'Error')
                    {
                        document.getElementById('<%=lblload.ClientID%>').innerHTML = 'Download Failed'
                        document.getElementById('<%=linkdownload.ClientID%>').style.display = 'block'
                    }
                    else{
                    var binaryString = window.atob(response.d);
                    var binaryLen = binaryString.length;
                    var bytes = new Uint8Array(binaryLen);
                    for (var i = 0; i < binaryLen; i++) {
                        var ascii = binaryString.charCodeAt(i);
                        bytes[i] = ascii;
                    }

                    // Create blob object
                    var blob = new Blob([bytes], { type: "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet" });

                    // Create download link and trigger download
                    var link = document.createElement("a");
                    link.href = window.URL.createObjectURL(blob);
                    link.download = ddlfield_text + "_" + mon_text + "_" +yr_text+"_.xlsx";
                    link.click();
                    document.getElementById('<%=lblload.ClientID%>').innerHTML = 'Download Completed'
                    document.getElementById('<%=linkdownload.ClientID%>').style.display = 'block'
                    }
                },
                failure: function (response) {
                    //alert("Error: " + response.d);
                    //alert("Failed to export data.");
                    document.getElementById('<%=lblload.ClientID%>').innerHTML = 'Download Failed'
                    document.getElementById('<%=linkdownload.ClientID%>').style.display = 'block'
                }
            });
        }
    </script>
<script language="javascript">
        //alert('tesst')
        document.getElementById('testImg').style.display = 'none'
</script>
        <script src="//ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
        <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
        </form>
</body>
</html>
