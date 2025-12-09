<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DoctorBusinessDump_AuroBindo.aspx.cs" Inherits="MasterFiles_AnalysisReports_DoctorBusinessDump_AuroBindo" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl1" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Doctor Business - Dump</title>
    <%--<link type="text/css" rel="Stylesheet" href="/css/rptMissCall.css" />
    <link type="text/css" rel="stylesheet" href="/css/Grid.css" />
    <link type="text/css" rel="stylesheet" href="/css/style.css" />--%>

    <%--<script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>--%>
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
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
 <%--   <script type="text/javascript">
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
    </script>--%>
    <script type="text/javascript" src="/JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="/JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
        function showLoader(loaderType) {
            if (loaderType == "Search1") {
                document.getElementById("loaderSearchddlSFCode").style.display = '';
            }
        }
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
            $('#btnExcel').click(function () {
                var sfcode = $('#<%=ddlFieldForce.ClientID%> :selected').val();
                var sfname = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (sfname == "---Select Clear---") { alert("Select Field Force Name."); $('#ddlFieldForce').focus(); return false; }
                var FYear = $('#<%=ddlFMYear.ClientID%> :selected').text();
                if (FYear == "---Select---") { alert("Select Month-Year."); $('#ddlFYear').focus(); return false; }

                var Mode = $('#<%=ddlMode.ClientID%> :selected').text();
                if (Mode == "--select--") { alert("Select Mode"); $('#ddlMode').focus(); return false; }

            <%--    if (FYea <= TYea) {
                    if (SMCode == 1) {
                        var sfcode = '<%= Session["sf_code"].ToString() %>';
                        var sfname = '<%= Session["sf_name"] + " - " + Session["Designation_Short_Name"] + " - " + Session["Sf_HQ"] %>';
                        var fyr = $('#<%=ddlFMYear.ClientID%> :selected').val();
                        var sCurrentDate = "";
                        var basedOn = $('#<%=hdnBasedOn.ClientID%>').val();

                        //showModalPopUp1(sfcode, fmon, fyr, tmon, tyr, sfname, sCurrentDate, basedOn)
                    }
                    else {
                        var sfcode = $('#<%=ddlFieldForce.ClientID%> :selected').val();
                        var sfname = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                        var fyr = $('#<%=ddlFMYear.ClientID%> :selected').val();
                        var basedOn = $('#<%=hdnBasedOn.ClientID%>').val();

                        //showModalPopUp(sfcode, fmon, fyr, tmon, tyr, sfname, basedOn)
                    }
                }--%>
            });
        });
    </script>
    <style type="text/css">
        .ddl
        {
            border: 1px solid #1E90FF;
            border-radius: 4px;
            margin: 2px;
            background-image: url('/css/download%20(2).png');
            background-position: 88px;
            background-position: 88px;
            background-repeat: no-repeat;
            text-indent: 0.01px; /*In Firefox*/
            text-overflow: ''; /*In Firefox*/
        }

        .dd
        {
            border: 1px solid #1E90FF;
            border-radius: 4px;
            margin: 2px;
            background-image: url('/css/download%20(2).png');
            background-position: 88px;
            background-repeat: no-repeat;
            text-indent: 0.01px; /*In Firefox*/
            text-overflow: ''; /*In Firefox*/
        }

        .ddl1
        {
            border: 1px solid #1E90FF;
            border-radius: 5px;
            width: 190px;
            height: 21px;
            font: bold;
            background-image: url('Images/arrow_sort_d.gif');
            background-repeat: no-repeat;
            text-indent: 0.01px; /*In Firefox*/
            text-overflow:;
        }
    </style>
    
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
            <asp:HiddenField ID="hdnSfCode" runat="server" />
            <div id="Divid" runat="server">
            </div>
            
                <br />
               <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <h2 class="text-center">Doctor Business - Dump</h2>
                         <div class="designation-area clearfix">
                            <div class="single-des clearfix">
                            <asp:HiddenField ID="hdnBasedOn" runat="server" />
                            <asp:Label ID="lblFF" runat="server" SkinID="lblMand" Text="Fieldforce Name"></asp:Label>
                            <%--<asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA"
                                ToolTip="Enter Text Here" AutoPostBack="true" OnTextChanged="txtNew_TextChanged"></asp:TextBox>--%>
                            <asp:DropDownList ID="ddlFieldForce" runat="server" SkinID="ddlRequired"  CssClass="custom-select2 nice-select" Width="100%"
                                AutoPostBack="true" onchange="showLoader('Search1')">
                                <asp:ListItem Value="0" Text="Select FeildForce"></asp:ListItem>
                            </asp:DropDownList>
                            <img src="../../Images/ajaxRoundLoader.gif" style="display: none;" id="loaderSearchddlSFCode" />
                            <asp:DropDownList ID="ddlSF" runat="server" SkinID="ddlRequired" Visible="false" CssClass="ddl">
                            </asp:DropDownList>
                                </div>
                            <div class="single-des clearfix">
                            <asp:Label ID="lblMode" runat="server" CssClass="label" Text="Mode"></asp:Label>
                            <asp:DropDownList ID="ddlMode" runat="server" SkinID="ddlRequired" CssClass="ddl" AutoPostBack="true" OnSelectedIndexChanged = "ddlModeOnSelectedIndexChanged">
                                <asp:ListItem Value="0">--select--</asp:ListItem>
                                <asp:ListItem Value="1" Selected="True">Calendar Year</asp:ListItem>
                                <asp:ListItem Value="2">Financial Year</asp:ListItem>
                            </asp:DropDownList>
                                </div>
                            <div class="single-des clearfix">
                            <asp:Label ID="lblFMonth" runat="server" CssClass="label" Text="Month-Year"></asp:Label>                       
                            <asp:DropDownList ID="ddlFMYear" runat="server" SkinID="ddlRequired" CssClass="ddl">
                            </asp:DropDownList>
                     </div>
                             </div>
                
                        <div class="w-100 designation-submit-button text-center clearfix">
                <asp:Linkbutton ID="btnExcel" runat="server"  Text="Download Excel" Font-Size="Medium" Font-Bold="true"
                    OnClick="btnExcel_Click" />
                               </div>
                    </div>
                </div>
            </div>
           
        </div>
         <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>
</body>
</html>

