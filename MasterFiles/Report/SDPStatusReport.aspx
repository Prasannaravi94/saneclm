<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SDPStatusReport.aspx.cs" Inherits="MIS_Reports_SDPStatusReport" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>STP View</title>
 <link type="text/css" rel="Stylesheet" href="../../css/rptMissCall.css" />
    <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>

     
 <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
        function ShowProgress() {
            setTimeout(function () {
                var modal = $('<div />');
                modal.addClass("modal");
                $('body').append(modal);
                var loading = $(".loading");
                loading.show();
                var top = Math.max($(window).height() / 2 - loading[0].offsetHeight / 2, 0);
                var left = Math.max($(window).width() / 2 - loading[0].offsetWidth / 2, 0);
                loading.css({ top: top, left: left });
            }, 200);
        }
        $('form').live("submit", function () {
            ShowProgress();
        });
    </script>
   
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
            $('#btnGo').click(function () {
                var SName = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (SName == "---Select Clear---") { alert("Select Field Force Name."); $('#ddlFieldForce').focus(); return false; }


                var sfcode = document.getElementById('<%=ddlFieldForce.ClientID%>').value;


                var sf_name = document.getElementById('<%=ddlFieldForce.ClientID%>').text;

                showModalPopUp(sfcode, SName);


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
     <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
 <script type="text/javascript">
     $(document).ready(function () {
         $(".custom-select2").select2();
     });
 </script>
 <link href="../../assets/css/select2.min.css" rel="stylesheet" />
</head>
<body>
   <form id="form1" runat="server">
 <div>
     <div id="Divid" runat="server">
     </div>
     <div class="container home-section-main-body position-relative clearfix">
         <div class="row justify-content-center">
             <div class="col-lg-5">
                 <h2 class="text-center">STP Status</h2>

                 <div class="designation-area clearfix">
                     <div class="single-des clearfix">
                         <asp:Label ID="lblFF" runat="server" Text="Filed Force Name" CssClass="label"></asp:Label>
                        
                         <asp:DropDownList ID="ddlFieldForce" runat="server" Width="100%" CssClass="custom-select2 nice-select">
                             <%--     <asp:ListItem Selected="True">---Select---</asp:ListItem>--%>
                         </asp:DropDownList>
                         
                     </div>


                     

                 </div>

                 <div class="w-100 designation-submit-button text-center clearfix">
                     <br />
                      <asp:Button ID="btnGo" runat="server" Text="View" CssClass="savebutton" OnClick="btnGo_Click"/>
                 </div>
               
       <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
        
          <br />

              <div class="row justify-content-center">
                <asp:Table ID="tbl" runat="server" BorderStyle="Solid" BorderWidth="1" GridLines="Both"
                    Width="700px">
                </asp:Table>
                <asp:Label ID="lblNoRecord" runat="server" Width="80%" ForeColor="Black" BackColor="AliceBlue" Visible="false" Height="20px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True">No Records Found</asp:Label>
                <asp:GridView ID="GrdFixation_Geo" runat="server" Width="700px" HorizontalAlign="Center"
                AutoGenerateColumns="true"  EmptyDataText="No Records Found" GridLines="Both" OnRowDataBound="GrdFixation_Geo_RowDataBound"
                CssClass="mGrid"  ShowFooter="false" AlternatingRowStyle-CssClass="alt"  ShowHeader="True">
                <FooterStyle HorizontalAlign="Center" />
                    <HeaderStyle Font-Bold="True" />
                <Columns> 
                         <%--   <asp:BoundField DataField="Emp Code" HeaderText="Emp Code" />
                <asp:BoundField DataField="Fieldforce Name" HeaderText="Fieldforce Name" />
                <asp:BoundField DataField="HQ" HeaderText="HQ" />
                <asp:BoundField DataField="Designition" HeaderText="Designation" />
                <asp:BoundField DataField="Active_Flag" HeaderText="Active Flag" />--%>
                </Columns>
                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                    VerticalAlign="Middle" />
            </asp:GridView>
            </div>
            <br />
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../../Images/loader.gif" alt="" />
            </div>

            </div>
            </div>
            </div>

         </div>
    </form>
</body>
</html>
