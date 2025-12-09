<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DCR_Approve_Reject_New.aspx.cs" Inherits="MasterFiles_Reports_DCR_Approve_Reject" %>


<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Reject / Approval View</title>
    <style type="text/css">
        #tblDocRpt
        {
            margin-left: 300px;
        }
    </style>
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />

    <script type="text/javascript">
        var popUpObj;
        function showModalPopUp(fmon, fyr, mode) {
            //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObj = window.open("DCR_Approve_Reject_Report_New.aspx?Month=" + fmon + "&Year=" + fyr + "&mode=" + mode,
                "ModalPopUp",
                "null," +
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
            // LoadModalDiv();           

        }



        var popUpObjTP;
        function showModalPopUpTP(fmon, fyr) {
            //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObjTP = window.open("TP_Reject_Report.aspx?Month=" + fmon + "&Year=" + fyr,
                "ModalPopUp",
                "null," +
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
            popUpObjTP.focus();
            // LoadModalDiv();           

        }
        var popUpObjTP;
        function showModalPopUp_New(fmon, fyr) {
            //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObjTP = window.open("Dcr_Reject_Only_Rpt.aspx?Month=" + fmon + "&Year=" + fyr,
                "ModalPopUp",
                "null," +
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
            popUpObjTP.focus();
            // LoadModalDiv();           

        }
        function showModalPopUpTP_Deviation_Lock(fmon, fyr) {
            //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObjTP = window.open("Tp_Deviation_Lock_Rpt.aspx?Month=" + fmon + "&Year=" + fyr,
                "ModalPopUp",
                "null," +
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
            popUpObjTP.focus();
            // LoadModalDiv();           

        }

    </script>

    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>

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
        $(function () {
            var $txt = $('input[id$=txtBase]');
            var $ddl = $('select[id$=ddlMR]');
            var $items = $('select[id$=ddlMR] option');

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
                var ddlVal = $("#ddlMode").val();
                var TMonth = $('#<%=ddlMonth.ClientID%> :selected').text();
                if (TMonth == "---Select---") { alert("Select Month."); $('#ddlMonth').focus(); return false; }

                var ddlMonth = document.getElementById('<%=ddlMonth.ClientID%>').value;
                var ddlYear = document.getElementById('<%=ddlYear.ClientID%>').value;
                if (dcrcheckrejec.checked) {
                    showModalPopUp_New(ddlMonth, ddlYear)
                }
                else {
                    if (ddlVal == "0" || ddlVal == "3" || ddlVal == "4") {
                        showModalPopUp(ddlMonth, ddlYear, ddlVal)
                    }
                    else if (ddlVal == "1") {
                        showModalPopUpTP(ddlMonth, ddlYear)
                    }
                    else {
                        showModalPopUpTP_Deviation_Lock(ddlMonth, ddlYear)
                    }
                }

            });
        });
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <div id="Divid" runat="server">
        </div>
       
       
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <h2 class="text-center">Reject / Approval View</h2>

                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">  
                    
                                <asp:Label ID="lblMode" runat="server" CssClass="label">Mode<span style="color:red;padding-left:2px;">*</span></asp:Label>
                                <asp:DropDownList ID="ddlMode" runat="server"  CssClass="custom-select2 nice-select">

                                     <asp:ListItem Text="DCR" Value="0"></asp:ListItem>
                                     <asp:ListItem Text="TP" Value="1"></asp:ListItem>          
                                     <asp:ListItem Text="TP-Deviation Lock" Value="2"></asp:ListItem>   
                                     <asp:ListItem Text="Leave" Value="3"></asp:ListItem>
                                     <asp:ListItem Text="Expense" Value="4"></asp:ListItem>                            
                                </asp:DropDownList>
                            </div>      
                            <div class="single-des clearfix">
                                <div class="row">
                                    <div class="col-lg-12">
                                        <asp:Label ID="Label3" runat="server" Text="Year" CssClass="label"></asp:Label>
                                        <asp:DropDownList ID="ddlYear" runat="server" SkinID="ddlRequired" Width="100">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                            <div class="single-des clearfix">
                                <div class="row">
                                    <div class="col-lg-12">
                                         <asp:Label ID="Label2" runat="server" Text="Month" CssClass="label"></asp:Label>
                                        <asp:DropDownList ID="ddlMonth" runat="server" SkinID="ddlRequired" Width="100">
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
                               </div>
                              </div>
                             </div>
                            <div class="single-des clearfix">
                                <div class="row">
                                    <div class="col-lg-12">
                                        <%--<asp:Label ID="Label1" runat="server" SkinID="lblMand" Text="Dcr Reject Only"></asp:Label>--%>
                                         <asp:CheckBox ID="dcrcheckrejec" Text="Dcr Reject Only" runat="server" />
                                       
                                     </div>
                                 </div>
                            </div>
                            <div class="w-100 designation-submit-button text-center clearfix">
                                <br />
                                <asp:Button ID="btnSubmit" runat="server" Text="Go" CssClass="savebutton" />

                            </div>
                        </div><%-- area clearfix close--%>

                        <%--Div Close  --%>
                       </div>
                    </div>
                </div>
           
        <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../Images/loader.gif" alt="" />
        </div>
    </div>
    </form>
</body>

</html>
