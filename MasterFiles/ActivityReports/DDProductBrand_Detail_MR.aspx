<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="DDProductBrand_Detail_MR.aspx.cs"
    Inherits="MasterFiles_DDProductBrand_Detail" EnableEventValidation="false" EnableViewState="true" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Fieldforce wise Analysis</title>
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
    <%--<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="Server">
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />
    <link href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css" rel="stylesheet" />
    <link href="https://cdn.datatables.net/1.10.16/css/dataTables.bootstrap.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />--%>
    <%--   <script type="text/javascript" src="https://code.jquery.com/jquery-1.12.4.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/1.10.16/js/dataTables.bootstrap.min.js"></script>
    <script type="text/javascript" src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.2/js/bootstrap.min.js"></script>
    <script type="text/javascript" src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/js/bootstrap-select.min.js"></script>--%>
    <script type="text/javascript">
        var popUpObj;

            //alert(selValues);
        function showModalPopUp(sfcode, fmon, fyr, sfname) {
                popUpObj = window.open("rpDDProductBrand_Detail_MR.aspx?sfcode=" + sfcode + " &sfname=" + sfname + "&FMonth=" + fmon + "&FYear=" + fyr + "&sf_name=" + sfname,
                            "ModalPopUp",
                            "toolbar=no," +
                            "scrollbars=yes," +
                            "location=no," +
                            "statusbar=no," +
                            "menubar=no," +
                            "addressbar=no," +
                            "resizable=yes," +
                            "width=900," +
                            "height=600," +
                            "left = 0," +
                            "top=0"
                            );
                popUpObj.focus();

                $(popUpObj.document.body).ready(function () {
                    var ImgSrc = "https://zippy.gfycat.com/GlitteringUnfitIndianhare.gif"
                    $(popUpObj.document.body).append('<div><p style="color:blue;margin-top:10%;margin-left:40%;">Loading Please Wait....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style="width:310px;height:300px;position:fixed;top:20%;left:30%;"  alt="" /></div>');
                });
            }
    </script>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <link href="../../../assets/css/select2.min.css" rel="stylesheet" />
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
                            $('#btnGo').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });

            $('#btnGo').click(function () {

                var sf_name = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (sf_name == "---Select---") { alert("Select Fieldforce Name."); $('#ddlFieldForce').focus(); return false; }
                <%--var Month1 = $('#<%=ddlFMonth.ClientID%> :selected').text();
                if (Month1 == "---Select---") { alert("Select Month."); $('#ddlFMonth').focus(); return false; }
                var Year1 = $('#<%=ddlFYear.ClientID%> :selected').text();
                if (Year1 == "---Select---") { alert("Select Month."); $('#ddlFYear').focus(); return false; }
                var ddlMonth = document.getElementById('<%=ddlFMonth.ClientID%>').value;
                var ddlYear = document.getElementById('<%=ddlFYear.ClientID%>').value;--%>
                var sf_code = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
               
                var ToMonYear = document.getElementById('<%=txtMonthYear.ClientID%>').value.split('-');
                var Month1 = new Date(ToMonYear[0] + '-1-01').getMonth() + 1 == "NaN" ? new Date(ToMonYear[0] + '-1-01').getMonth() + 1 :
                    new Date(ToMonYear[0] + '01, 0001').getMonth() + 1;
                var Year1 = ToMonYear[1];

                showModalPopUp(sf_code, Month1, Year1, sf_name);
                //if (sf_Code != '' && sf_Code != 0 && sf_Code_Name != '' && selValues != '') {
                //    debugger;
                //    showModalPopUp(sf_Code, sf_Name, Month1, Year1, mode, selValues);
                //}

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

            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <h2 class="text-center">Fieldforce wise Analysis</h2>
                        <asp:Label ID="Lblmain" SkinID="lblMand" runat="server" Text="Detailing Drs-Visit wise"></asp:Label>
                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">


                                <asp:Label ID="lblDivision" runat="server" Visible="false" Text="Division Name " SkinID="lblMand"></asp:Label>

                                <asp:DropDownList ID="ddlDivision" runat="server" SkinID="ddlRequired" Visible="false" AutoPostBack="true" OnSelectedIndexChanged="ddldivision_OnSelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="designation-area clearfix">
                            <div class="single-des clearfix">

                                <asp:Label ID="lblFieldForceName" runat="server" Text="FieldForce Name " SkinID="lblMand" CssClass="label"></asp:Label>

                                <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" Width="100%">
                                </asp:DropDownList>
                                <asp:DropDownList ID="ddlSF" runat="server" Visible="false" SkinID="ddlRequired">
                                </asp:DropDownList>
                            </div>
                                </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="Label2" runat="server" Text="Month-Year" CssClass="label"></asp:Label>
                                <asp:TextBox ID="txtMonthYear" runat="server" CssClass="nice-select" ReadOnly="true"></asp:TextBox>
                                <%--                                <div style="float: left; width: 45%;">
                                    <asp:Label ID="lblFMonth" runat="server" SkinID="lblMand" Text="Month"></asp:Label>

                                    <asp:DropDownList ID="ddlFMonth" runat="server" SkinID="ddlRequired" CssClass="ddl">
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
                                <div style="float: right; width: 45%;">
                                    <asp:Label ID="lblFYear" runat="server" SkinID="lblMand" Text="Year" Width="60"></asp:Label>
                                    <asp:DropDownList ID="ddlFYear" runat="server" SkinID="ddlRequired" CssClass="ddl"
                                        Width="60">
                                        <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>--%>
                            </div>
                         

                            <div class="w-100 designation-submit-button text-center clearfix">
                                <button type="button" style="width: 50px; height: 25px" id="btnGo" class="savebutton">Go</button>

</div>
                        </div>
                        </div>
                    </div>
                </div>
            </div>
                        
                        <script type="text/javascript" src="../../assets/js/datepicker/jquery-1.8.3.min.js"></script>
                        <script type="text/javascript" src="../../assets/js/datepicker/bootstrap.min.js"></script>
                        <link href="../../assets/css/datepicker/jquery-1.8.3.min.js" rel="stylesheet" />
                        <link href="../../assets/css/datepicker/bootstrap-datepicker.css" rel="stylesheet" />
                        <script type="text/javascript" src="../../assets/js/datepicker/bootstrap-datepicker.js"></script>
                        <script type="text/javascript">
                            $(function () {
                                $('[id*=txtMonthYear]').datepicker({
                                    changeMonth: true,
                                    changeYear: true,
                                    format: "M-yyyy",
                                    viewMode: "months",
                                    minViewMode: "months",
                                    language: "tr"
                                });
                            });
                        </script>
    </form>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
</body>
</html>
