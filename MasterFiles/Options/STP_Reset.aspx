<%@ Page Language="C#" AutoEventWireup="true" CodeFile="STP_Reset.aspx.cs" Inherits="MasterFiles_Options_STP_Reset" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>STP-Reset</title>
     <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
     <%-- <link type="text/css" rel="Stylesheet" href="../../css/style.css" />--%>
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

          });
    </script>
     <script type="text/javascript">
         $(function () {
             var $txt = $('input[id$=txtNew]');
             var $ddl = $('select[id$=ddlFieldForce]');
             var $items = $('select[id$=ddlFieldForce] option');

             $txt.keyup(function () {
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
    <script type="text/javascript">
        $(document).ready(function () {
            $('#btnreset').click(function () {

                if (confirm('Do you want to Re-Process?')) {
                   
                }
                else {
                    return false;
                }
            });
        });
                            
                            
    
    </script>

     <script type = "text/javascript">
         function checkAll(objRef) {
             var GridView = objRef.parentNode.parentNode.parentNode;
             var inputList = GridView.getElementsByTagName("input");
             for (var i = 0; i < inputList.length; i++) {
                 //Get the Cell To find out ColumnIndex
                 var row = inputList[i].parentNode.parentNode;
                 if (inputList[i].type == "checkbox" && objRef != inputList[i]) {
                     if (objRef.checked) {

                         inputList[i].checked = true;
                     }
                     else {

                         inputList[i].checked = false;
                     }
                 }
             }
         }
</script> 
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <ucl:Menu ID ="menu1" runat ="server" />
        <br/>
         <center>

         <table >
          <tr>
           <td  align="left" class="stylespc">
                  <asp:RadioButtonList ID="rdostp" runat="server" OnSelectedIndexChanged="rdostp_indexchanged" AutoPostBack="true" >
                  <asp:ListItem Value="1" Text="Reset for Existing"></asp:ListItem>
                  <asp:ListItem Value="2" Text="Reset for Listeddr Addition / Deactivation"></asp:ListItem>
               
                  </asp:RadioButtonList>
                  </td>
          </tr>
         </table>
         <center>
    
    <%-- <table width="50%" align="center" runat="server" id="tblfield" style="display:none">
      <tr style="height:25px">
                <td align="left" class="stylespc">
                    <asp:Label ID="lblFF" runat="server" Text="FieldForce Name" SkinID="lblMand"></asp:Label>     
                    </td>
                    <td align="left" class="stylespc">   
                    <asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA"
            ToolTip="Enter Text Here"></asp:TextBox>         
                    <asp:DropDownList ID="ddlFieldForce" runat="server" SkinID="ddlRequired" Width="300px">
                   
                    </asp:DropDownList>
                       <asp:DropDownList ID="ddlSF" runat="server" Visible="false" SkinID="ddlRequired"></asp:DropDownList>
                  
                </td>
                
            </tr>  
               
            
     
     </table>--%>
     </center>
      </center><br/>
        <center>
        <div runat="server" id="grdvalue">
            <asp:GridView ID="grdreset" runat="server" Width="85%" HorizontalAlign="Center" 
                        AutoGenerateColumns="false"  EmptyDataText="No Records Found"   
                        GridLines="None" CssClass="mGrid" PagerStyle-CssClass="pgr" AlternatingRowStyle-CssClass="alt"
                        >
                        <HeaderStyle Font-Bold="False" />
                        <SelectedRowStyle BackColor="BurlyWood"/>
                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                        <Columns>   
                       <asp:TemplateField HeaderText="S.No" HeaderStyle-Width="20px" ItemStyle-HorizontalAlign="Left" HeaderStyle-ForeColor="White">
                            <ItemTemplate>
                                <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                            </ItemTemplate>
                        </asp:TemplateField>    

                         <asp:TemplateField HeaderText="" HeaderStyle-Width="100px" ItemStyle-HorizontalAlign="Center" HeaderStyle-ForeColor="White">
                          <HeaderTemplate >
                             <asp:CheckBox ID="chkAll" Text="Reset All" runat="server" onclick = "checkAll(this);" />
                           </HeaderTemplate>
                            <ItemTemplate>                            
                                <asp:CheckBox ID="chkRelease" runat="server" />
                            </ItemTemplate>
                        </asp:TemplateField>    
                        
                           <asp:TemplateField HeaderText="Sf Code" Visible="false">
                                <ItemTemplate>
                                   
                                    <asp:Label ID="lblsf_code" runat="server" Text='<%#Eval("Sf_Code")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                                        
                <asp:TemplateField HeaderText="Employee Id" HeaderStyle-Width="100px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblsf_emp_id" runat="server" Text='<%# Eval("sf_emp_id") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                           
                            <asp:TemplateField HeaderText="FieldForce Name" HeaderStyle-Width="210px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                   
                                    <asp:Label ID="lblSfName" runat="server" Text='<%#Eval("Sf_Name")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="HQ" HeaderStyle-Width="180px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblHQ" runat="server" Text='<%# Eval("Sf_HQ") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                               <asp:TemplateField HeaderText="Designation" HeaderStyle-Width="100px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblDesi" runat="server" Text='<%# Eval("sf_Designation_Short_Name") %>'></asp:Label>
                                </ItemTemplate>
              </asp:TemplateField>

                <asp:TemplateField HeaderText="Total Dr" HeaderStyle-Width="100px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lbltot_dr" runat="server" Text='<%# Eval("tot_dr") %>'></asp:Label>
                                </ItemTemplate>
              </asp:TemplateField>

                   <asp:TemplateField HeaderText="STP Selected Dr" HeaderStyle-Width="100px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblSTP_Dr" runat="server" Text='<%# Eval("STP_Dr") %>'></asp:Label>
                                </ItemTemplate>
              </asp:TemplateField>

                <asp:TemplateField HeaderText="Dr Added" HeaderStyle-Width="100px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblDr_add" runat="server" Text='<%# Eval("Dr_add") %>'></asp:Label>
                                </ItemTemplate>
              </asp:TemplateField>

                 <asp:TemplateField HeaderText="Dr Deactivate" HeaderStyle-Width="100px" HeaderStyle-ForeColor="White">
                                <ItemTemplate>
                                    <asp:Label ID="lblDr_Deact" runat="server" Text='<%# Eval("Dr_Deact") %>'></asp:Label>
                                </ItemTemplate>
              </asp:TemplateField>


                        </Columns>
                           <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle"  />
                    </asp:GridView>
                    </div>
            </center>
        <br/>
        <center>
            <table>
                <tr>
                    <td>
                        <asp:Button ID="btnreset"  runat="server"  Width="120px" Height="25px" Text="Re Process-STP"
                           CssClass="savebutton"  onclick="btnreset_Click"  />
                        </td>
                    </tr>
                </table>
            </center>
    </div>

   
    </form>
     <script type="text/javascript">
        // $('#rdostp input').click(function () {
             //var value = $("#rdostp").find('input[type=radio]:checked').val();
           //  if (value == "1") {
//                 document.getElementById("tblfield").style.display = "block";
                // document.getElementById("btnreset").style.display = "block";
                // document.getElementById("grdvalue").style.display = "none";
            // }
             //else {
                 //document.getElementById("tblfield").style.display = "none";
                 //document.getElementById("btnreset").style.display = "block";
                 //document.getElementById("grdvalue").style.display = "block";
             //}
             

         //});
    
    </script>
</body>
</html>
