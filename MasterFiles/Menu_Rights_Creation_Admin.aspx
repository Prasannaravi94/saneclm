<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Menu_Rights_Creation_Admin.aspx.cs"
    Inherits="MasterFiles_Menu_Rights_Creation_Admin" %>

<%@ Register Src="~/UserControl/AdminMenu.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Menu Rights Creation</title>
    <style type="text/css">
        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }
    </style>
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
    <link type="text/css" rel="stylesheet" href="../css/style.css" />
</head>
<script type="text/javascript">
    $(document).ready(function () {
        //         $('input:text:first').focus();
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


            if ($("#txtName").val() == "") { alert("Please Enter Name."); $('#txtName').focus(); return false; }
            if ($("#txtUserName").val() == "") { alert("Please Enter User Name."); $('#txtUserName').focus(); return false; }
            if ($("#txtPassword").val() == "") { alert("Please Enter Password."); $('#txtPassword').focus(); return false; }
            if ($('#chkDivision input:checked').length > 0) { return true; } else { alert('Please Select Division'); return false; }

        });
    });
</script>
<body>
    <form id="form1" runat="server">
        <div>
            <ucl:Menu ID="menu1" runat="server" />
            <br />
            <center>
                <table>
                    <tr>
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblName" runat="server" Visible="false" Text="Name" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:TextBox ID="txtName" runat="server" Visible="false" TabIndex="1" SkinID="MandTxtBox" Width="250"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td style="width: 100px;" align="left" class="stylespc">
                            <asp:Label ID="lblUserName" runat="server" Visible="false" Text="User Name" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:TextBox ID="txtUserName" runat="server" Visible="false" TabIndex="2" SkinID="MandTxtBox" Width="170"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblPassword" runat="server" Visible="false" Text="Password" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:TextBox ID="txtPassword" runat="server" Visible="false" TabIndex="3" SkinID="MandTxtBox" MaxLength="15"
                                TextMode="Password" Width="170"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td align="left" class="stylespc">
                            <asp:Label ID="lblDivision" runat="server" Visible="false" Text="Division Name" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left" class="stylespc">
                            <asp:CheckBoxList ID="chkDivision" TabIndex="5" Visible="false" runat="server" DataTextField="division_name"
                                DataValueField="division_code" Font-Names="Verdana" Font-Size="X-Small" RepeatColumns="3"
                                RepeatDirection="vertical" Width="350px">
                            </asp:CheckBoxList>
                        </td>
                    </tr>
                 
                </table>
                <br />
                <asp:Button ID="btnSubmit" runat="server" Visible="false" Width="70px" CssClass="btnnew" TabIndex="7"
                    Height="25px" Text="Submit" OnClick="btnSubmit_Click" />
                &nbsp;&nbsp;
            <asp:Button ID="btnReset" runat="server" Visible="false" TabIndex="8" Width="70px" Height="25px"
                CssClass="btnnew" Text="Reset" OnClick="btnReset_Click" />
            </center>
            <br />
            <br />
            <center>
                <asp:Label ID="lblmenu" runat="server" SkinID="lblMand">Menu Rights</asp:Label>&nbsp;&nbsp;
            <asp:DropDownList ID="ddlmenu" runat="server" SkinID="ddlRequired" AutoPostBack="true"
                OnSelectedIndexChanged="ddlmenu_SelectedIndexChanged">
                <asp:ListItem Value="-1" Text="--Select--"></asp:ListItem>
                <asp:ListItem Value="0" Text="Admin"></asp:ListItem>
                <asp:ListItem Value="1" Text="MGR"></asp:ListItem>
                <asp:ListItem Value="2" Text="MR"></asp:ListItem>
            </asp:DropDownList>
            </center>
            <br />
            <asp:Panel ID="pnladmin" runat="server" Visible="false">
                <center>
                    <asp:Panel ID="pnlNew" runat="server">
                        <table cellpadding="4" cellspacing="4" align="center" style="border: solid 1px #347C17; border-collapse: collapse"
                            width="70px">
                            <tr style="border: solid 1px">
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black"
                                    align="center">Master
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Reports
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Options
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Dash Board
                                </td>
                            </tr>
                            <tr style="border: solid 1px">
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="chkaccess" DataTextField="Menu_Name" runat="server" RepeatDirection="Vertical"
                                        RepeatColumns="1" BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5"
                                        Width="200px" Font-Names="Calibri">
                                        <asp:ListItem Value="LiDiv" Text="Division"></asp:ListItem>
                                        <asp:ListItem Value="lides" Text="Designation"></asp:ListItem>
                                        <asp:ListItem Value="liholi" Text="Holiday Master"></asp:ListItem>
                                        <asp:ListItem Value="lichg" Text="Change Password"></asp:ListItem>
                                        <asp:ListItem Value="lihoid" Text="Ho Id Creation"></asp:ListItem>
                                        <asp:ListItem Value="lish" Text="Statwise Holiday"></asp:ListItem>
                                        <asp:ListItem Value="limenu" Text="Menu Rights"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="chkReports" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="liuser" Text="User List"></asp:ListItem>
                                        <asp:ListItem Value="ullidoc" Text="Doctor Details"></asp:ListItem>
                                        <asp:ListItem Value="liFS" Text="FieldForce Status"></asp:ListItem>
                                        <asp:ListItem Value="liCall" Text="Call Average View"></asp:ListItem>
                                        <asp:ListItem Value="liwt" Text="Work type View Status"></asp:ListItem>
                                        <asp:ListItem Value="lidcr" Text="DCR Count View"></asp:ListItem>
                                        <asp:ListItem Value="lidcrst" Text="DCR Count View Stwise"></asp:ListItem>
                                        <asp:ListItem Value="li2VacantBlockId" Text="Hold / Blocked Id's - View"></asp:ListItem>
                                        <asp:ListItem Value="li2" Text="App version View"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkOptions" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="Li1" Text="Status View"></asp:ListItem>
                                        <asp:ListItem Value="liND" Text="Not Submitted Status"></asp:ListItem>
                                        <asp:ListItem Value="li26" Text="Listeddr Search"></asp:ListItem>
                                        <asp:ListItem Value="liStkDmp" Text="Stockist Dump"></asp:ListItem>
                                        <asp:ListItem Value="liclrset" Text="Color setting"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                  <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="Chkdashbo" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="lidash" Text="Doctor Details"></asp:ListItem>
                                        <asp:ListItem Value="li4" Text="App Usage"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </center>
                <br />
                <center>
                    <asp:Panel ID="pnlhome" runat="server">
                        <table cellpadding="4" cellspacing="4" align="center" style="border: solid 1px #347C17; border-collapse: collapse"
                            width="70px">
                            <tr style="border: solid 1px">
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black"
                                    align="center">Master
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Activities
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Activity Reports
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">MIS Reports
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Option
                                </td>
                            </tr>
                            <tr style="border: solid 1px">
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="chkmasters" DataTextField="Menu_Name" runat="server" RepeatDirection="Vertical"
                                        RepeatColumns="1" BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5"
                                        Width="230px" Font-Names="Calibri">
                                        <asp:ListItem Value="ulliMas">Subdivision</asp:ListItem>
                                        <asp:ListItem Value="lim1" Text="Subdivision Entry"></asp:ListItem>
                                        <asp:ListItem Value="lim2" Text="View - Productwise"></asp:ListItem>
                                        <asp:ListItem Value="lim3" Text="View - Fieldforcewise"></asp:ListItem>
                                        <asp:ListItem Value="li41">View - Brandwise <hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliProd" Text="Product"></asp:ListItem>
                                        <asp:ListItem Value="lim4" Text="Product Category"></asp:ListItem>
                                        <asp:ListItem Value="lim5" Text="Group"></asp:ListItem>
                                        <asp:ListItem Value="lim6" Text="Brand"></asp:ListItem>
                                        <asp:ListItem Value="lim7" Text="Product Detail"></asp:ListItem>
                                        <asp:ListItem Value="lim8" Text="Statewise - Rate Fixation"></asp:ListItem>
                                        <asp:ListItem Value="lim9" Text="Statewise - Rate View"></asp:ListItem>
                                        <asp:ListItem Value="li30" Text="Month/State/Productwise - Rate View"></asp:ListItem>
                                        <asp:ListItem Value="liSchem">Scheme Master<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="lim10">Field Force<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliDoc" Text="Doctor"></asp:ListItem>
                                        <asp:ListItem Value="lim11" Text="Doctor Category"></asp:ListItem>
                                        <asp:ListItem Value="lim12" Text="Speciality"></asp:ListItem>
                                        <asp:ListItem Value="lim13" Text="Class"></asp:ListItem>
                                        <asp:ListItem Value="lim14" Text="Campaign"></asp:ListItem>
                                        <asp:ListItem Value="lim15" Text="Qualification"></asp:ListItem>
                                        <asp:ListItem Value="lim16" Text="Chemists Category"></asp:ListItem>
                                        <asp:ListItem Value="liChClassList">Chemists Class<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="lim17">Input<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliFF">Field Force Entries</asp:ListItem>
                                       <%-- <asp:ListItem Value="liTown" Text="Town/City Master"></asp:ListItem>--%>
                                        <asp:ListItem Value="lim18" Text="Territory"></asp:ListItem>
                                        <asp:ListItem Value="lim19" Text="Listed Doctor View"></asp:ListItem>
                                        <asp:ListItem Value="li71" Text="Territory Bulk Deactivation"></asp:ListItem>
                                        <asp:ListItem Value="lim20" Text="Listed Doctor"></asp:ListItem>
                                        <asp:ListItem Value="li68" Text="Associate Doctor"></asp:ListItem>
                                        <asp:ListItem Value="lim21" Text="Chemist"></asp:ListItem>
                                        <asp:ListItem Value="lim22" Text="Hospital"></asp:ListItem>
                                        <asp:ListItem Value="lim23" Text="Unlisted Doctor"></asp:ListItem>
                                        <asp:ListItem Value="li19">Area Cluster-lat long<hr width="40%" /></asp:ListItem>
                                       <%-- <asp:ListItem Value="terr_tag" Text="Territory Tagging"></asp:ListItem>
                                        <asp:ListItem Value="li24" Text="Territory Tagging Entry"></asp:ListItem>
                                        <asp:ListItem Value="li25">Territory Tagging View<hr width="40%" /></asp:ListItem>--%>
                                        <asp:ListItem Value="ulliHol" Text="Statewise - Holiday Fixation"></asp:ListItem>
                                        <asp:ListItem Value="liHolEn" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="liHolVw">View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliStock">Stockist</asp:ListItem>
                                        <asp:ListItem Value="lim25" Text="Stockist Add"></asp:ListItem>
                                        <asp:ListItem Value="lim26" Text="Stockist Map"></asp:ListItem>
                                        <asp:ListItem Value="lim27" Text="Stockist View"></asp:ListItem>
                                        <asp:ListItem Value="limStock" Text="Entry Status I"></asp:ListItem>
                                        <asp:ListItem Value="lim28" Text="Entry Status II"></asp:ListItem>
                                        <asp:ListItem Value="lim29" Text="Stockist - HQ Creation"></asp:ListItem>
                                        <asp:ListItem Value="lim30" Text="Stockist - HQ Updation"></asp:ListItem>
                                        <asp:ListItem Value="lisprstk" Text="Stockist - Create & Map"></asp:ListItem>
                                        <asp:ListItem Value="liSSRpt101">At a Glance<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliExpense">Expense</asp:ListItem>
                                        <asp:ListItem Value="lim31" Text="SFC Updation"></asp:ListItem>
                                        <asp:ListItem Value="lim32" Text="SFC View"></asp:ListItem>
                                        <asp:ListItem Value="li88" Text="SFC Download(MR)"></asp:ListItem>
                                        <asp:ListItem Value="li89" Text="SFC Download(MGR)"></asp:ListItem>
                                        <asp:ListItem Value="lim33" Text="Allowance Fixation"></asp:ListItem>
                                        <asp:ListItem Value="liAllw" Text="Allowance Fixation View"></asp:ListItem>
                                        <asp:ListItem Value="lim34" Text="Wrk Type Wise - Allowance Fix"></asp:ListItem>
                                        <asp:ListItem Value="lim35" Text="Fixed/Variable Expense Parameter"></asp:ListItem>
                                        <asp:ListItem Value="liExps">Expense Setup<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliMGE">Manager Expense</asp:ListItem>
                                        <asp:ListItem Value="limMGR31">Allowance Fixation (Automatic)<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliCRM">Doctor - Service CRM</asp:ListItem>
                                        <asp:ListItem Value="limCRM101" Text="Doctor Service CRM - Approval"></asp:ListItem>
                                        <asp:ListItem Value="limCRM102" Text="Doctor Service CRM - Status"></asp:ListItem>
                                        <asp:ListItem Value="limCRM103" Text="Doctor Service CRM - Analysis"></asp:ListItem>
                                        <asp:ListItem Value="limCRMAdmin">CRM - Service Entry<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="li15Comp">Competitor Info<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ullipersonal" Text="Personal Details"></asp:ListItem>
                                        <asp:ListItem Value="li15" Text="Entry"></asp:ListItem>
                                         <asp:ListItem Value="li20" Text="View"></asp:ListItem>
                                        <asp:ListItem Value="li200">Status<hr width="40%" /></asp:ListItem>

                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkActive" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="ulliApp">Approval</asp:ListItem>
                                        <asp:ListItem Value="liA1" Text="Listed dr Addition Approval"></asp:ListItem>
                                        <asp:ListItem Value="liA2" Text="Listed Dr Deactivation Approval"></asp:ListItem>
                                        <asp:ListItem Value="liA3" Text="TP Approval"></asp:ListItem>
                                        <asp:ListItem Value="liA4" Text="DCR Approval"></asp:ListItem>
                                        <asp:ListItem Value="liA5" Text="Leave Approval"></asp:ListItem>
                                        <asp:ListItem Value="ulliExApp" Text="Expense"></asp:ListItem>
                                        <asp:ListItem Value="LiConsView">Consolidated View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="LiCPBE13">Chemist-Productwise Business</asp:ListItem>
                                        <asp:ListItem Value="liCPBE14" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="liCPBE15">View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ullichemBus">Chemist Business Valuewise</asp:ListItem>
                                        <asp:ListItem Value="lichemb1" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="lichemb2">View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliDocBus">Doctor Business</asp:ListItem>
                                        <asp:ListItem Value="liA7" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="liA8">View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliSamDes">Sample Despatch</asp:ListItem>
                                        <asp:ListItem Value="liA9" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="liA10" Text="Edit"></asp:ListItem>
                                        <asp:ListItem Value="liA11" Text="Delete"></asp:ListItem>
                                        <asp:ListItem Value="liA12" Text="View"></asp:ListItem>
                                        <asp:ListItem Value="liA13">Status<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliInDes">Input Despatch</asp:ListItem>
                                        <asp:ListItem Value="liA14" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="liA15" Text="Edit"></asp:ListItem>
                                        <asp:ListItem Value="liA16" Text="Delete"></asp:ListItem>
                                        <asp:ListItem Value="liA17" Text="View"></asp:ListItem>
                                        <asp:ListItem Value="liA18">Status<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliTarget">Target Fixation</asp:ListItem>
                                        <asp:ListItem Value="liA19" Text="Target Fixation Productwise Entry"></asp:ListItem>
                                        <asp:ListItem Value="liA20" Text="Target Fixation Productwise View"></asp:ListItem>
                                        <asp:ListItem Value="liTFV11" Text="Target Fixation Valuewise Entry"></asp:ListItem>
                                        <asp:ListItem Value="liTFV12" Text="Fixation Valuewise View"></asp:ListItem>
                                        <asp:ListItem Value="TarvsSal">Target Vs Sales<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="Li4">RCPA</asp:ListItem>
                                        <asp:ListItem Value="li6" Text="RCPA Entry"></asp:ListItem>
                                        <asp:ListItem Value="li7">RCPA View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliLeave">Leave Entitlement</asp:ListItem>
                                        <asp:ListItem Value="liA21" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="liA22" Text="View"></asp:ListItem>
                                        <asp:ListItem Value="li199">Analysis<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="LiDocBusVal">Doctor Business Valuewise</asp:ListItem>
                                        <asp:ListItem Value="liDocBusVwEntry" Text="Doctor Business Valuewise Entry"></asp:ListItem>
                                        <asp:ListItem Value="liDocBusVwView">Doctor Business Valuewise View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="liA23" Text="Login Details"></asp:ListItem>
                                        <asp:ListItem Value="li1Audit" Text="Audit Report"></asp:ListItem>
                                        <asp:ListItem Value="lilogin" Text="Login Into Fieldforce"></asp:ListItem>
                                        <asp:ListItem Value="Li600" Text="Secondary Sales Entry"></asp:ListItem>
                                        <asp:ListItem Value="ulliSFE">KPI - SFE<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliTask" Text="Task Management"></asp:ListItem>
                                        <asp:ListItem Value="liTaskM" Text="Mode Creation"></asp:ListItem>
                                        <asp:ListItem Value="li31">Task Assign<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliact" Text="Activity"></asp:ListItem>
                                        <asp:ListItem Value="li26" Text="Master & Screen Creation"></asp:ListItem>
                                        <asp:ListItem Value="li28" Text="Status"></asp:ListItem>
                                        <asp:ListItem Value="li91">Coaching<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="Li48" Text="Manager Missed Call"></asp:ListItem>
                                        <asp:ListItem Value="li49" Text="Setup"></asp:ListItem>
                                        <asp:ListItem Value="li50">View<hr width="40%" /></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkAcReports" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="ulliRoute" Text="Route Plan"></asp:ListItem>
                                        <asp:ListItem Value="liAR1" Text="Route Plan View"></asp:ListItem>
                                        <asp:ListItem Value="liAR2">Route Plan Status<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliTP" Text="TP"></asp:ListItem>
                                        <asp:ListItem Value="liAR3" Text="TP Consolidated View"></asp:ListItem>
                                        <asp:ListItem Value="liAR4" Text="TP View"></asp:ListItem>
                                        <asp:ListItem Value="liAR5" Text="TP Status"></asp:ListItem>
                                        <asp:ListItem Value="li14">Datewise<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliDCR" Text="DCR"></asp:ListItem>
                                        <asp:ListItem Value="liAR6" Text="DCR View"></asp:ListItem>
                                        <asp:ListItem Value="liAR7" Text="DCR Status"></asp:ListItem>
                                        <asp:ListItem Value="liAR8" Text="DCR Not Approved"></asp:ListItem>
                                        <asp:ListItem Value="liAR9" Text="DCR Not Submitted"></asp:ListItem>
                                        <asp:ListItem Value="liModCnt" Text="Count - Modewise"></asp:ListItem>
                                        <asp:ListItem Value="liARDCR10" Text="Approve/Reject"></asp:ListItem>
                                        <asp:ListItem Value="li43" Text="Time Status"></asp:ListItem>
                                        <asp:ListItem Value="li47">Time Status II<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ullibook" Text="Order Booking"></asp:ListItem>
                                        <asp:ListItem Value="li3bookStatus" Text="Status"></asp:ListItem>
                                        <asp:ListItem Value="li2bookview">View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ullisurvey" Text="Survey"></asp:ListItem>
                                        <asp:ListItem Value="li74" Text="Question Creation"></asp:ListItem>
                                        <asp:ListItem Value="li75" Text="Updation"></asp:ListItem>
                                        <asp:ListItem Value="li76">View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="li82">Customized Report<hr width="40%" /></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkMIS" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="ulliMgrAly" Text="Manager Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMis1" Text="HQ - Coveragewise"></asp:ListItem>
                                        <asp:ListItem Value="liMis2" Text="Coverage Analysis 1"></asp:ListItem>
                                        <asp:ListItem Value="liMis3" Text="Coverage Analysis 2"></asp:ListItem>
                                        <asp:ListItem Value="liMis4" Text="Joint Workwise"></asp:ListItem>
                                        <asp:ListItem Value="liMis5" Text="FieldWork Manager - Analysis"></asp:ListItem>
                                        <asp:ListItem Value="li11" Text="Coverage Analysis(Mgr)"></asp:ListItem>
                                        <asp:ListItem Value="li60">HQ wise Visit<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliRprt" Text="Report"></asp:ListItem>
                                        <asp:ListItem Value="li65" Text="Primary Sales Consolidated"></asp:ListItem>
                                        <asp:ListItem Value="liHprim">HQ Wise Performance Data<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliAnaly" Text="Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMis6" Text="DCR Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMis7" Text="Visit Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMis8" Text="POB Wise"></asp:ListItem>
                                        <asp:ListItem Value="li3" Text="POB Wise - Periodically"></asp:ListItem>
                                        <asp:ListItem Value="liMisCon" Text="Work Hygiene Report"></asp:ListItem>
                                        <asp:ListItem Value="li18" Text="Discipline Coverage Report"></asp:ListItem>
                                        <asp:ListItem Value="li42">Divisionwise Effort Analysis<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="liMis9">Missed Call Report<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliSingle" Text="Single Analysis"></asp:ListItem>
                                        <asp:ListItem Value="li8doc" Text="Doctor - Analysis"></asp:ListItem>
                                        <asp:ListItem Value="li10Rep" Text="Rep Vs Manager"></asp:ListItem>
                                        <asp:ListItem Value="li17" Text="Review Report"></asp:ListItem>
                                        <asp:ListItem Value="li18Ass" Text="Assessment Report"></asp:ListItem>
                                        <asp:ListItem Value="li90">Assessment Report - MGR<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliPob" Text="POB/Rx"></asp:ListItem>
                                        <asp:ListItem Value="li77" Text="Listed Dr/Chemist(Product wise)"></asp:ListItem>
                                        <asp:ListItem Value="li78" Text="Listed Dr/Chemist(Fieldforce wise)"></asp:ListItem>
                                        <asp:ListItem Value="li79" Text="Listed Dr/Chemist(Day wise)"></asp:ListItem>
                                        <asp:ListItem Value="li80">Listed Dr/Chemist Dump<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliHeat" Text="Heat Analysis"></asp:ListItem>
                                        <asp:ListItem Value="li51" Text="Not at all Visited Drs"></asp:ListItem>
                                        <asp:ListItem Value="li52" Text="Not at all Promoted Products"></asp:ListItem>
                                        <asp:ListItem Value="li53">Not at all Visited HQs<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliVisit" Text="Visit Details"></asp:ListItem>
                                        <asp:ListItem Value="liMis10" Text="Cat/Cls/Splty/LstDr Wise"></asp:ListItem>
                                        <asp:ListItem Value="liMis11" Text="Datewise"></asp:ListItem>
                                        <asp:ListItem Value="liMis12" Text="Doctorwise(Periodically)"></asp:ListItem>
                                        <asp:ListItem Value="liMis13" Text="Call Feedbackwise"></asp:ListItem>
                                        <asp:ListItem Value="liMis14" Text="Fixationwise(By Visit)"></asp:ListItem>
                                        <asp:ListItem Value="liMis15" Text="Based on Modewise"></asp:ListItem>
                                        <asp:ListItem Value="liMis16" Text="at a Glance"></asp:ListItem>
                                        <asp:ListItem Value="lblvacant" Text="Manager - Visit(Vacant HQ's)"></asp:ListItem>
                                        <asp:ListItem Value="liMis_Chm_Ul" Text="Chemist & UnListed Doctors"></asp:ListItem>
                                        <asp:ListItem Value="terrDrvisit">Territorywise - Listed Doctor Visit<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ullicore" Text="Core Drs"></asp:ListItem>
                                        <asp:ListItem Value="li39">Visit View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliSales" Text="Sales Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMis17" Text="Stock & Sales"></asp:ListItem>
                                        <asp:ListItem Value="liMis18" Text="Consolidated View"></asp:ListItem>
                                        <asp:ListItem Value="liMis19">Secondary Sales Report<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliCamp" Text="Campaign"></asp:ListItem>
                                        <asp:ListItem Value="liMis20" Text="Campaign View"></asp:ListItem>
                                        <asp:ListItem Value="liMis21">Campaign Status<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliProductEx" Text="Product Exposure"></asp:ListItem>
                                        <asp:ListItem Value="liMis22" Text="Product Exposure Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMis23" Text="Speciality/Category Wise"></asp:ListItem>
                                        <asp:ListItem Value="prdunlisted" Text="Analysis - Unlisted Doctor"></asp:ListItem>
                                        <asp:ListItem Value="liMis24">ListedDr - Productwise Visit<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliSamIn" Text="Sample/Input"></asp:ListItem>
                                        <asp:ListItem Value="liMis25" Text="Sample Issued - Fieldforce Wise"></asp:ListItem>
                                        <asp:ListItem Value="liMis26">Input Issued - Fieldforce Wise<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliStat" Text="Status"></asp:ListItem>
                                        <asp:ListItem Value="liMis27" Text="Delayed Status"></asp:ListItem>
                                        <asp:ListItem Value="activefield" Text="Leave - Active Fieldforce"></asp:ListItem>
                                        <asp:ListItem Value="Li1perio" Text="Leave - Periodically"></asp:ListItem>
                                        <asp:ListItem Value="liMis68">Mail<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliliMis29" Text="Exception TP"></asp:ListItem>
                                        <asp:ListItem Value="tpmr" Text="Tour Plan - Baselevel"></asp:ListItem>
                                        <asp:ListItem Value="tpmgr" Text="Tour Plan - Managers"></asp:ListItem>
                                        <asp:ListItem Value="tpglance">Exception - At a Glance<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliOpt" Text="Options"></asp:ListItem>
                                        <asp:ListItem Value="liMis29" Text="Resigned User Status"></asp:ListItem>
                                        <asp:ListItem Value="liMis30Join">Join/Left Details<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliDump" Text="Dump"></asp:ListItem>
                                        <asp:ListItem Value="li45" Text="Visit - Drs"></asp:ListItem>
                                        <asp:ListItem Value="li46" Text="Secondary Sale"></asp:ListItem>
                                        <asp:ListItem Value="li21" Text="Listeddr"></asp:ListItem>
                                        <asp:ListItem Value="li22" Text="Chemist"></asp:ListItem>
                                        <asp:ListItem Value="li72" Text="My Day Plan"></asp:ListItem>
                                        <asp:ListItem Value="lic83">Core Dr Visit Dump<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliDumpII" Text="Dump II"></asp:ListItem>
                                        <asp:ListItem Value="li33" Text="Sample Issued - Excel Download"></asp:ListItem>
                                        <asp:ListItem Value="li34" Text="Input Issued - Excel Download"></asp:ListItem>
                                        <asp:ListItem Value="li63prd" Text="Product Exposure Dump"></asp:ListItem>
                                        <asp:ListItem Value="li66cmp" Text="Campaign Wise Rx Dump"></asp:ListItem>
                                        <asp:ListItem Value="li333doc">Doctor-Chemists Sample - Excel Download<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliPrimary">Primary<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliBill" Text="Primary Bill"></asp:ListItem>
                                        <asp:ListItem Value="lib1" Text="Stockist View"></asp:ListItem>
                                        <asp:ListItem Value="lib2">Product View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="liQuizRes">Quiz Test Result<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="UlliLi1sum" Text="Summary"></asp:ListItem>
                                        <asp:ListItem Value="li23" Text="Day Wise Report"></asp:ListItem>
                                        <asp:ListItem Value="li27">Call Report Dump<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="Lidocaddde">Add/Deactive Status<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="Li85">Attendance Report<hr width="40%" /></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkOpt" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="liOp1">Change Password<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliVacant" Text="Vacant MR Login"></asp:ListItem>
                                        <asp:ListItem Value="liOp2" Text="Vacant MR Login Access"></asp:ListItem>
                                        <asp:ListItem Value="liOp3">Permission for Managers<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliUpdate" Text="Update/Delete"></asp:ListItem>
                                        <asp:ListItem Value="liOp5" Text="TP Delete"></asp:ListItem>
                                        <asp:ListItem Value="liOp6" Text="DCR Edit"></asp:ListItem>
                                        <asp:ListItem Value="liOp7" Text="SS Edit"></asp:ListItem>
                                        <asp:ListItem Value="liOp8" Text="Mail Delete"></asp:ListItem>
                                        <asp:ListItem Value="leavecancel" Text="Leave Cancellation"></asp:ListItem>
                                        <asp:ListItem Value="Li37" Text="Leave Conversion"></asp:ListItem>
                                        <asp:ListItem Value="Li1app_device" Text="Mob App - Device Id Deletion"></asp:ListItem>
                                        <asp:ListItem Value="Lisession" Text="Start/End Time Release"></asp:ListItem>
                                        <asp:ListItem Value="LiDrUNI" Text="Drs UNI No - Generation"></asp:ListItem>
                                        <asp:ListItem Value="Licmp_bus_Rst" Text="Business Process Lock Reset"></asp:ListItem>
                                        <asp:ListItem Value="Li81">TP Deviation-Release<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliSetup" Text="Basic Setups"></asp:ListItem>
                                        <asp:ListItem Value="liOp9" Text="Screen Access Rights"></asp:ListItem>
                                        <asp:ListItem Value="liOp10" Text="Base Level"></asp:ListItem>
                                        <asp:ListItem Value="liOp11" Text="Managers"></asp:ListItem>
                                        <asp:ListItem Value="liOp12" Text="Approval Mandatory"></asp:ListItem>
                                        <asp:ListItem Value="liOp13" Text="Managerwise Core Doctor Map"></asp:ListItem>
                                        <asp:ListItem Value="liOp14" Text="Screenwise Access"></asp:ListItem>   
                                        <asp:ListItem Value="liOp15" Text="Mail Folder Creation"></asp:ListItem>                                      
                                        <asp:ListItem Value="liOther" Text="Other Setup"></asp:ListItem>
                                        <asp:ListItem Value="li8" Text="Leave Setup"></asp:ListItem>                                        
                                        <asp:ListItem Value="li36" Text="Leave Policy Setup"></asp:ListItem>
                                        <asp:ListItem Value="lidelock">Device Lock<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliAppSet" Text="App Setups"></asp:ListItem>
                                        <asp:ListItem Value="liOp16" Text="Call Feedback"></asp:ListItem>
                                        <asp:ListItem Value="liOp17" Text="Call Remarks Templates"></asp:ListItem>
                                        <asp:ListItem Value="li10" Text="Gps/Geofence & Tagg Deletion"></asp:ListItem>
                                        <asp:ListItem Value="liOp18">Notification Message<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliSecSet" Text="SS Setups"></asp:ListItem>
                                        <asp:ListItem Value="liOp19" Text="Seconday Sale Setup 1"></asp:ListItem>
                                        <asp:ListItem Value="liOp20" Text="Seconday Sale Setup 2"></asp:ListItem>
                                        <asp:ListItem Value="liOp21">Seconday Sale Setup 3<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="liOp22">Mail Box<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ullicusupl" Text="Customer Upload"></asp:ListItem>
                                        <asp:ListItem Value="lilstdr" Text="Listed Doctor"></asp:ListItem>
                                        <asp:ListItem Value="liChem" Text="Chemist"></asp:ListItem>
                                        <asp:ListItem Value="liLstSample" Text="Sample"></asp:ListItem>
                                        <asp:ListItem Value="liLstInput" Text="Input"></asp:ListItem>
                                        <asp:ListItem Value="liLstTarget">Target<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliInUp" Text="Information Upload"></asp:ListItem>
                                        <asp:ListItem Value="liOp23" Text="Flash News"></asp:ListItem>
                                        <asp:ListItem Value="liOp24" Text="Notice Board"></asp:ListItem>
                                        <asp:ListItem Value="liOp25" Text="Quote"></asp:ListItem>
                                        <asp:ListItem Value="liOp26" Text="Talk to Us"></asp:ListItem>
                                        <asp:ListItem Value="liOp27" Text="File Upload"></asp:ListItem>
                                        <asp:ListItem Value="liOp28">User Manual Upload<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliUpld" Text="Upload"></asp:ListItem>
                                        <asp:ListItem Value="li67" Text="Territory"></asp:ListItem>
                                        <asp:ListItem Value="liOp31" Text="Chemist Upload"></asp:ListItem>
                                        <asp:ListItem Value="liOp32" Text="Chemist - Bulk"></asp:ListItem>
                                        <asp:ListItem Value="liOp33" Text="Field Force Upload"></asp:ListItem>
                                        <asp:ListItem Value="liOp34" Text="Stockist Upload"></asp:ListItem>
                                        <asp:ListItem Value="liOp35" Text="Product Upload"></asp:ListItem>
                                        <asp:ListItem Value="li4" Text="Product Rate"></asp:ListItem>
                                        <asp:ListItem Value="liOp37" Text="Payslip"></asp:ListItem>
                                        <asp:ListItem Value="lipayF" Text="Payslip Files Upload"></asp:ListItem>
                                        <asp:ListItem Value="li24DDSlide" Text="Slides Upload"></asp:ListItem>
                                        <asp:ListItem Value="li33Holoday" Text="Holiday Fixation Upload"></asp:ListItem>
                                        <asp:ListItem Value="liOp322" Text="Competitor - Bulk"></asp:ListItem>
                                        <asp:ListItem Value="li17">UnListed Doctor - Bulk Upload<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliTran" Text="Transaction Upload"></asp:ListItem>
                                        <asp:ListItem Value="libill" Text="Primary Bill"></asp:ListItem>
                                        <asp:ListItem Value="liTr2" Text="Sample Upload"></asp:ListItem>
                                        <asp:ListItem Value="liTr3" Text="Input Upload"></asp:ListItem>
                                        <asp:ListItem Value="li44" Text="Target - Valuewise"></asp:ListItem>
                                        <asp:ListItem Value="liTr4">Target Upload<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliImgUpld" Text="Image Upload"></asp:ListItem>
                                        <asp:ListItem Value="liOp38" Text="Home Page(Common For All)"></asp:ListItem>
                                        <asp:ListItem Value="liOp39">Home Page(FieldForcewise)<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="liOp40">Leave Status<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliTrans" Text="Transfers"></asp:ListItem>
                                        <asp:ListItem Value="liOp41" Text="Transfer - Master Details"></asp:ListItem>
                                        <asp:ListItem Value="li1Hq_transfer" Text="Transfer - HQ (MGR)"></asp:ListItem>
                                        <asp:ListItem Value="liOp42">Convert Unlisted Drs - Listed Drs<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="liOp43" Text="Release - Missing Dates / Delay"></asp:ListItem>
                                        <asp:ListItem Value="liOp44" Text="PaySlip View"></asp:ListItem>
                                        <asp:ListItem Value="liOp45" Text="Primary View"></asp:ListItem>
                                        <asp:ListItem Value="LocFin">Location Finder<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="liQuiz101" Text="Quiz"></asp:ListItem>
                                        <asp:ListItem Value="liQuiz_CA102" Text="Quiz Category"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </center>
                <br />
                <center>
                    <asp:Button ID="btnSave" runat="server" Text="Save" OnClick="btnSave_Click" BackColor="LightBlue" Visible="false"
                        Width="70px" />
                </center>
            </asp:Panel>
            <br />
            <asp:Panel ID="pnlmgr" runat="server" Visible="false">
                <center>
                    <asp:Panel ID="Panel2" runat="server">
                        <table cellpadding="4" cellspacing="4" align="center" style="border: solid 1px #347C17; border-collapse: collapse"
                            width="70px">
                            <tr style="border: solid 1px">
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black"
                                    align="center">Information
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Activities
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">MIS Reports
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Option
                                </td>
                            </tr>
                            <tr style="border: solid 1px">
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="chkInf" DataTextField="Menu_Name" runat="server" RepeatDirection="Vertical"
                                        RepeatColumns="1" BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5"
                                        Width="200px" Font-Names="Calibri">
                                        <asp:ListItem Value="liIn1" Text="Product Information"></asp:ListItem>
                                        <asp:ListItem Value="ulliUnDoc" Text="unlisted doctor details"></asp:ListItem>
                                        <asp:ListItem Value="limrin9" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="limrin10" Text="view"></asp:ListItem>
                                        <asp:ListItem Value="Liun22" Text="Associate Doctor Details Entry"></asp:ListItem>
                                        <asp:ListItem Value="liIn2" Text="Subordinate Detail"></asp:ListItem>
                                        <asp:ListItem Value="ulliMas" Text="Master View"></asp:ListItem>
                                        <asp:ListItem Value="liIn3" Text="Listed Doctor View"></asp:ListItem>
                                        <asp:ListItem Value="li21" Text="Dr Approval - Pending Count"></asp:ListItem>
                                        <asp:ListItem Value="liIn4" Text="Chemist View"></asp:ListItem>
                                        <asp:ListItem Value="liIn5" Text="Hospital View"></asp:ListItem>
                                        <asp:ListItem Value="liIn6" Text="Unlisted Doctor View"></asp:ListItem>
                                        <asp:ListItem Value="Li9" Text="Field Force Entries"></asp:ListItem>
                                        <asp:ListItem Value="ulliApp" Text="Approvals"></asp:ListItem>
                                        <asp:ListItem Value="liIn7" Text="Listed Dr Addition Approval"></asp:ListItem>
                                        <asp:ListItem Value="liIn8" Text="Listed Dr DeActivation Approval"></asp:ListItem>
                                        <asp:ListItem Value="liIn9" Text="TP Approval"></asp:ListItem>
                                        <asp:ListItem Value="liIn12" Text="Secondary Sales Approval"></asp:ListItem>
                                        <asp:ListItem Value="liIn101" Text="Doctor Service CRM Approval"></asp:ListItem>
                                        <asp:ListItem Value="liIn102" Text="Doctor Service CRM Status"></asp:ListItem>
                                        <asp:ListItem Value="liIn13" Text="Doctor - Speciality List"></asp:ListItem>
                                        <asp:ListItem Value="liIn14" Text="Holiday List"></asp:ListItem>
                                        <asp:ListItem Value="liIn15" Text="Listed Doctor Approval Status"></asp:ListItem>
                                        <asp:ListItem Value="liIn16" Text="Unlisted Dr Convert to Listed Dr"></asp:ListItem>
                                        <asp:ListItem Value="liSFCVw1" Text="SFC View"></asp:ListItem>
                                        <asp:ListItem Value="ulliMGRStock" Text="Stockist Details"></asp:ListItem>
                                        <asp:ListItem Value="liSSMGRRpt101" Text="At a Glance"></asp:ListItem>
                                        <asp:ListItem Value="LiPersnl" Text="Personal Details"></asp:ListItem>
                                        <asp:ListItem Value="li5" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="li6" Text="View"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="chkmgrAct" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="ulliRo" Text="Territory"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct1" Text="Territory View"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct2" Text="Territory Status"></asp:ListItem>
                                        <asp:ListItem Value="ulliTP" Text="TP"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct3" Text="Consolidated View"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct4" Text="TP Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct6" Text="TP View"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct7" Text="TP Status"></asp:ListItem>
                                        <asp:ListItem Value="ulliDCR" Text="DCR"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct8" Text="DCR Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct9" Text="DCR View"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct10" Text="DCR Status"></asp:ListItem>
                                        <asp:ListItem Value="li4" Text="Approval Status"></asp:ListItem>
                                        <asp:ListItem Value="li43" Text="Time Status"></asp:ListItem>
                                        <asp:ListItem Value="ulliInDes" Text="Input Despatch"></asp:ListItem>
                                        <asp:ListItem Value="liA17" Text="View"></asp:ListItem>
                                        <asp:ListItem Value="liA18" Text="Status"></asp:ListItem>
                                        <asp:ListItem Value="ulliTarget" Text="Target View"></asp:ListItem>
                                        <asp:ListItem Value="ulliEX" Text="Expense"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct11" Text="Expense Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMgrAct12" Text="Expense View"></asp:ListItem>
                                        <asp:ListItem Value="li2" Text="Actual Expense View"></asp:ListItem>
                                        <asp:ListItem Value="liTaskMgr" Text="Task Management"></asp:ListItem>
                                        <asp:ListItem Value="ulliDocBus" Text="Doctor Business Productwise"></asp:ListItem>
                                        <asp:ListItem Value="liA7" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="liA8" Text="View"></asp:ListItem>
                                        <asp:ListItem Value="ulliact" Text="Activity Status"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkMgrMis" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="ulliDoc" Text="Doctor Details View"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis2" Text="Fieldforce Status"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis3" Text="Call Average View"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis4" Text="Work Type View Status"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis5" Text="Missed Call Report"></asp:ListItem>
                                        <asp:ListItem Value="ulliVisit" Text="Visit Details"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis6" Text="Cat/Cls/Splty/LstDr Wise"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis7" Text="Visit Detail - Datewise"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis8" Text="Doctorwise(Periodically)"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis9" Text="Call Feedbackwise"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis10" Text="Fixationwise(By Visit)"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis11" Text="Based on Modewise"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis12" Text="at a Glance"></asp:ListItem>
                                        <asp:ListItem Value="liMis_Chm_Ul" Text="Chemist & UnListed Doctors"></asp:ListItem>
                                        <asp:ListItem Value="ulliMgrSS" Text="Secondary Sale"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis14" Text="Secondary Sales Entry Status"></asp:ListItem>
                                        <asp:ListItem Value="limgrCon" Text="Stock & Sales Consolidated"></asp:ListItem>
                                        <asp:ListItem Value="limgrSR" Text="Mode wise"></asp:ListItem>
                                        <asp:ListItem Value="ulliAnl" Text="Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis15" Text="DCR Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis16" Text="HQ - Coveragewise"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis17" Text="Coverage Analysis 1"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis18" Text="Coverage Analysis 2"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis19" Text="Joint Workwise"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis20" Text="Visit Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liclsView" Text="Class wise - View"></asp:ListItem>
                                        <asp:ListItem Value="ulliRprt" Text="Report"></asp:ListItem>
                                        <asp:ListItem Value="li65" Text="Primary Sales Consolidated"></asp:ListItem>
                                        <asp:ListItem Value="liHprim" Text="HQ Wise Performance Data"></asp:ListItem>
                                        <asp:ListItem Value="ulliProd" Text="Product Exposure"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis21" Text="Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis22" Text="Speciality/Category Wise"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis23" Text="ListedDr - Productwise Visit"></asp:ListItem>
                                        <asp:ListItem Value="prdunlisted" Text="Analysis - Unlisted Doctor"></asp:ListItem>
                                        <asp:ListItem Value="Li1" Text="Priority Wise"></asp:ListItem>
                                        <asp:ListItem Value="Li19" Text="Chemist Product Qty Wise Sale"></asp:ListItem>
                                        <asp:ListItem Value="ulliSamIn" Text="Sample / Input"></asp:ListItem>
                                        <asp:ListItem Value="liMis25" Text="Sample Issued - Fieldforce Wise"></asp:ListItem>
                                        <asp:ListItem Value="liMis26" Text="Input Issued - Fieldforce Wise"></asp:ListItem>
                                        <asp:ListItem Value="ulliCamp" Text="Campaign"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis24" Text="Campaign View"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis25" Text="Campaign Status"></asp:ListItem>
                                        <asp:ListItem Value="ullitpExp" Text="Exception"></asp:ListItem>
                                        <asp:ListItem Value="liMgrMis26" Text="TP - Baselevel"></asp:ListItem>
                                        <asp:ListItem Value="tpmgr" Text="TP - Managers"></asp:ListItem>
                                        <asp:ListItem Value="ullidump" Text="Dump"></asp:ListItem>
                                        <asp:ListItem Value="li63" Text="Product Exposure Dump"></asp:ListItem>
                                        <asp:ListItem Value="li66" Text="Campaign Wise Rx Dump"></asp:ListItem>
                                        <asp:ListItem Value="lic83" Text="Core Dr Visit Dump"></asp:ListItem>
                                        <asp:ListItem Value="ulliHeat" Text="Heat Analysis"></asp:ListItem>
                                        <asp:ListItem Value="li51" Text="Not at all Visited Drs"></asp:ListItem>
                                        <asp:ListItem Value="li52" Text="Not at all Promoted Products"></asp:ListItem>
                                        <asp:ListItem Value="li53" Text="Not at all Visited HQs"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkMgrOpt" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="liMgrOpt1" Text="Change Password"></asp:ListItem>
                                        <asp:ListItem Value="liMgrOpt2" Text="Mail Box"></asp:ListItem>
                                        <asp:ListItem Value="liMgrOpt3" Text="Files Download"></asp:ListItem>
                                        <asp:ListItem Value="liMgrOpt4" Text="User Manual - View"></asp:ListItem>
                                        <asp:ListItem Value="liMgrOpt5" Text="Vacant - MR Login Access"></asp:ListItem>
                                        <asp:ListItem Value="ulliLeave" Text="Leave"></asp:ListItem>
                                        <asp:ListItem Value="liMgrOpt6" Text="Leave Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMgrOpt7" Text="Leave Status"></asp:ListItem>
                                       <asp:ListItem Value="li8tpdev" Text="TP Deviation - Release"></asp:ListItem>
                                        <asp:ListItem Value="liMgrOpt8" Text="Payslip View"></asp:ListItem>
                                        <asp:ListItem Value="lipayF" Text="Payslip File View"></asp:ListItem>
                                        <asp:ListItem Value="Li7" Text="Status View"></asp:ListItem>
                                        <asp:ListItem Value="ullimgrcoredr" Text="Managerwise Core Doctor"></asp:ListItem>
                                        <asp:ListItem Value="li12" Text="Mapping"></asp:ListItem>
                                        <asp:ListItem Value="li13" Text="View"></asp:ListItem>
                                        <asp:ListItem Value="liMrOpt7" Text="Doctor - Campaign Map"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </center>
            </asp:Panel>
            <br />
            <center>
                <asp:Button ID="btnMgr" runat="server" Text="Save MGR" Width="100px" Visible="false"
                    BackColor="LightBlue" OnClick="btnMgr_Click" />
            </center>
            <br />
            <asp:Panel ID="pnlMR" runat="server" Visible="false">
                <center>
                    <asp:Panel ID="pnlmrHome" runat="server">
                        <table cellpadding="4" cellspacing="4" align="center" style="border: solid 1px #347C17; border-collapse: collapse"
                            width="70px">
                            <tr style="border: solid 1px">
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black"
                                    align="center">Information
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Activities
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">MIS Reports
                                </td>
                                <td style="background-color: #98AFC7; color: White; font-weight: bold; font-family: Arial; border: solid 1px black;"
                                    align="center">Option
                                </td>
                            </tr>
                            <tr style="border: solid 1px">
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="chkMrInf" DataTextField="Menu_Name" runat="server" RepeatDirection="Vertical"
                                        RepeatColumns="1" BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5"
                                        Width="200px" Font-Names="Calibri">
                                        <asp:ListItem Value="liMRIn1" Text="Product Information"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn2" Text="Territory"></asp:ListItem>
                                        <asp:ListItem Value="ulliDoc" Text="Listed Doctor"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn3" Text="Listed Doctor Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn4" Text="Listed Doctor View"></asp:ListItem>
                                        <asp:ListItem Value="Li22" Text="Associate Doctor Entry"></asp:ListItem>
                                        <asp:ListItem Value="ulliChem" Text="Chemist"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn5" Text="Chemist Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn6" Text="Chemist View"></asp:ListItem>
                                        <asp:ListItem Value="ulliHos" Text="Hospital"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn7" Text="Hospital Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn8" Text="Hospital View"></asp:ListItem>
                                        <asp:ListItem Value="ulliUn" Text="UnListed Doctor"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn9" Text="Unlisted Doctor Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn10" Text="Unlisted Doctor View"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn11" Text="Doctor - Speciality List"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn12" Text="Holiday List"></asp:ListItem>
                                        <asp:ListItem Value="liMRIn13" Text="Listed Doctor Approval Status"></asp:ListItem>
                                        <asp:ListItem Value="liSFC" Text="SFC View"></asp:ListItem>
                                        <asp:ListItem Value="ullipersonal" Text="Personal Details"></asp:ListItem>
                                        <asp:ListItem Value="li9" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="li10" Text="View"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkMrAct" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="ulliTerr" Text="Territory"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct1" Text="Territory Normal"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct2" Text="Territory Classic (Categorywise)"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct3" Text="Territory View"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct4" Text="Territory Status"></asp:ListItem>
                                        <asp:ListItem Value="ulliTP" Text="TP"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct5" Text="TP Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct6" Text="TP View"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct7" Text="TP Status"></asp:ListItem>
                                        <asp:ListItem Value="ulliDCR" Text="DCR"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct8" Text="DCR Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct9" Text="DCR View"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct10" Text="DCR Status"></asp:ListItem>
                                        <asp:ListItem Value="ulliinputdes" Text="Input Despatch"></asp:ListItem>
                                        <asp:ListItem Value="liA17" Text="View"></asp:ListItem>
                                        <asp:ListItem Value="li18" Text="Status"></asp:ListItem>
                                        <asp:ListItem Value="ulliSS" Text="Secondary Sales"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct11" Text="Secondary Sale Entry"></asp:ListItem>
                                        <asp:ListItem Value="LiMrCPBE13" Text="Chemist-Productwise Business"></asp:ListItem>
                                        <asp:ListItem Value="liMrCPBE14" Text="Chemist-Productwise Business Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMrCPBE15" Text="Chemist-Productwise Business View"></asp:ListItem>
                                        <asp:ListItem Value="ulliMchemBus">Chemist Business Valuewise</asp:ListItem>
                                        <asp:ListItem Value="liMchemb1" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMchemb2">View<hr width="40%" /></asp:ListItem>
                                        <asp:ListItem Value="ulliBus" Text="Doctor Business"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct14" Text="Doctor Business Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMrAct15" Text="Doctor Business View"></asp:ListItem>
                                        <asp:ListItem Value="LiMRDocBusVal" Text="Doctor Business Valuewise"></asp:ListItem>
                                        <asp:ListItem Value="liMRDocBusVwEntry" Text="Doctor Business Valuewise Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMRDocBusVwView" Text="Doctor Business Valuewise View"></asp:ListItem>
                                        <asp:ListItem Value="ulliCRM" Text="Doctor Service CRM"></asp:ListItem>
                                        <asp:ListItem Value="liMrCRM101" Text="Doctor Service CRM Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMrCRM102" Text="Doctor Service CRM Status"></asp:ListItem>
                                        <asp:ListItem Value="liTaskMr" Text="Task Management"></asp:ListItem>
                                        <asp:ListItem Value="ulliorderbook" Text="Order Booking"></asp:ListItem>
                                        <asp:ListItem Value="li3book" Text="Entry"></asp:ListItem>
                                        <asp:ListItem Value="li2bookview" Text="View"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkMrMis" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="ulliDD" Text="Doctor Details View"></asp:ListItem>
                                        <asp:ListItem Value="ulliAnly" Text="Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis2" Text="DCR Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis3" Text="Visit Analysis"></asp:ListItem>
                                        <asp:ListItem Value="liPob" Text="POB Wise"></asp:ListItem>
                                        <asp:ListItem Value="liclsView" Text="Class wise - View"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis4" Text="Fieldforce Status"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis5" Text="Call Average View"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis6" Text="Work Type View Status"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis7" Text="Missed Call Report"></asp:ListItem>
                                        <asp:ListItem Value="ulliVis" Text="Visit Details"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis8" Text="Cat/Cls/Splty/LstDr Wise"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis9" Text="Visit Detail - Datewise"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis10" Text="Doctorwise(Periodically)"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis11" Text="Call Feedbackwise"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis12" Text="Fixationwise(By Visit)"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis13" Text="Based on Modewise"></asp:ListItem>
                                        <asp:ListItem Value="liMrMis14" Text="at a Glance"></asp:ListItem>
                                        <asp:ListItem Value="liMis_Chm_Ul" Text="Chemist & UnListed Doctors"></asp:ListItem>
                                        <asp:ListItem Value="ulliMrSV" Text="Secondary Sales View"></asp:ListItem>
                                        <asp:ListItem Value="limrCon" Text="Stock & Sales Consolidated"></asp:ListItem>
                                        <asp:ListItem Value="limrSR" Text="Mode wise"></asp:ListItem>
                                        <asp:ListItem Value="ulliSamIn" Text="Sample / Input"></asp:ListItem>
                                        <asp:ListItem Value="liMis25" Text="Sample Issued - Fieldforce Wise"></asp:ListItem>
                                        <asp:ListItem Value="liMis26" Text="Input Issued - Fieldforce Wise"></asp:ListItem>
                                        <asp:ListItem Value="ulliCamp" Text="Campaign View"></asp:ListItem>
                                        <asp:ListItem Value="ulliEx" Text="Exception TP"></asp:ListItem>
                                    </asp:CheckBoxList>
                                </td>
                                <td align="left" style="border: solid 1px; background-color: White">
                                    <asp:CheckBoxList ID="ChkMrOpt" runat="server" RepeatDirection="Vertical" RepeatColumns="1"
                                        BackColor="#FEFCFF" ForeColor="#7F525D" CellPadding="2" CellSpacing="5" Width="200px"
                                        Font-Names="Calibri">
                                        <asp:ListItem Value="liMrOpt1" Text="Change Password"></asp:ListItem>
                                        <asp:ListItem Value="liMrOpt2" Text="Mail Box"></asp:ListItem>
                                        <asp:ListItem Value="liMrOpt3" Text="Files Download"></asp:ListItem>
                                        <asp:ListItem Value="liMrOpt4" Text="User Manual - View"></asp:ListItem>
                                        <asp:ListItem Value="ulliLve" Text="Leave"></asp:ListItem>
                                        <asp:ListItem Value="liMrOpt5" Text="Leave Entry"></asp:ListItem>
                                        <asp:ListItem Value="liMrOpt6" Text="Leave Status"></asp:ListItem>
                                        <asp:ListItem Value="ullimgrcoredr" Text="Managerwise Core Doctor"></asp:ListItem>
                                        <asp:ListItem Value="li12" Text="Mapping"></asp:ListItem>
                                        <asp:ListItem Value="li13" Text="View"></asp:ListItem>
                                        <asp:ListItem Value="liMrOpt7" Text="Doctor - Campaign Map"></asp:ListItem>
                                        <asp:ListItem Value="liMrOpt8" Text="Payslip View"></asp:ListItem>
                                        <asp:ListItem Value="lipayF" Text="Payslip File View"></asp:ListItem>
                                        <asp:ListItem Value="LiMrSV008" Text="Status View"></asp:ListItem>

                                    </asp:CheckBoxList>
                                </td>
                            </tr>
                        </table>
                    </asp:Panel>
                </center>
            </asp:Panel>
            <br />
            <center>
                <asp:Button ID="btnMR" runat="server" Text="Save MR" Width="100px" Visible="false"
                    BackColor="LightBlue" OnClick="btnMR_Click" />
            </center>
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../Images/loader.gif" alt="" />
            </div>
        </div>
    </form>
</body>
</html>
