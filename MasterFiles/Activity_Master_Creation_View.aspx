<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Activity_Master_Creation_View.aspx.cs"
    Inherits="MasterFiles_Activity_Master_Creation_View" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu2" TagPrefix="ucl3" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl1" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title></title>
    <style type="text/css">
        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }
    </style>

    <script type="text/javascript">
        function onlyNumbersnw(event) {
            //            var charCode = (event.which) ? event.which : event.keyCode
            //              if (charCode > 31 && (charCode < 48 || charCode > 57))
            //            // if (charCode > 31 && (charCode < 48 || charCode > 57 || charCode > 96 || charCode < 105))
            //              
            //                return false;



            //var charCode = (event.which) ? event.which : event.keyCode
            //if (charCode == 190) {  //190 --> Dot(.)
            //    return true
            //}
            //var key = Number(event.key) //Numbers only Access
            //if (isNaN(key) || event.key === null) {
            //    console.log("is not numeric")
            //    return false;
            //}
            //else {
            //    console.log("is numeric")
            //    return true;
            //}
        }
    </script>



    <%--<link href="//netdna.bootstrapcdn.com/bootstrap/3.2.0/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />--%>

    <link href="//netdna.bootstrapcdn.com/bootstrap/3.2.0/css/bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />

    <link type="text/css" rel="stylesheet" href="../css/style.css" />
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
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
            function blinker() {
                $('.blink_me').fadeOut(500);
                $('.blink_me').fadeIn(500);
            }
            setInterval(blinker, 1000);
        });
    </script>

    <script src="http://code.jquery.com/jquery-1.8.2.js" type="text/javascript"></script>
    <link type="text/css" rel="stylesheet" href="../../css/Grid.css" />
    <link type="text/css" rel="Stylesheet" href="../../css/style.css" />
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script src="https://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="https://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />
    <script type="text/javascript" language="javascript">
        var today = new Date();
        var lastDate = new Date(today.getFullYear(), today.getMonth(0) - 1, 31);
        var year = today.getFullYear() - 1;


        var dd = today.getDate();
        var mm = today.getMonth() + 01; //January is 0!
        var yyyy = today.getFullYear();

        var j = jQuery.noConflict();
        j(document).ready(function () {
            j('.DOBDate').datepicker
            ({
               // minDate: dd + '/' + mm + '/' + yyyy,
                //                minDate: new Date(year, 11, 1),
                //                maxDate: new Date(year, 11, 31),

                dateFormat: 'dd/mm/yy'
                //                yearRange: "2010:2017",
            });

            j('.DOBfROMDate').datepicker
            ({
                //                minDate: new Date(year, 11, 1),
                //                maxDate: new Date(year, 11, 31),

                dateFormat: 'dd/mm/yy'
                //                yearRange: "2010:2017",
            });
        });              
    </script>

   

</head>
<body>

    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server">
            </div>


            <center>
                <table>
                    <tr>
                        <td align="center" style="color: #8A2EE6; font-family: Verdana; font-weight: bold; text-transform: capitalize; font-size: 14px; text-align: center;">
                            <asp:Label ID="lblHead" runat="server" Text="DCR Activity Details" Font-Underline="True"
                                Font-Bold="True"></asp:Label>
                        </td>
                    </tr>
                </table>
                <br />
            </center>

            <center>
                <table>

                    <tr>
                        <td class="space" class="stylespc">
                            <asp:Label ID="lblFieldForceName" runat="server" Text="FieldForce Name" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <div id="dvState" class="row-fluid">
                                <asp:DropDownList ID="ddlFieldForce" data-live-search="true" class="selectpicker" runat="server" SkinID="ddlRequired" Width="250px">
                                </asp:DropDownList>
                            </div>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:Label ID="lbl_Received_date" runat="server" SkinID="lblMand">From Date</asp:Label>
                            &nbsp;&nbsp;
                    <asp:TextBox ID="txt_date" runat="server" SkinID="TxtBxNumOnly" Width="200px" Height="40px" MaxLength="10"
                        CssClass="DOBDate" onfocus="this.style.backgroundColor='#E0EE9D'" onblur="this.style.backgroundColor='White'"
                        onkeypress="CheckNumeric(event);" TabIndex="8"></asp:TextBox>
                        </td>
                         <td align="left" class="stylespc">
                    <asp:Label ID="lbl_Received_Todate" runat="server" SkinID="lblMand">To Date</asp:Label>
                &nbsp;&nbsp;
                    <asp:TextBox ID="txt_Todate" runat="server" SkinID="MandTxtBox"  Width="200px" Height="40px" MaxLength="10" CssClass="DOBDate"
                        onkeypress="Calendar_enter(event);" onfocus="this.style.backgroundColor='#E0EE9D'"
                        onblur="this.style.backgroundColor='White'" TabIndex="6"></asp:TextBox>
                    <%--<asp:CalendarExtender ID="CalendarExtender1" Format="dd/MM/yyyy" TargetControlID="txtEffFrom"
                            runat="server" />--%>
                </td>
                        
                        <td class="space" class="stylespc">
                            <asp:Label ID="Label1" runat="server" Text="Activity Name" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <div id="Div1" class="row-fluid">
                                <asp:DropDownList ID="ddlActivity" data-live-search="true" class="selectpicker" runat="server" SkinID="ddlRequired" Width="250px">
                                </asp:DropDownList>
                            </div>
                        </td>
                        <td>
                            <asp:Button ID="btnGo" runat="server" Text="Go" Width="30px" Height="25px" CssClass="BUTTON"
                                OnClick="btnGo_Click" />&nbsp;
                    <asp:Button ID="btnClear" CssClass="BUTTON" runat="server" Width="60px" Visible="false"
                        Height="25px" Text="Clear" OnClick="btnClear_Click" />
                        </td>

                    </tr>
                </table>
            </center>
            <br />
             
            <center>
                <table>
                    <tr>
                        <td align="center" style="color: #8A2EE6; font-family: Verdana; font-weight: bold; text-transform: capitalize; font-size: 14px; text-align: center;">
                            
                           <%--  <asp:Label ID="lblAct_Head" runat="server" Visible="false"  Font-Underline="true">Activity Details For <span id="span1" style="Color:Red"></span> From 
                                 <span id="span2" style="Color:#8A2EE6; font:Bold;  font-weight:bold ;Color:Red"></span> 
                                 <span style="Color:Red"></span> </asp:Label>  --%>
                            <asp:Label ID="lblAct_Head" runat="server" Text="DCR Activity Details" Font-Underline="True" Visible="false"
                                Font-Bold="True"></asp:Label>
                        </td>
                    </tr>
                </table>
            </center>
            <br />

            <center>
                <table width="80%">
                    <tr>
                        <td>
                            <asp:GridView ID="grdDivision" runat="server" AutoGenerateColumns="false" Width="100%"
                                HorizontalAlign="Center" EmptyDataText="No Records Found" GridLines="None" CssClass="mGridImg"
                                AlternatingRowStyle-CssClass="alt" RowStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" OnRowCreated="grdDivision_RowCreated" OnRowDataBound="grdDivision_RowDataBound">
                                <HeaderStyle Font-Bold="False" />
                                <SelectedRowStyle BackColor="BurlyWood" />
                                <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                <Columns>
                                    <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Center" HeaderStyle-ForeColor="White">
                                        <ItemTemplate>
                                            <asp:Label ID="lblSNo" runat="server" Width="20px" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    
                                </Columns>
                                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                    BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                    VerticalAlign="Middle" />
                            </asp:GridView>
                        </td>
                    </tr>
                </table>
            </center>
            <br />


            <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.11.2/jquery.min.js"></script>
            <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.2/js/bootstrap.min.js"></script>
            <script src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/js/bootstrap-select.min.js"></script>
    </form>
</body>
</html>
