<%@ Control Language="C#" AutoEventWireup="true" CodeFile="MR_Menu.ascx.cs" Inherits="UserControl_MR_Menu" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<%--<link href="/css/MR.css" rel="stylesheet" type="text/css" />--%>
<!-- IE6-8 support of HTML5 elements -->
<!--[if lt IE 9]>
	<script src="//html5shim.googlecode.com/svn/trunk/html5.js"></script>
	<![endif]-->
<meta charset="utf-8">
<meta http-equiv="X-UA-Compatible" content="IE=edge">
<title>Welcome Corporate – HQ</title>
<meta name="description" content="">
<meta name="viewport" content="width=device-width, initial-scale=1">
<link rel="shortcut icon" type="image/png" href="../../../assets/images/logo.png" />

<link href="https://fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap"
    rel="stylesheet">
<link rel="stylesheet" href="../../../assets/css/font-awesome.min.css">
<link rel="stylesheet" href="../../../assets/css/nice-select.css">
<link rel="stylesheet" href="../../../assets/css/bootstrap.min.css">

<%--<link href="../assets/css/style.css" rel="stylesheet" />

<link href="../assets/css/bootstrap.min.css" rel="stylesheet" />
<link href="../assets/css/nice-select.css" rel="stylesheet" />
<link href="../assets/css/font-awesome.min.css" rel="stylesheet" />


<link href="../assets/css/responsive.css" rel="stylesheet" />

<link href="../assets/css/calender_checkbox.css" rel="stylesheet" />--%>
<link rel="stylesheet" href="../../../assets/css/style.css">
<link rel="stylesheet" href="../../../assets/css/responsive.css">

<link rel="stylesheet" href="../../../assets/css/Calender_CheckBox.css">


<style type="text/css">
    .menu {
        margin-top: 0px;
    }

    .BUTTON : hover {
        background-color: #A6A6D2;
    }

    .style3 {
        width: 99px;
    }

    .under {
        margin-top: 2px;
        text-decoration: underline;
    }

    .modal {
        position: fixed;
        top: 0;
        left: 0;
        background-color: gray;
        z-index: 99;
        opacity: 0.8;
        filter: alpha(opacity=80);
        -moz-opacity: 0.8;
        min-height: 100%;
        width: 100%;
    }

    .loading {
        font-family: Arial;
        font-size: 10pt;
        border: 5px solid #67CFF5;
        width: 200px;
        height: 100px;
        display: none;
        position: fixed;
        background-color: White;
        z-index: 999;
    }

    /*table, th, td {
        border: 0px;
    }*/

    .size {
        position: absolute;
        top: 0;
        left: 0;
        width: 100%;
        height: 50px;
    }

    body {
        /*font-family: Arial;
        font-size: 10pt;*/
    }

    .spc {
        padding-top: 5px;
        padding-bottom: 5px;
        padding-left: 5px;
    }

    .modalBackground {
        background-color: Black;
        filter: alpha(opacity=60);
        opacity: 0.6;
    }

    .modalPopup {
        background-color: #FFFFFF;
        width: 300px;
        border: 3px solid #0DA9D0;
        border-radius: 12px;
        padding: 0;
    }

        .modalPopup .header {
            background-color: #2FBDF1;
            height: 30px;
            color: White;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            border-top-left-radius: 6px;
            border-top-right-radius: 6px;
        }

        .modalPopup .body {
            padding: 10px;
            min-height: 50px;
            text-align: center;
            font-weight: bold;
        }

        .modalPopup .footer {
            padding: 6px;
        }

        .modalPopup .yes, .modalPopup .no {
            height: 23px;
            color: White;
            line-height: 23px;
            text-align: center;
            font-weight: bold;
            cursor: pointer;
            border-radius: 4px;
        }

        .modalPopup .yes {
            background-color: #2FBDF1;
            border: 1px solid #0DA9D0;
        }

        .modalPopup .no {
            background-color: #9F9F9F;
            border: 1px solid #5C5C5C;
        }

    .WebContainer {
        width: 100%;
        height: auto;
    }

    .dropdown-menu {
        float: right;
    }

    div {
        padding: 0px;
    }

    .navbar-brand {
        padding-top: .3125rem !important;
        padding-bottom: .3125rem !important;
        margin-right: 0rem;
    }

    .navbar-brand {
        padding: 0px 0px !important;
        padding-top: 0px !important;
    }

    .label1 {
        font-size: 15px !important;
        font-weight: 401 !important;
        color: black !important;
    }

    .justify-content-end {
        -webkit-box-pack: end !important;
        -ms-flex-pack: end !important;
        justify-content: flex-start !important;
    }

    .dropdown-item:focus, .dropdown-item:hover {
        background-color: #3c9be8 !important;
    }

    .navbar-brand {
        max-width: 125px !important;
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
<%--<script type="text/javascript" language="javascript">
    window.onload = function () {
        noBack();
    }
    function noBack() {
        window.history.forward();
    }
</script>--%>
<%--<asp:LinkButton ID="lnkFake" runat="server" />
<asp:ModalPopupExtender ID="mpeTimeout" BehaviorID="mpeTimeout" runat="server" PopupControlID="pnlPopup"
    TargetControlID="lnkFake" OkControlID="btnYes" CancelControlID="btnNo" BackgroundCssClass="modalBackground"
    OnOkScript="ResetSession()" OnCancelScript="ExSession()">
</asp:ModalPopupExtender>
<asp:Panel ID="pnlPopup" runat="server" CssClass="modalPopup" Style="display: none">
    <div class="header">
        Session Expiring!
    </div>
    <div class="body">
        Your Session will expire in&nbsp;<span id="seconds"></span>&nbsp;seconds.<br />
        Do you want to Continue?
               <span id="secondsIdle" style="visibility: hidden"></span>
    </div>
    <div class="footer" align="right">
        <asp:Button ID="btnYes" runat="server" Text="Yes" CssClass="yes" />
        <asp:Button ID="btnNo" runat="server" Text="No" CssClass="no" />
    </div>
</asp:Panel>
<script type="text/javascript">
    function SessionExpireAlert(timeout) {
        var seconds = timeout / 1000;
        document.getElementsByName("secondsIdle").innerHTML = seconds;
        document.getElementsByName("seconds").innerHTML = seconds;
        setInterval(function () {
            seconds--;
            document.getElementById("seconds").innerHTML = seconds;
            document.getElementById("secondsIdle").innerHTML = seconds;
        }, 1000);
        setTimeout(function () {
            //Show Popup before 20 seconds of timeout.
            $find("mpeTimeout").show();
        }, timeout - 120 * 1000);
        setTimeout(function () {
            window.location.replace("http://saneclm.info/");
        }, timeout);
    };
    function ResetSession() {
        //Redirect to refresh Session.
        window.location = window.location.href;
    }
    function ExSession() {
        window.location.replace("http://saneclm.info/");
    }
</script>--%>
<div class="Container">
    <div id="wrapper">
        <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
        </asp:ToolkitScriptManager>
        <header class="header-area clearfix">
            <div class="container">
                <div class="row">
                    <div class="col-lg-12 col-md-12 col-sm-12 col-xs-12">
                        <!---- Menu area start ---->
                        <nav class="navbar navbar-expand-md navbar-light p-0">
                            <a class="navbar-brand col-2" href="#">
                                <img id="img" runat="server" alt="" />
                            </a>
                            <div class="col-3">
                                <asp:Label ID="LblUser" CssClass="label1" ForeColor="Black" runat="server" Text="User">  </asp:Label>
                            </div>
                            <button class="navbar-toggler" type="button" data-toggle="collapse" data-target="#collapsibleNavbar">
                                <span class="navbar-toggler-icon"></span>
                            </button>
                            <div class="collapse navbar-collapse justify-content-end main-menu" id="collapsibleNavbar">
                                <ul id="menu" class="navbar-nav">
                                    <li class="nav-item"><a href="../../../../Default_MR.aspx" class="nav-link active" onclick="ShowProgress();">Home</a></li>
                                    <li class="nav-item dropdown"><a class="nav-link dropdown-toggle" href="#" id="A1" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">Information </a>
                                        <ul id="ul_Inf" runat="server" class="dropdown-menu" aria-labelledby="navbarDropdownMenuLink">
                                            <li id="liMRIn1" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ProductRate.aspx" onclick="ShowProgress();">Product Information</a></li>
                                            <li id="liMRIn2" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Territory/Territory.aspx" onclick="ShowProgress();">
                                                <asp:Label ID="lblTerritory" Text="Territory" runat="server"></asp:Label></a></li>
                                            <li id="ulliDoc" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Listed Doctor Details</a>
                                                <ul id="ululDoc" class="dropdown-menu" runat="server">
                                                    <li id="liMRIn3" runat="server"  visible="false"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/LstDoctorList.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    
                                                    <li id="li25" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/DoctorList_New.aspx" onclick="ShowProgress();">Entry</a></li>

                                                    <li id="liMRIn4" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/LstDoctorView.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li id="Li22" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Associate Doctor Details</a>
                                                <ul id="ul7" class="dropdown-menu" runat="server">
                                                    <li id="li23" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/AssociateLstDoctor.aspx" onclick="ShowProgress();">Entry</a></li>
                                                </ul>
                                            </li>
                                            <li id="liunique" class="dropdown-submenu" runat="server" visible="false"><a class="dropdown-item dropdown-toggle" href="#">Unique Drs</a>
                                                <ul id="ul2" class="dropdown-menu" runat="server">
                                                    <li id="li3" runat="server"><a class="dropdown-item" href="../../../MasterFiles/Common_Doctors/Common_Doctor_List_FDC.aspx" onclick="ShowProgress();">Creation</a></li>
                                                    <li id="li4" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/ListedDrEdit.aspx" onclick="ShowProgress();">Edit</a></li>
                                                    <li id="li6" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/ListedDrDeactivate.aspx" onclick="ShowProgress();">Deactivation</a></li>
                                                    <li id="li2" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/ListedDrReactivate.aspx" onclick="ShowProgress();">Reactivation</a></li>
                                                    <li id="li7" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/Listeddr_Prod_Map_New.aspx" onclick="ShowProgress();">ListedDr-Product Map</a></li>
                                                    <li id="li14" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/Listeddr_Chemists_Map.aspx" onclick="ShowProgress();">ListedDr-Chemist Map</a></li>
                                                    <%-- <li id="li6" runat="server"><a href="../../../MasterFiles/Common_Doctors/Unique_ListedDrDeactivate.aspx" onclick="ShowProgress();">Deacitivation</a></li>--%>
                                                    <li id="li5" runat="server"><a class="dropdown-item" href="../../../MasterFiles/Common_Doctors/UniqueDr_Approval_Pending.aspx" onclick="ShowProgress();">Unique DR - Approval Pending View</a></li>
                                                    <li id="li1" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/LstDoctorView.aspx" onclick="ShowProgress();">View</a></li>
                                                    <li id="li21" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/CommDr_Pend_Mrwise.aspx"
                                                        onclick="ShowProgress();">Dr Approval - Pending Count</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliChem" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Chemist Details</a>
                                                <ul id="ululChem" class="dropdown-menu" runat="server">
                                                    <li id="liMRIn5" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Chemist/ChemistList.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMRIn6" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Chemist/Chemist_Terr_View.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliHos" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Hospital Details</a>
                                                <ul id="ululHos" class="dropdown-menu" runat="server">
                                                    <li id="liMRIn7" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Hospital/HospitalList.aspx" onclick="ShowProgress();">Entry</a>
                                                    </li>
                                                    <li id="liMRIn8" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Hospital/Hospital_Terr_View.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliUn" class="dropdown-submenu" runat="server" visible="True"><a class="dropdown-item dropdown-toggle" href="#">Unlisted Doctor Details</a>
                                                <ul id="ululUn" class="dropdown-menu" runat="server">
                                                    <li id="liMRIn9" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/UnListedDoctor/UnLstDoctorList.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMRIn10" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/UnListedDoctor/Unlisteddr_Terr_View.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            
                                            <li id="lim22"  visible="false" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Hospital/HospitalList.aspx"
                                                        onclick="ShowProgress();">Hospital</a></li>   
                                             <li visible="false" id="Li110" runat="server" class="dropdown-submenu"><a class="dropdown-item dropdown-toggle" href="#">Others</a>
                                                <ul id="ul21" class="dropdown-menu" runat="server">
                                                          
                                                     <li id="li107" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDetails/CCUList.aspx" onclick="ShowProgress();">CCU</a></li>
                                                    <li id="li108" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDetails/ONCOList.aspx" onclick="ShowProgress();">ONCO</a></li>
                                                    <li id="li109" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDetails/PilesList.aspx" onclick="ShowProgress();">Piles Clinic Master</a></li>
                                                    <li id="li111" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDetails/DocVsHosCcuOncoPilesMap.aspx" onclick="ShowProgress();">Map</a></li>
                                                </ul>
                                            </li>

                                            <li id="liMRIn11" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Doctor_Spec_List.aspx">Doctor - Speciality List</a></li>
                                            <li id="liMRIn12" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/HolidayList_MR.aspx" onclick="ShowProgress();">Holiday List</a></li>
                                            <li id="liMRIn14" visible="false" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Stockist_List_MR.aspx" onclick="ShowProgress();">Stockist List</a></li>
                                            <li id="liMRIn13" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDr_Approval_Pending.aspx" onclick="ShowProgress();">Lst.Dr - Approval Pending View</a></li>
                                            <li id="liSFC" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Reports/Distance_fixation_view.aspx" onclick="ShowProgress();">SFC View</a></li>
                                            <li id="ullipersonal" runat="server" class="dropdown-submenu"><a class="dropdown-item dropdown-toggle" href="#">Personal Details</a>
                                                <ul id="ululpersonal" class="dropdown-menu" runat="server">
                                                    <li id="li9" runat="server"><a class="dropdown-item" href="../../MIS%20Reports/Employee_Application.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="li10" runat="server"><a class="dropdown-item" href="../../MIS%20Reports/Employee_Application_Zoom.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li  visible="false" id="li119" runat="server" ><a class="dropdown-item" href="../../../../MasterFiles/Options/Joining_Intimation.aspx" onclick="ShowProgress();">Joining Intimation</a></li>
                                        </ul>
                                    </li>
                                    <li id="Act" class="nav-item dropdown" runat="server"><a class="nav-link dropdown-toggle" href="#" id="A2" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">Activities </a>
                                        <ul id="ul_Act" runat="server" class="dropdown-menu" aria-labelledby="navbarDropdownMenuLink">
                                            <li id="ulliTerr" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">
                                                <asp:Label ID="lblTerritory1" Text="Territory" runat="server"></asp:Label>
                                            </a>
                                                <ul id="ululTerr" class="dropdown-menu" runat="server">
                                                    <li id="liMrAct1" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/RoutePlan.aspx" onclick="ShowProgress();">Normal</a></li>
                                                    <li id="liMrAct2" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/RoutePlan_Catgwise.aspx">Classic (Categorywise)</a></li>
                                                    <li id="liMrAct3" runat="server"><a class="dropdown-item" href="../../../MasterFiles/Reports/rptRoutePlan.aspx" onclick="ShowProgress();">View</a></li>
                                                    <li id="liMrAct4" runat="server"><a class="dropdown-item" href="../../../MasterFiles/Reports/RoutePlan_Status.aspx" onclick="ShowProgress();">Status</a></li>
                                                </ul>
                                            </li>
                                            <li id="listp" visible="false" runat="server"><a href="../../../../MasterFiles/MR/STP_Creation.aspx" onclick="ShowProgress();">STP Creation</a></li>
                                            <li id="ulliTP" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Tour Plan</a>
                                                <ul id="ululTP" class="dropdown-menu" runat="server">
                                                    <li id="liMrAct5"  runat="server" visible="false"><a  class="dropdown-item" href="../../../../MasterFiles/MR/TourPlan.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="li8"  runat="server" visible="false"><a  class="dropdown-item"  href="../../../../MasterFiles/MR/TourPlan_sbpl.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liTpTerr" visible="false" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/TP_Entry_Terr.aspx" onclick="ShowProgress();">Entry New</a></li>
                                                    <li id="listptp" visible="false" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/TP_ENTRY_STP.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="litp_auto" visible="false" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/TP_New.aspx" onclick="ShowProgress();">Entry New</a></li>
                                                    <li id="liMrAct6" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Report/TP_View_Report.aspx" onclick="ShowProgress();">View</a></li>
                                                    <li id="liMrAct7" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Report/TP_Status_Report.aspx" onclick="ShowProgress();">Status</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliDCR" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">DCR</a>
                                                <ul id="ululDCR" class="dropdown-menu" runat="server">
                                                    <li id="liMrAct8"  runat="server"><a class="dropdown-item" href="../../../../DCR/DCR_Entry.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMrAct9" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Reports/DCR_View.aspx" onclick="ShowProgress();">View</a></li>
                                                    <li id="liMrAct10" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/Reports/DCR_Status.aspx" onclick="ShowProgress();">Status</a></li>
                                                     <li id="liMrStatusGalpha" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/Reports/DCR_Status_Galpha.aspx" onclick="ShowProgress();">Status</a></li>
                                                </ul>
                                            </li>
                                             <li id="Li11" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Sample Despatch </a>
                                                <ul id="ul3" class="dropdown-menu" runat="server">
                                                    <li id="liA12" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/sampleproduct.aspx"
                                                        onclick="ShowProgress();">View</a> </li>
                                                  
                                                    <li id="li26" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/samplestatus_new.aspx"
                                                        onclick="ShowProgress();">Status</a> </li>
                                                </ul>
                                            </li>
                                            <li id="ulliinputdes" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Input Despatch </a>
                                                <ul id="ululinputdes" class="dropdown-menu" runat="server">
                                                   
                                                   
                                                    <li id="liA17" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/inputproduct.aspx"
                                                        onclick="ShowProgress();">View</a> </li>
                                                    
                                                    <li id="li18" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/inputstatus_new.aspx"
                                                        onclick="ShowProgress();">Status</a> </li>
                                                </ul>
                                            </li>
                                            <!--<li id="LiMR4" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">RCPA</a>
                                                <ul id="ulMR1" class="dropdown-menu" runat="server">
                                                    <li id="liMR5" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/RCPAList.aspx" onclick="ShowProgress();">Entry</a></li>
                                                </ul>
                                            </li>-->
                                            <li id="LiSPS28" runat="server" class="dropdown-submenu" visible="false"><a class="dropdown-item dropdown-toggle" href="#">Stockistwise Primary Sales</a>
                                                <ul id="ulSPS4" runat="server" class="dropdown-menu">
                                                    <li id="liSPS29" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Primary/Primary_Sales_Entry.aspx"
                                                        onclick="ShowProgress();">Entry</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliSS" class="dropdown-submenu" runat="server">
                                                <a class="dropdown-item dropdown-toggle" href="#">Secondary Sales</a>
                                                <ul id="ululSS" class="dropdown-menu" runat="server">
                                                    <li id="liMrAct11" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/SecSales/SecSalesEntry_New.aspx" onclick="ShowProgress();">Entry</a></li>

                                                     <li id="liSSUpload" runat="server" visible="false">
                            <a class="dropdown-item"  href="../../../../MasterFiles/MR/SecSales/SecSalesUpload.aspx" onclick="ShowProgress();">Statement Upload</a>
                        </li> 
                                                </ul>
                                            </li>
                                            <li id="liMrAnthem" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/MR/RptAutoExpense_RowWise_Anthem.aspx" onclick="ShowProgress();">Expense Statement</a></li>
                                            <li id="liMRRwExp" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/MR/RptAutoExpense_RowWise.aspx" onclick="ShowProgress();">Expense Statement</a></li>
                                            <li id="liMRRwTxt" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/MR/RptAutoExpense_RowWise_Textbox.aspx" onclick="ShowProgress();">Expense Statement</a></li>
                                             <li id="li15guts" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/MR/RptAutoExpense_RowWise_Textbox_guts.aspx" onclick="ShowProgress();">Expense Statement</a></li>
                                            <li id="liINDSWFT" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/MGR/RptAutoExpense_RowWise.aspx" onclick="ShowProgress();">Expense Statement</a></li>
                                            <li id="liExpsita" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/MR/RptAutoExpense_RowWise_Sitaram.aspx" onclick="ShowProgress();">Expense Statement</a></li>
                                            <li id="liExpLabalied" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/MR/RptAutoExpense_RowWise_Indchm.aspx" onclick="ShowProgress();">Expense Statement</a></li>
                                            <li id="liExpAurobindo" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/MR/RptAutoExpense_RowWise_AuroBindo_New.aspx" onclick="ShowProgress();">Expense Statement</a></li>
                                            <li id="liMrAct13" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Reports/RptAutoExpense_Approve_View.aspx" onclick="ShowProgress();">Actual Expense View</a></li>
                                            <li id="liActEXpAuroBindo" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/Reports/rptAutoexpense_Approve_View_AuroBindo.aspx" onclick="ShowProgress();">Actual Expense View</a></li>
                                            <li id="LiMrCPBE13" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Chemist-Productwise Business&raquo;</a>
                                                <ul id="ulMrCPBE3" class="dropdown-menu" runat="server">
                                                    <li id="liMrCPBE14" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/ChemistProductwiseBusinessEntry.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMrCPBE15" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/ChemistProductwiseBusinessView.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliBus" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Doctor Business Productwise</a>
                                                <ul id="ululBus" class="dropdown-menu" runat="server">
                                                    <li id="liMrAct14" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/DoctorProductBusinessEntry.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMrAct15" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/DoctorProductBusinessView.aspx" onclick="ShowProgress();">View</a></li>
                                                    <li id="limrdrbusaurobindo" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/DoctorProductBusinessView_AuroBindo.aspx" onclick="ShowProgress();">
                                View</a></li>
                                                </ul>
                                            </li>
                                              <li id="Li19" class="dropdown-submenu" runat="server" visible ="false"><a class="dropdown-item dropdown-toggle" href="#">Doctor Target & Potential Productwise</a>
                                                <ul id="ul6" class="dropdown-menu" runat="server">
                                                    <li id="li20" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/DoctorTargetPotentialEntry.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <%--<li id="li22" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/DoctorPotentialBusinessView.aspx" onclick="ShowProgress();">View</a></li>--%>
                                                </ul>
                                            </li>
                                            <li id="LiMRDocBusVal" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Doctor Business Valuewise</a>
                                                <ul id="ulMRDocBusVal" class="dropdown-menu" runat="server">
                                                    <li id="liMRDocBusVwEntry" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/DoctorBusinessValuewise_Entry.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMRDocBusVwView" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/DoctorBusinessValuewise_View.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliMchemBus" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Chemist Business Valuewise</a>
                                                <ul id="ululMchemBus" class="dropdown-menu" runat="server">
                                                    <li id="liMchemb1" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/ChemistBusinessValuewise_Entry.aspx"
                                                        onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMchemb2" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/ChemistBusinessValuewise_View.aspx"
                                                        onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliSamDes" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Sample Despatch</a>
                                                <ul id="ululSamDes" class="dropdown-menu" runat="server">
                                                    <li id="liA9" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/Samm.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liA10" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/edit.aspx" onclick="ShowProgress();">Edit</a></li>
                                                    <li id="liA13" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/samplestatus_New.aspx" onclick="ShowProgress();">Status</a> </li>
                                                </ul>
                                            </li>
                                            <li id="ulliInDes" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Input Despatch</a>
                                                <ul id="ululInDes" class="dropdown-menu" runat="server">
                                                    <li id="liA14" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/inpu.aspx" onclick="ShowProgress();">Entry </a></li>
                                                    <li id="liA15" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/inputedit.aspx" onclick="ShowProgress();">Edit </a></li>
                                                    <li id="liA18" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/Inputstatus_New.aspx" onclick="ShowProgress();">Status</a> </li>
                                                </ul>
                                            </li>
                                            <li id="ulliTarget" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Target </a>
                                                <ul id="ululTarget" class="dropdown-menu" runat="server">
                                                    <li id="liA20" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ActivityReports/TargetFixationView.aspx" onclick="ShowProgress();">View1</a></li>
                                                </ul>
                                            </li>
                                            <li id="li122" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/Options/SS_Entry_Stockistwise.aspx" onclick="ShowProgress();">SS Entry - Stockistwise</a></li>
                                            <li id="Li126" class="dropdown-submenu" runat="server" visible="false"><a class="dropdown-item dropdown-toggle" href="#">Proposed Doctor (CCL) Report </a>
                                                <ul id="ul25" class="dropdown-menu" style="left: -145%; width: 145%" runat="server">
                                                    <li id="li128" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/Listed_Dr_Ccl_Change_View.aspx"
                                                        onclick="ShowProgress();">CCL Changes Status</a></li>
                                                    <li id="li129" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/Listed_Dr_Ccl_View.aspx"
                                                        onclick="ShowProgress();">Doctor Addition Status Report</a></li>    
                                                </ul>
                                            </li>
                                            <li id="ulliCRM" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Doctor Service CRM</a>
                                                <ul id="ululCRM" class="dropdown-menu" runat="server">
                                                    <li id="liMrCRM101" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_New.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMrCRM102" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/ListedDoctor/Doctor_Service_CRM_Status.aspx" onclick="ShowProgress();">Status</a></li>
                                                </ul>
                                            </li>
                                            <li id="liTaskMr" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Task_Management_New/Task2.aspx" onclick="ShowProgress();">Task Management</a></li>
                                            <li id="ulliorderbook" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Order Booking</a>
                                                <ul id="ululorderbook" class="dropdown-menu" runat="server">
                                                    <li id="li3book" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Order_booking.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="li2bookview" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Order_Booking_View.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li id="LiSSHQ" class="dropdown-submenu" runat="server" visible="false"><a class="dropdown-item dropdown-toggle" href="#">SS-HQ</a>
                                                <ul id="ul1" class="dropdown-menu" runat="server">
                                                    <li id="li16" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SSHQ_Entry.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="li17" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SSHQView.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>

                                            <li id="Li5stp" class="dropdown-submenu" runat="server" visible="false"><a class="dropdown-item dropdown-toggle" href="#">STP</a>
                                                <ul id="ul4stp" class="dropdown-menu" runat="server">
                                                    <li id="li6stentry" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/STP_Creation.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="li7stview" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/STP_View_Mode.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                 <li id="ulliTP7" class="dropdown-submenu" runat="server" visible="false"><a class="dropdown-item dropdown-toggle" href="#">MTP</a>
                                                <ul id="ululTP7" class="dropdown-menu" runat="server">
                                                    <li id="listptp7" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/TP_ENTRY_STP.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMrAct67" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Report/TP_View_Report.aspx" onclick="ShowProgress();">View</a></li>
                                                    <li id="li24" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Report/TP_Status_Report.aspx" onclick="ShowProgress();">Status</a></li>
                                                </ul>
                                            </li>
                                             <li id="Lilisteddr" class="dropdown-submenu" runat="server" visible="false"><a class="dropdown-item dropdown-toggle" href="#">Listed doctor</a>
                                                <ul id="ul14" class="dropdown-menu" runat="server">
                                                    <li id="li86" runat="server"><a class="dropdown-item" href="../../../../masterfiles/activityReports/Revenue_at_a_glance.aspx" onclick="ShowProgress();">Revenue at a glance</a></li>
                                                </ul>
                                            </li>
                                        </ul>
                                    </li>
                                    <li id="Mis" class="nav-item dropdown" runat="server"><a class="nav-link dropdown-toggle" href="#" id="A3" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">MIS Reports</a>
                                        <ul id="ul_Mis" runat="server" class="dropdown-menu" aria-labelledby="navbarDropdownMenuLink">
                                            <li id="ulliDD" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Doctor Details</a>
                                                <ul id="ululDD" class="dropdown-menu" runat="server">
                                                    <li id="liMrMis1" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Reports/DoctorList_Reportaspx.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliAnly" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Analysis</a>
                                                <ul id="ululAnly" class="dropdown-menu" runat="server">
                                                    <li id="liMrMis2" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/DCR_Analysis.aspx" onclick="ShowProgress();">DCR</a></li>
                                                    <li id="liMrMis3" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/Visit_Month_Vertical_Wise.aspx" onclick="ShowProgress();">Visit Analysis</a></li>
                                                    <li id="liPob" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/AnalysisReports/Analysis_Pob_count.aspx" onclick="ShowProgress();">POB Wise</a></li>
                                                    <li id="li29" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/AnalysisReports/LP_count.aspx"
                                                        onclick="ShowProgress();">Productive Doctor Analysis</a></li>
                                                    <li id="liclsView" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/ClassWise_View.aspx"
                                                        onclick="ShowProgress();">Class wise - View</a></li>
                                                </ul>
                                            </li>
                                            <li id="liMrMis4" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Reports/MR_Status_Report.aspx" onclick="ShowProgress();">Fieldforce Status</a></li>
                                            <li id="liMrMis5" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Reports/CallAverage.aspx" onclick="ShowProgress();">Call Average View</a></li>
                                            <li id="liMrMis6" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Reports/frmWorkTypeStatusView.aspx" onclick="ShowProgress();">Work Type View Status </a></li>
                                            <li id="liMrMis7" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/AnalysisReports/Missed_Call.aspx" onclick="ShowProgress();">Missed Call Report</a></li>
                                            <li id="ulliVis" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Visit Details</a>
                                                <ul id="ululVis" class="dropdown-menu" runat="server">
                                                    <li id="liMrMis8" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/AnalysisReports/Visit_Details_Cat_Cls_Spclty_LstDr_Wise.aspx" onclick="ShowProgress();">Cat/Cls/Splty/LstDr Wise</a></li>
                                                    <li id="liMrMis9" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/VisitDetail_Datewise.aspx" onclick="ShowProgress();">Datewise</a></li>
                                                    <li id="liMrMis10" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/AnalysisReports/Listeddr_View_Period.aspx" onclick="ShowProgress();">Doctorwise(Periodically)</a></li>
                                                    <li id="liMrMis11" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/AnalysisReports/Callfeedback_Pobwise.aspx" onclick="ShowProgress();">Call Feedbackwise</a></li>
                                                    <li id="liMrMis12" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/Visit_Details_Fixation.aspx" onclick="ShowProgress();">Fixationwise(By Visit)</a></li>
                                                    <li id="liMrMis13" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/Visit_Details_Basedon_ModeWise.aspx" onclick="ShowProgress();">Based on Modewise</a></li>
                                                    <li id="liMrMis14" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/Visit_Details_At_a_Glance.aspx" onclick="ShowProgress();">at a Glance</a></li>
                                                    <li id="liMis_Chm_Ul" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/Visit_Details_Chmst_UnLstDr.aspx" onclick="ShowProgress();">Chemist & UnListed Doctors</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliMrSV" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Secondary Sales</a>
                                                <ul id="ululSS2" class="dropdown-menu" runat="server">
                                                    <li id="liMrMis15" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/Reports/SecSalesReport.aspx" onclick="ShowProgress();">View</a></li>
                                                    <li id="limrCon" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SecSaleReport/SecSalesReport.aspx" onclick="ShowProgress();">Stock & Sales Consolidated</a></li>
                                                    <li id="limrSR" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SecSaleReport/SalesAnalysis.aspx" onclick="ShowProgress();">Mode wise</a></li>
                                                </ul>
                                            </li>
                                               <li id="Li54" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Quality Reports </a>
                                                <ul id="ul10" class="dropdown-menu" runat="server">
                                                    <li id="li55" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SecSaleReport/Consolidated_Secondary_Report.aspx"
                                                        onclick="ShowProgress();">Consolidated Secondary</a></li>
                                                    <li id="li57" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SecSaleReport/Secondary_Recall_Degrowth.aspx"
                                                        onclick="ShowProgress();">Secondary, Recall & Degrowth</a></li>
                                                    <li id="li58" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SecSaleReport/Secondary_MTC_Breakup.aspx"
                                                        onclick="ShowProgress();">Secondary & MTC Breakup</a></li>
                                                    <li id="li59" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SecSaleReport/Doctorwise_MTC_vs_Support_Trend.aspx"
                                                        onclick="ShowProgress();">Doctorwise MTC vs Support Trend</a></li>
                                                    <li id="li61" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SecSaleReport/Brandwise_mtc_secondary.aspx"
                                                        onclick="ShowProgress();">Brandwise MTC &  Secondary</a></li>
                                                    <li id="li62" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SecSaleReport/Divisionwise_mtc_vs_support.aspx"
                                                        onclick="ShowProgress();">Divisionwise MTC vs Support</a></li>
                                                     <li id="li64" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/SecSaleReport/target_vs_achievement.aspx"
                                                        onclick="ShowProgress();">Target vs Achievement</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliSamIn" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Sample / Input</a>
                                                <ul id="ululSamIn" class="dropdown-menu" runat="server">
                                                    <li id="liMis25" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/sampleproduct_details.aspx" onclick="ShowProgress();">Sample Issued - Fieldforce Wise</a></li>
                                                    <li id="liMis26" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/SampleGift_details.aspx" onclick="ShowProgress();">Input Issued - Fieldforce Wise</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliCamp" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Campaign</a>
                                                <ul id="ululCamp" class="dropdown-menu" runat="server">
                                                    <li id="liMrMis16" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/ListeddrCamp_View.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliEx" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Exception</a>
                                                <ul id="ululEx" class="dropdown-menu" runat="server">
                                                    <li id="liMrMis17" runat="server"><a class="dropdown-item" href="../../../../MIS Reports/TP_Deviation.aspx" onclick="ShowProgress();">Tour Plan</a>
                                                    </li>
                                                </ul>
                                            </li>
                                            <li id="ulliBill" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Primary Bill</a>
                                                <ul id="ululBil" class="dropdown-menu" runat="server">
                                                    <li id="lib1sst" runat="server" visible="false"><a class="dropdown-item" href="../../../MasterFiles/AnalysisReports/Primary_Stk_Bill_View.aspx"
                                                        onclick="ShowProgress();">Stockist View</a></li>
                                                    <li id="lib2ppt" runat="server" visible="false"><a class="dropdown-item" href="../../../MasterFiles/AnalysisReports/Primary_Product_Bill_View.aspx"
                                                        onclick="ShowProgress();">Product View</a></li>
                                                    <li id="liStck" runat="server" visible="false"><a class="dropdown-item" href="../../../MasterFiles/Stock_Product.aspx" onclick="ShowProgress();">Sale - Stockist Wise</a></li>
                                                      <li id="li65" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/AnalysisReports/PrimarySale_Multi_Mnth_Dump.aspx"
                                                            onclick="ShowProgress();">Primary Sales Consolidated </a></li>
                                                </ul>
                                            </li>
                                            <li id="ulliSales" class="dropdown-submenu" runat="server" visible="false"><a class="dropdown-item dropdown-toggle" href="#">Sales Analysis </a>
                                                <ul id="ululSales" class="dropdown-menu" runat="server">
                                                <li id="li123" runat="server" visible="false"><a class="dropdown-item" href="../../../../MasterFiles/Reports/StockandSalesStatement.aspx"
                                                                                                        onclick="ShowProgress();">Stock & Sales Statement</a></li>
                                                    </ul>
                                                </li>
                                        </ul>
                                    </li>
                                    <li id="Option" class="nav-item dropdown" runat="server"><a class="nav-link dropdown-toggle" href="#" id="A4" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">Options</a>
                                        <ul id="ul_Opt" runat="server" class="dropdown-menu" aria-labelledby="navbarDropdownMenuLink">
                                            <li id="liMrOpt1" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Options/ChangePassword.aspx" onclick="ShowProgress();">
                                                <asp:Label ID="lblChange" runat="server" Text="Change Password"></asp:Label></a></li>
                                            <li id="liMrOpt2" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Mails/Mail_Head.aspx" onclick="ShowProgress();">Mail Box</a></li>
                                            <li id="liMrOpt3" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/FileUpload_MR.aspx" onclick="ShowProgress();">Files Download</a></li>
                                            <li id="liMrOpt4" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/UserManual_View.aspx" onclick="ShowProgress();">User Manual - View</a></li>
                                            <li id="ulliLve" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Leave</a>
                                                <ul id="ululLve" class="dropdown-menu" runat="server">
                                                    <li id="liMrOpt5" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/LeaveForm.aspx" onclick="ShowProgress();">Entry</a></li>
                                                    <li id="liMrOpt6" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Leave_Status.aspx" onclick="ShowProgress();">Status</a></li>
                                                </ul>
                                            </li>
                                            <li id="ullimgrcoredr" class="dropdown-submenu" runat="server"><a class="dropdown-item dropdown-toggle" href="#">Managerwise Core Doctor</a>
                                                <ul id="ululmgrcoredr" class="dropdown-menu" runat="server">
                                                    <li id="li12" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Options/Mgrwise_Core_Doc_Map.aspx" onclick="ShowProgress();">Mapping</a></li>
                                                    <li id="li13" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/AnalysisReports/Core_Drs.aspx" onclick="ShowProgress();">View</a></li>
                                                </ul>
                                            </li>
                                                   <li id="liMrOpt7"  runat="server"><a class="dropdown-item" href="../../../../MasterFiles/MR/Doctor-SubCategory-Map.aspx" onclick="ShowProgress();">Doctor - Campaign Map</a></li>
                          
                                            <li id="liMrOpt8" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Options/Payslip.aspx" onclick="ShowProgress();">
                                                <asp:Label ID="lblpay" runat="server" Text="Incentive/Payslip View"></asp:Label>
                                            </a></li>
<%--                                            <li id="lipayF" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Options/Payslip_File_View.aspx" onclick="ShowProgress();">PaySlip Files View</a></li>--%>

                                                                                        <li id="lipayF" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Options/Payslip_File_View.aspx" onclick="ShowProgress();">Incentive/Payslip</a></li>


                                            <li id="LiMrSV008" runat="server"><a class="dropdown-item" href="../../../../MasterFiles/Options/Status_View.aspx" onclick="ShowProgress();">Status View</a></li>
                                               <li id="lipdash" visible="false" runat="server"><a class="dropdown-item" href="../../../../Primary_Sale_at_a_Glance_Home.aspx"
                                                        onclick="ShowProgress();">Primary Dashboard - at a Glance</a></li>
                                        </ul>
                                    </li>
                                    <li class="nav-item">
                                        <a class="nav-link logout" href="../../../../Index.aspx" onclick="ShowProgress();">Logout</a>
                                    </li>
                                </ul>
                            </div>
                            <%--<div style="width: 5%;">
                                <asp:Panel ID="pnlQueries" runat="server" HorizontalAlign="Right" CssClass="mar_right">
                                    <asp:LinkButton ID="lnkQueries" runat="server" Text="Queries" ForeColor="Red" Font-Size="Medium" Font-Bold="true"></asp:LinkButton>
                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" CancelControlID="btnCancel"
                                        PopupControlID="Panel2" TargetControlID="lnkQueries" BackgroundCssClass="modalBackgroundNew">
                                    </asp:ModalPopupExtender>
                                    <asp:Panel ID="Panel2" runat="server" CssClass="modalPopupNew" Style="display: none">
                                        <div class="header">
                                            Queries
                                            <asp:ImageButton ID="imgbtnclosegift" runat="server" ImageUrl="~/Images/Close.gif" ImageAlign="Right" />
                                        </div>
                                        <div class="body">
                                            <table>
                                                <tr>
                                                    <td>
                                                        <asp:Label ID="lblprob" runat="server" SkinID="lblMand" Text="Queries File"></asp:Label>
                                                        <asp:DropDownList ID="ddlProb" runat="server" SkinID="ddlRequired">
                                                            <asp:ListItem Text="--Select the Problem--" Value="-1"></asp:ListItem>
                                                            <asp:ListItem Text="DCR" Value="0">
                                                            </asp:ListItem>
                                                            <asp:ListItem Text="TP" Value="1"></asp:ListItem>
                                                            <asp:ListItem Text="Others" Value="2"></asp:ListItem>
                                                        </asp:DropDownList>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td>
                                                        <asp:TextBox ID="txtQuery" runat="server" Width="330px" TextMode="MultiLine"></asp:TextBox>
                                                    </td>
                                                </tr>
                                                <tr>
                                                    <td align="right">
                                                        <asp:Button ID="btnSend" runat="server" CssClass="savebutton" Text="Send" OnClick="btnSend_Click" />
                                                        <asp:Button ID="btnCancel" runat="server" CssClass="savebutton" Text="Cancel" />
                                                    </td>
                                                </tr>
                                            </table>
                                        </div>
                                    </asp:Panel>
                                </asp:Panel>
                            </div>--%>
                        </nav>
                    </div>
                </div>
            </div>
        </header>
        <asp:Panel ID="pnlHeader" runat="server" Width="100%" align="center">
            <table width="95%" cellpadding="0" cellspacing="0" align="center" border="0">
                <tr>
                    <td>
                        <table id="tblpanel" runat="server" width="100%" border="0">
                            <tr>
                                <td style="width: 35%">
                                    <asp:Label ID="lblStatus" runat="server" CssClass="Statuslbl"
                                        ForeColor="Black" Style="font-size: 13px; text-align: center;"
                                        Font-Bold="True"></asp:Label>
                                </td>
                                <td align="center" class="style5" style="width: 30%; padding-top: 20px; padding-bottom: 20px;">
                                    <asp:Label ID="lblHeading" runat="server" Style="text-transform: capitalize; font-size: 18px; text-align: center;" ForeColor="#0077FF">
                                    </asp:Label>
                                </td>
                                <td align="right" class="style3" style="width: 35%">
                                    <asp:Button ID="btnBack" runat="server" CssClass="savebutton" Text="Back" Visible="false" OnClick="btnBack_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <script src="../../../assets/js/jQuery.min.js"></script>
    <script src="../../../assets/js/popper.min.js"></script>
    <script src="../../../assets/js/bootstrap.min.js"></script>
    <script src="../../../assets/js/jquery.nice-select.min.js"></script>
    <script src="../../../assets/js/main.js"></script>
</div>
<div class="loading" align="center">
    Loading. Please wait.<br />
    <br />
    <img src="../Images/loader.gif" alt="" runat="server" />
</div>
<!--end wrapper-->
