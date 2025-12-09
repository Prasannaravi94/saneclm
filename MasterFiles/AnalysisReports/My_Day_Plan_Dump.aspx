<%@ Page Language="C#" AutoEventWireup="true" CodeFile="My_Day_Plan_Dump.aspx.cs" Inherits="MasterFiles_AnalysisReports_My_Day_Plan_Dump" %>


<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>My Day Plan - Dump</title>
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

        .single-des .input {
            width: 100% !important;
        }
    </style>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript" language="javascript">
        $(document).ready(function () {
            $("#testImg").hide();
            $('#btnSubmit').click(function () {
                window.setTimeout(function () {
                    $(".loading").hide();
                }, 500);

                var Name = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (Name == "---Select Clear---") { alert("Select Fieldforce Name."); $('#ddlFieldForce').focus(); return false; }
                
                var ChkMonthYrRangeChecked = document.getElementById("chkMonthRange");
                if (ChkMonthYrRangeChecked.checked) {
                    var txtFromMonYr = document.getElementById('<%=txtFromMonYr.ClientID%>').value;
                    if (txtFromMonYr == "") { alert("Enter From Month-Year."); $('#txtFromMonYr').focus(); return false; }
                    var txtToMonYr = document.getElementById('<%=txtToMonYr.ClientID%>').value;
                    if (txtToMonYr == "") { alert("Enter To Month-Year."); $('#txtToMonYr').focus(); return false; }

                    var spfromMonYr = txtFromMonYr.split('-');
                    var spToMonYr = txtToMonYr.split('-');

                    var fromMon = spfromMonYr[0];
                    var fromYr = spfromMonYr[1];
                    var ToMon = spToMonYr[0];
                    var ToYr = spToMonYr[1];

                    if (fromMon < ToMon && fromYr == ToYr) {
                        alert("To Month must be greater than From Month"); return false;
                    }
                    else if (fromYr > ToYr) {
                        alert("To Year must be greater than From Year"); return false;
                    }
                } else {
                    var txtDate = document.getElementById('<%=txtDate.ClientID%>').value;
                    if (txtDate == "") {
                        alert("Enter date."); $('#txtDate').focus(); return false;
                    }
                }

                var ChkTimeRangeChecked = document.getElementById("ChkTimeRange");
                var Mode = $('#<%=ddlMode.ClientID%> :selected').text();
                if (ChkTimeRangeChecked.checked) {
                    if (Mode == "Between") {
                        var txtFromTime = document.getElementById('<%=txtFromTime.ClientID%>').value;
                        if (txtFromTime == "") { alert("Enter From Time."); $('#txtFromTime').focus(); return false; }
                        var txtToTime = document.getElementById('<%=txtToTime.ClientID%>').value;
                        if (txtToTime == "") { alert("Enter To Time."); $('#txtToTime').focus(); return false; }

                        if (new Date('1/1/1999 ' + txtFromTime) > new Date('1/1/1999 ' + txtToTime)) {
                            alert("Please select Time From To "); $('#txtToTime').focus(); return false;
                        }
                    } else {
                        var txtFromTime = document.getElementById('<%=txtFromTime.ClientID%>').value;
                        if (txtFromTime == "") { alert("Enter Time."); $('#txtFromTime').focus(); return false; }
                    }
                }
            });
        });

    </script>
    <script type="text/javascript">

        $(document).ready(function () {
            $('#ChkTimeRange').click(function () {
                if ($(this).prop("checked") == true) {
                    $("#pnlTime").show();
                    //$('#ddlStatus option:eq(0)').attr('selected','selected');
                    $("#ddlStatus").next().removeClass("disabled");
                    $("#txtFromTime").val('');
                    $("#txtToTime").val('');
                    document.getElementById('ddlStatus').value = '1';
                } else {
                    $("#pnlTime").hide();
                    $("#ddlStatus").next().addClass("disabled");
                    document.getElementById('ddlStatus').value = '1';
                    $("#ddlStatus").next().find('.current').text('All');
                    $("#ddlStatus option[value=0]").add();
                }
            });

            $('#chkMonthRange').click(function () {
                if ($(this).prop("checked") == true) {
                    $("#txtDate").hide();
                    $("#lbldate").hide();
                    $("#pnlMonthRange").show();
                }
                else {
                    $("#txtDate").show();
                    $("#lbldate").show();
                    $("#pnlMonthRange").hide();
                }
                $('#txtFromMonYr').val('');
                $("#txtToMonYr").val('');
                $("#txtDate").val('');
            });
        });
        function ddlModeFun() {
            if ($('#ddlMode :selected').text() == 'Between') {
                $('#lblFromTime').css('display', 'revert');
                $('#txtFromTime').css('display', 'revert');
                $('#lblToTime').css('display', 'revert');
                $('#txtToTime').css('display', 'revert');
                $('#lblFromTime').text('From Time');
                $('#lblToTime').text('To Time');
            }
            else {
                $('#lblFromTime').text('Time');
                $('#txtFromTime').text('');
                $('#lblToTime').css('display', 'none');
                $('#txtToTime').css('display', 'none');
            }
        }
    </script>
    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>

    <link href="//www.jqueryscript.net/css/jquerysctipttop.css" rel="stylesheet" type="text/css">
    <link href="../../JScript/timepicker/mdtimepicker.css" rel="stylesheet" type="text/css">
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server">
            </div>

            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <h2 class="text-center">My Day Plan - Dump</h2>

                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">
                                <asp:Label ID="lblFilter" runat="server" Text="Field Force Name" CssClass="label"></asp:Label>
                                <asp:TextBox ID="txtNew" runat="server" SkinID="MandTxtBox" Width="100px" CssClass="TEXTAREA"
                                    Visible="false" ToolTip="Enter Text Here"></asp:TextBox>
                                <asp:DropDownList ID="ddlFieldForce" runat="server" Width="100%" CssClass="custom-select2 nice-select">
                                </asp:DropDownList>
                                <asp:DropDownList ID="ddlSF" runat="server" Visible="false" CssClass="nice-select">
                                </asp:DropDownList>
                            </div>
                        </div>
                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">
                                <asp:CheckBox ID="chkMonthRange" runat="server" Text="Month wise" Width="25%" />
                            </div>
                        </div>
                        <div class="designation-area clearfix" id="pnlMonthRange" style="display: none;">
                            <div class="single-des clearfix">
                                <div style="float: left; width: 45%;">
                                    <asp:Label ID="lblFromMonYr" runat="server" Text="From Month-Year" CssClass="label"></asp:Label>
                                    <asp:TextBox ID="txtFromMonYr" runat="server" CssClass="input" Width="50%"></asp:TextBox>
                                </div>
                                <div style="float: left; width: 45%; margin-left: 10%">
                                    <asp:Label ID="lblToMonYr" runat="server" Text="To Month-Year" CssClass="label"></asp:Label>
                                    <asp:TextBox ID="txtToMonYr" runat="server" CssClass="input" Width="50%"></asp:TextBox>
                                </div>
                            </div>
                        </div>
                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">
                                <asp:Label ID="lbldate" runat="server" Text="Date" CssClass="label"></asp:Label>
                                <asp:TextBox ID="txtDate" runat="server" CssClass="input" Width="100%"></asp:TextBox>
                            </div>
                        </div>

                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">
                                <asp:CheckBox ID="ChkTimeRange" runat="server" Text="Time Range" Width="25%" />
                                <asp:Panel ID="pnlTime" runat="server" Style="display: none;">
                                    <div class="designation-area clearfix">
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label5" runat="server" Text="Mode" CssClass="label" Width="100%"></asp:Label>
                                            <asp:DropDownList ID="ddlMode" runat="server" Width="100%" CssClass="input" onchange="ddlModeFun(this)">
                                                <asp:ListItem Value="0">Between</asp:ListItem>
                                                <asp:ListItem Value="1">After</asp:ListItem>
                                                <asp:ListItem Value="2">Before</asp:ListItem>
                                            </asp:DropDownList>
                                        </div>
                                    </div>

                                    <asp:Label ID="lblFromTime" runat="server" Text="From Time" CssClass="label"></asp:Label>
                                    <asp:TextBox ID="txtFromTime" runat="server" CssClass="input" Width="25%"></asp:TextBox>
                                    <asp:Label ID="lblToTime" runat="server" Text="To Time" CssClass="label"></asp:Label>
                                    <asp:TextBox ID="txtToTime" runat="server" CssClass="input" Width="25%"></asp:TextBox>

                                    <script src="https://code.jquery.com/jquery-1.12.4.min.js"></script>
                                    <script src="../../JScript/timepicker/mdtimepicker.js"></script>
                                    <script>
                                        $('#txtFromTime').mdtimepicker();
                                        $('#txtToTime').mdtimepicker();
                                    </script>
                                </asp:Panel>
                            </div>
                        </div>

                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">
                                <asp:Label ID="Label2" runat="server" Text="Status" CssClass="label" Width="100%"></asp:Label>
                                <asp:DropDownList ID="ddlStatus" runat="server" Width="100%" CssClass="custom-select2 input">
                                    <asp:ListItem Value="0">All</asp:ListItem>
                                    <asp:ListItem Value="1">Logged in</asp:ListItem>
                                    <asp:ListItem Value="2">Not Logged in</asp:ListItem>
                                </asp:DropDownList>
                            </div>
                        </div>

                        <div class="w-100 designation-submit-button text-center clearfix">
                            <br />
                            <asp:Button ID="btnSubmit" runat="server" Font-Size="Medium" Font-Bold="true" Text="Download Excel" OnClick="btnSubmit_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <br />

            <script type="text/javascript" src="../../assets/js/datepicker/jquery-1.8.3.min.js"></script>
            <script type="text/javascript" src="../../assets/js/datepicker/bootstrap.min.js"></script>
            <link href="../../assets/js/datepicker/jquery-1.8.3.min.js" rel="stylesheet" />
            <link href="../../assets/css/datepicker/bootstrap-datepicker.css" rel="stylesheet" />
            <script type="text/javascript" src="../../assets/js/datepicker/bootstrap-datepicker.js"></script>
            <script type="text/javascript">
                $(function () {
                    $('[id*=txtDate]').datepicker({
                        changeMonth: true,
                        changeYear: true,
                        format: "dd/mm/yyyy",
                        viewMode: "date",
                        minViewMode: "date",
                        language: "tr"
                    });
                });
            </script>


            <script type="text/javascript">

                var _gaq = _gaq || [];
                _gaq.push(['_setAccount', 'UA-36251023-1']);
                _gaq.push(['_setDomainName', 'jqueryscript.net']);
                _gaq.push(['_trackPageview']);

                (function () {
                    var ga = document.createElement('script'); ga.type = 'text/javascript'; ga.async = true;
                    ga.src = ('https:' == document.location.protocol ? 'https://ssl' : 'http://www') + '.google-analytics.com/ga.js';
                    var s = document.getElementsByTagName('script')[0]; s.parentNode.insertBefore(ga, s);
                })();

            </script>
            <script type="text/javascript" src="../../assets/js/datepicker/jquery-1.8.3.min.js"></script>
            <script type="text/javascript" src="../../assets/js/datepicker/bootstrap.min.js"></script>
            <link href="../../assets/css/datepicker/jquery-1.8.3.min.js" rel="stylesheet" />
            <link href="../../assets/css/datepicker/bootstrap-datepicker.css" rel="stylesheet" />
            <script type="text/javascript" src="../../assets/js/datepicker/bootstrap-datepicker.js"></script>
            <script type="text/javascript">
                $(function () {
                    $('[id*=txtFromMonYr]').datepicker({
                        changeMonth: true,
                        changeYear: true,
                        format: "M-yyyy",
                        viewMode: "months",
                        minViewMode: "months",
                        language: "tr"
                    });

                    $('[id*=txtToMonYr]').datepicker({
                        changeMonth: true,
                        changeYear: true,
                        format: "M-yyyy",
                        viewMode: "months",
                        minViewMode: "months",
                        language: "tr"
                    });
                });
            </script>
            <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
        </div>
    </form>
</body>
</html>
