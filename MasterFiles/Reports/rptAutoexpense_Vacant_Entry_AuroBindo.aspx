<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rptAutoexpense_Vacant_Entry_AuroBindo.aspx.cs"
    Inherits="MasterFiles_Subdiv_Salesforcewise" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Old/Resigned Expense Submission</title>
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
   
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">

        var popUpObj;
        function showModalPopUp(sfcode, fmon, fyr) {
            popUpObj = window.open("RptAutoExpense_Vacant_AuroBindo.aspx?sf_code=" + sfcode + "&mon=" + fmon + "&year=" + fyr,
    "ModalPopUp",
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
        }

            </script>

 <script type="text/javascript">
        $(document).ready(function () {
            // $('input:text:first').focus();
            $('input:text').bind("keydown", function (e) {
                var n = $("input:text").length;
                if (e.which == 13) { //Enter key
                    e.preventDefault(); //to skip default behavior of the enter key
                    var curIndex = $('input:text').index(this);

                    if ($('input:text')[curIndex].value == '') {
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
            $('#btnSF').click(function () {
                var Prod = $('#<%=ddlSubdiv.ClientID%> :selected').text();
                if (Prod == "---Select---") { alert("Select Salesforce Name."); $('#ddlSubdiv').focus(); return false; }
            });
            $('#btnSubmit').click(function () {



                var Month = $('#<%=monthId.ClientID%> :selected').text();
                if (Month == "  Select Month  ") { alert("Select Month."); $('#monthId').focus(); return false; }

                var year = $('#<%=yearID.ClientID%> :selected').text();
                             if (year == "  Select Year  ") { alert("Select Year."); $('#yearID').focus(); return false; }

                             var ddlMonth = document.getElementById('<%=monthId.ClientID%>').value;

                             var ddlYear = document.getElementById('<%=yearID.ClientID%>').value;
                               

                                var sf_code = document.getElementById('<%=ddlSubdiv.ClientID%>').value;

                                //alert('hi');
                                //alert(ddlMonth);
                                //alert(ddlYear);

                                    showModalPopUp(sf_code, ddlMonth, ddlYear);


            });
        });
    </script>

<script type="text/javascript" language="javascript">
         $(document).ready(function () {
             $("#testImg").hide();
             $('#linkcheck').click(function () {
                 window.setTimeout(function () {
                     $("#testImg").show();
                 }, 500);
             })
         });
               
</script> 
 <script type="text/javascript">

 
             // LoadModalDiv();
      
     $(function () {
         var $txt = $('input[id$=txtNew]');
         var $ddl = $('select[id$=ddlSubdiv]');
         var $items = $('select[id$=ddlSubdiv] option');

         $txt.on('keyup', function () {
             searchDdl($txt.val());
         });

         function searchDdl(item) {
             $ddl.empty();
             var exp = new RegExp(item, "i");
             var arr = $.grep($items,
                    function (n) {
                        return exp.test($(n).text());
                    });

             if (arr.length > 0) {
                 countItemsFound(arr.length);
                 $.each(arr, function () {
                     $ddl.append(this);
                     $ddl.get(0).selectedIndex = 0;
                 }
                    );
             }
             else {
                 countItemsFound(arr.length);
                 $ddl.append("<option>No Items Found</option>");
             }
         }

         function countItemsFound(num) {
             $("#para").empty();
             if ($txt.val().length) {
                 $("#para").html(num + " items found");
             }

         }
     });
     
    
        
        
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div id="Divid" runat="server"></div>
        <br />
        <center>
            <table>
           
                <tr>
                
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblSubdiv" runat="server" SkinID="lblMand" Text="FieldForce Name"></asp:Label>
                    </td>
                     <td align="left" class="stylespc">
	<asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA" Visible="false"
            ToolTip="Enter Text Here"></asp:TextBox>
            <asp:LinkButton ID="linkcheck" runat="server" 
                            onclick="linkcheck_Click">
                          <img src="../../../Images/Selective_Mgr.png" />
					</asp:LinkButton>
                        <asp:DropDownList ID="ddlSubdiv" SkinID="ddlRequired" runat="server" Visible="false">
                        </asp:DropDownList>

                     
                    </td>
	                   <td>
                    
                          <div id="testImg">
                          <img id="Img1" alt="" src="~/Images/loading/loading19.gif" style="height:20px;" runat="server" /><span
                            style="font-family: Verdana; color: Red; font-weight: bold; ">Loading Please Wait...</span>
                           </div>
                    </td>
                     
					
                   <td><asp:Button ID="btnSF" runat="server" Width="30px" Height="25px" Text="Go" CssClass="BUTTON" Visible="false"
                OnClick="btnSF_Click" /></td>
                </tr>
            </table>
            <div id="MnthId" runat="server" Visible="false" >
             <table>
             <tr>
          
             <td align="left"   id="stdt" runat="server"></td>
             
             </tr>
             <tr>
<td align="center"  id="enddt" runat="server"></td>
             </tr>
                <tr>
                   
                   <td>
                     <asp:GridView ID="ExpSubmitgrdvw" runat="server" Width="40%" Font-Name="Verdana"  Font-Size="8pt" 
            
            HeaderStyle-ForeColor="black" HorizontalAlign="Center"
                                AutoGenerateColumns="false" EmptyDataText="No Records Found" GridLines="None"
                                PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt">
                                <HeaderStyle Font-Bold="true" Wrap="false" />
                                <PagerStyle CssClass="pgr"></PagerStyle>
                                <SelectedRowStyle BackColor="BurlyWood" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="Month(submitted)" ItemStyle-HorizontalAlign="Left">
                                        <ControlStyle ></ControlStyle>
                                        <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="#9AA3A9" HorizontalAlign="center" Wrap="false">
                                        </ItemStyle>
                                        <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="#9AA3A9"></HeaderStyle>
                                        <ItemTemplate>
                                           
                                            <asp:Label ID="lblmnthyr" runat="server" Text='<%# Bind("mn_Name") %>'></asp:Label>
                                            
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                   
                               </Columns>
                                
                                <EmptyDataRowStyle ForeColor="#9AA3A9" Height="5px" BorderColor="#9AA3A9"
                                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                    VerticalAlign="Middle" />
                            </asp:GridView>
                   </td>
                   <td>
                     <asp:GridView ID="ExpNotSubmitgrdvw" runat="server" Width="40%" Font-Name="Verdana"  Font-Size="8pt" 
            
            HeaderStyle-ForeColor="black" HorizontalAlign="Center"
                                AutoGenerateColumns="false" EmptyDataText="No Records Found" GridLines="None"
                                PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt">
                                <HeaderStyle Font-Bold="true" Wrap="false" />
                                <PagerStyle CssClass="pgr"></PagerStyle>
                                <SelectedRowStyle BackColor="BurlyWood" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="Month(Not Submitted)" ItemStyle-HorizontalAlign="Left">
                                        <ControlStyle ></ControlStyle>
                                        <ItemStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="#9AA3A9" HorizontalAlign="center" Wrap="false">
                                        </ItemStyle>
                                        <HeaderStyle BorderStyle="Solid" BorderWidth="1px" BorderColor="#9AA3A9"></HeaderStyle>
                                        <ItemTemplate>
                                           
                                            <asp:Label ID="lblmnthName" runat="server" Text='<%# Bind("mn_Name") %>'></asp:Label>
                                            
                                        </ItemTemplate>
                                    </asp:TemplateField>

                                   
                               </Columns>
                                
                                <EmptyDataRowStyle ForeColor="#9AA3A9" Height="5px" BorderColor="#9AA3A9"
                                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                    VerticalAlign="Middle" />
                            </asp:GridView>
                   </td>
	
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblMonth" runat="server" SkinID="lblMand" Text="Month"></asp:Label>
                    </td>
                    <td align="left" class="stylespc"><asp:dropdownlist ID="monthId" runat="server"></asp:dropdownlist></td>
                      <td align="left" class="stylespc">
                        <asp:Label ID="lblYr" runat="server" SkinID="lblMand" Text="Year"></asp:Label>
                    </td> 
                    <td align="left" class="stylespc"><asp:DropDownList ID="yearID" runat="server"></asp:DropDownList></td>
                    <td>&nbsp;&nbsp;&nbsp;</td>
					<td align="left" class="stylespc">
                        
                    </td>
                   <td><asp:Button ID="btnSubmit" runat="server" Width="30px" Height="25px" Text="Go" CssClass="BUTTON" Visible="true"/></td>
                </tr>
            </table>
            </div>
        </center>
        <br />
      
        
    </div>
    </form>
</body>
</html>
