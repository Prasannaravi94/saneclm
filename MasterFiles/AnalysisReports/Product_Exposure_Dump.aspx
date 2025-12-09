<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Product_Exposure_Dump.aspx.cs"
    Inherits="MasterFiles_AnalysisReports_Product_Exposure_Dump" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Product Exposure Dump</title>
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
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
        $(function () {
            var $txt = $('input[id$=txtNew]');
            var $ddl = $('select[id$=ddlFieldForce]');
            var $items = $('select[id$=ddlFieldForce] option');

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
    <script type="text/javascript">
        $(document).ready(function () {

            $('#chkprod').click(function () {
                debugger
                var CHK = document.getElementById("<%=chk_Prodbind.ClientID%>");
            var checkboxes = CHK.getElementsByTagName("input");
                //var eles = $(":input[name^='q1_']");
            var label = CHK.getElementsByTagName("label");
            if (chkprod.checked) {
                for (var i = 0; i < checkboxes.length; i++) {
                    checkboxes[i].checked = true;
                }
            } else {
                for (var i = 0; i < checkboxes.length; i++) {
                    checkboxes[i].checked = false;
                }
            }

            var count = 0;
            var CH = document.getElementById("<%=chk_Prodbind.ClientID%>");
            var chkboxes = CH.getElementsByTagName("input");
            var labl = CH.getElementsByTagName("label");
            for (var i = 0; i < chkboxes.length; i++) {
                if (chkboxes[i].checked == true) {
                    count += 1;
                }
            }
            document.getElementById('length').innerHTML = 'Selected Products - ' + count;
            document.getElementById('length').style = 'color:Red';
            })
            //$("#chk_Prodbind ").css("display", "none");
            //$('#chkprod').change(function () {
            //    if ($(this).is(":checked")) {
            //        $("#chk_Prodbind ").css("display", "block");
            //    }
            //    else {
            //        $("#chk_Prodbind ").css("display", "none");
            //    }
            //});
        });
    </script>
       <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server">
            </div>
            <br />
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <center>
                            <table>
                                <tr>
                                    <td class="stylespc">
                                        <asp:Label ID="lblFilter" runat="server" Text="Field Force Name" SkinID="lblMand"></asp:Label>
                                    </td>
                                    <td width="200px" class="stylespc" colspan="3">
                                        <asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA"
                                            Visible="false" ToolTip="Enter Text Here"></asp:TextBox>
                                        <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" SkinID="ddlRequired">
                                            <%--     <asp:ListItem Selected="True">---Select---</asp:ListItem>--%>
                                        </asp:DropDownList>
                                        <asp:DropDownList ID="ddlSF" runat="server" Visible="false" Width="300px" SkinID="ddlRequired">
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                                <tr>
                                    <td class="stylespc">
                                        <asp:Label ID="lblFrmMoth" runat="server" Text="From Month" SkinID="lblMand"></asp:Label>
                                    </td>
                                    <td width="200px" class="stylespc">
                                        <asp:DropDownList ID="ddlFrmMonth" runat="server" SkinID="ddlRequired">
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
                                     <td class="stylespc"> <asp:Label ID="Label2" runat="server" SkinID="lblMand" Text="From Year"></asp:Label></td>
                                    <td width="200px" class="stylespc">
                                         <asp:DropDownList ID="ddlFrmYear" runat="server" Width="80px" SkinID="ddlRequired">
                                            <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                                        </asp:DropDownList>
                                    </td>
                                </tr>
                               
                                <tr>
                                   
                                    <td></td>
                                    <td class="stylespc">
                                        &nbsp;
                                        <asp:CheckBox ID="chktagdrs" Text=" Only Tagged Drs" Font-Names="Calibri" Font-Size="14px"
                                            ForeColor="Red" runat="server" />
                                	
                                    </td>
                                     <td></td>
                                     <td class="stylespc">
                                          &nbsp;
                                        <asp:CheckBox ID="chkprod" Text="Select All Products" Font-Names="Calibri" Font-Size="14px"
                                            ForeColor="Black" runat="server" />
                                    </td>
                                </tr>
                             
                            </table>
                            <table>
                                <tr>
                                    <td width="50px"></td>
                                    <td align="left">
                                        	&nbsp;
                                        <asp:CheckBoxList ID="chk_Prodbind" runat="server" CssClass="chkboxLocation" CellPadding="10"
                                            RepeatColumns="4" Font-Names="Verdana" Font-Size="11px" RepeatDirection="vertical">
                                        </asp:CheckBoxList>
                                    </td>
                                </tr>
                            </table>
                            <br />
                            <center>
                                <asp:LinkButton ID="btnSubmit" runat="server" Font-Size="Medium" Font-Bold="true"
                                    Text="Download Excel" OnClick="btnSubmit_Click" />
                            </center>
                        </center>
                    </div>
                </div>
            </div>
        </div>
        <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>
</body>
</html>
