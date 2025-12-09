<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MSTeams_Meet_List.aspx.cs"
    Inherits="MasterFiles_MR_Bulk_Messaging" EnableEventValidation="false" %>

<%--<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Teams Meeting List</title>
    <%--<link type="text/css" rel="stylesheet" href="../../../css/style.css" />--%>
    <link href="../../assets/css/style.css" rel="stylesheet" />
    <link id="cssMenu" runat="server" rel="stylesheet" />
    <link rel="icon" href="../../Images/favicon.ico" />
    <link href="../../css/bootstrap-4.3.1-dist/css/bootstrap.min.css" rel="stylesheet" />
    <link href="../../css/jquery.dataTables.min.css" rel="stylesheet" />
    <link href="../../css/fixedColumns.dataTables.min.css" rel="stylesheet" />
    <link href="../../css/responsive.dataTables.min.css" rel="stylesheet" />
    <link href="../../css/select.dataTables.min.css" rel="stylesheet" />
    <link href="../../css/buttons.dataTables.min.css" rel="stylesheet" />
    <link type="text/css" rel="stylesheet" href="../../css/bootstrap-select.min.css" />
    <link rel="stylesheet" type="text/css" href="../../css/daterangepicker.css" />
    <link href="../../css/bootstrap-datetimepicker.min.css" rel="stylesheet" />
    <link href="../../css/Font-Awesome-4.7.0/css/font-awesome.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="../../css/jquery-confirm.min.css" />
    <link href="../../css/fullcalendar-5.4.0/lib/main.css" rel="stylesheet" />
    <script src="../../css/fullcalendar-5.4.0/lib/main.js"></script>
    <link href="../../css/MS_Teams/MS_Teams.css" rel="stylesheet" />
    <style>
        .modal-body1
        {
            height: 250px !important;
        }
        
        #calendar
        {
            height: 700px;
        }
        
        .modal-body2
        {
            max-height: calc(100vh - 210px);
            overflow-y: auto;
        }
    </style>
    <!-- msal.min.js can be used in the place of msal.js; included msal.js to make debug easy -->
    <script src="https://alcdn.msauth.net/browser/2.1.0/js/msal-browser.js" integrity="sha384-M9bRB06LdiYadS+F9rPQnntFCYR3UJvtb2Vr4Tmhw9WBwWUfxH8VDRAFKNn3VTc/"
        crossorigin="anonymous"></script>
    <!-- msal.js with a fallback to backup CDN -->
    <script type="text/javascript">
        if (typeof Msal === 'undefined') document.write(unescape("%3Cscript src='https://alcdn.msftauth.net/browser/2.1.0/js/msal-browser.js' type='text/javascript' crossorigin='anonymous' %3E%3C/script%3E"));
    </script>
    <script>
    </script>
    <style>
        #calendar
        {
            max-width: 1100px;
            max-height: 700px;
            margin: 0 auto;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <%--<input id="MS_Teams_SfCode" type="hidden" value='<%= Session["sf_code"] %>' />
        <input id="MS_Teams_SfType" type="hidden" value='<%= Session["sf_type"] %>' />
        <input id="MS_Teams_DivCode" type="hidden" value='<%= Session["div_code"] %>' />--%>
    <div id="Divid" runat="server">
    </div>
    <br />
    <div class="container justify-content-center shadow p-3 mb-5 mt-2 bg-white rounded">
        <div class="row">
            <div class="col-sm-12">
                <div class="pull-right">
                    <button id="btnBack" type="button" class="btn btn-primary btn-sm">
                        Back</button>
                </div>
            </div>
        </div>
        <nav class="navbar navbar-expand-lg navbar-dark bg-default">
                <div class="btn-group">
                    <button type="button" id="btnList" class="btn btn-primary">
                        List View
                    </button>
                    <button type="button" id="btnCalender" class="btn btn-light">
                        Calender View
                    </button>
                </div>
                <%--<div class="btn-group ml-auto dropleft">
                    <button type="button" id="SignIn" class="btn btn-secondary" onclick="signIn()">
                        Sign In
                    </button>
                </div>--%>
            </nav>
        <br />
        <div id="card-div" class="col-md-3" style="display: none">
            <div class="card text-center">
                <div class="card-body">
                    <h5 class="card-title" id="WelcomeMessage">
                    </h5>
                </div>
            </div>
        </div>
        <div class="dvList">
            <div class="row">
                <br />
                <div class="col-lg-3 ddlFieldForce">
                    <div class="designation-area clearfix">
                        <div class="single-des clearfix">
                            <asp:Label ID="lblFieldForceName" runat="server" Width="100%" CssClass="label">FieldForce Name <span style="color:red">*</span></asp:Label>
                            <asp:DropDownList ID="ddlFieldForce" Width="100%" runat="server" CssClass="selectpicker"
                                data-live-search="true">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3">
                    <div class="designation-area clearfix">
                        <div class="single-des clearfix">
                            <asp:Label ID="lblDate" CssClass="label" runat="server">Date Range <span style="color:red">*</span></asp:Label>
                            <div id="reportrange" style="background: #fff; cursor: pointer; padding: 5px 10px;
                                border: 1px solid #ccc; width: 100%">
                                <i class="fa fa-calendar"></i>&nbsp; <span id="date"></span>&nbsp;<%--<i class="fa fa-caret-down"></i>--%>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3">
                    <div class="designation-area clearfix">
                        <div class="single-des clearfix">
                            <br />
                            <button id="btnGO" type="button" class="btn btn-primary">
                                Go</button>
                        </div>
                    </div>
                </div>
            </div>
            <div class="row justify-content-center">
                <pre>
<br />
<br /></pre>
                <div class="col-lg-12">
                    <%--<div class="designation-reactivation-table-area clearfix">
                        <div class="display-table clearfix">
                            <div id="dvMeetings" class="table-responsive">--%>
                    <table id="tblMeetings" style="width: 100%" class="table table-striped table-bordered">
                        <thead>
                            <tr>
                                <th>
                                    #
                                </th>
                                <th>
                                    Meeting Subject
                                </th>
                                <th>
                                    Start Time
                                </th>
                                <th>
                                    End Time
                                </th>
                                <th class="grdHeader">
                                    API_Meeting_ID
                                </th>
                                <th class="grdHeader">
                                    API_Meeting_Url
                                </th>
                                <th>
                                    Participants
                                </th>
                                <th class="grdHeader">
                                    Content
                                </th>
                                <th class="grdHeader">
                                    E-Mail
                                </th>
                                <th>
                                    Edit
                                </th>
                                <th>
                                    Cancel
                                </th>
                                <th class="grdHeader">
                                    Sf_Name
                                </th>
                                <th class="grdHeader">
                                    Sf_Code
                                </th>
                                <th class="grdHeader">
                                    SF_Email
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                        </tbody>
                    </table>
                    <%-- </div>
                        </div>
                    </div>--%>
                </div>
            </div>
        </div>
        <div class="dvCal">
            <div class="row ddlFieldForceCal">
                <br />
                <div class="col-lg-3">
                    <div class="designation-area clearfix">
                        <div class="single-des clearfix">
                            <asp:Label ID="lblFieldForceNameCal" runat="server" Width="100%" CssClass="label">FieldForce Name <span style="color:red">*</span></asp:Label>
                            <asp:DropDownList ID="ddlFieldForceCal" Width="100%" runat="server" CssClass="selectpicker"
                                data-live-search="true">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>
                <div class="col-lg-3">
                    <div class="designation-area clearfix">
                        <div class="single-des clearfix">
                            <br />
                            <button id="btnGO_Cal" type="button" class="btn btn-primary">
                                Go</button>
                        </div>
                    </div>
                </div>
            </div>
            <br />
        </div>
        <%--<div class="row full-calendar">

        <div class="col-sm-9">--%>
        <div id='calendar'>
        </div>
        <%--</div>
    </div>--%>
    </div>
    <div class="modal" id="modelParticipants" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-xl" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">
                        Participants</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="container-fluid">
                        <div class="row">
                            <div class="col-md-6">
                                <div class="designation-area clearfix">
                                    <div id="dvParticipants">
                                    </div>
                                    <br />
                                </div>
                            </div>
                            <div class="col-md-12">
                                <%--<div id="dvParticipantList" class="table-responsive">--%>
                                <table id="tblParticipants" style="width: 100%" class="table table-striped table-bordered">
                                    <thead>
                                        <tr>
                                            <th>
                                                #
                                            </th>
                                            <th class="grdHeader">
                                                ID
                                            </th>
                                            <th class="grdHeader">
                                                Dr_Code
                                            </th>
                                            <th>
                                                Participant Name
                                            </th>
                                            <th>
                                                Participant
                                            </th>
                                            <th>
                                                Response
                                            </th>
                                        </tr>
                                    </thead>
                                    <tbody>
                                    </tbody>
                                </table>
                                <%--</div>--%>
                            </div>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </div>
    <div class="modal" id="modelCancel" tabindex="-1" role="dialog">
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">
                        Cancel Meeting</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body1">
                    <div class="container-fluid">
                        <div class="row">
                            <div class="col-md-12">
                                <div class="designation-area clearfix">
                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblMeetCancel" runat="server" Width="100%" CssClass="label">Please select the appropriate reason for Cancelling the Meeting <span style="color:red">*</span></asp:Label>
                                        <select class="form-control" id="ddlCancel">
                                            <option value="0">--- Select ---</option>
                                            <option value="Meeting Cancelled due to Technical/Network Issue">Technical/Network Issue</option>
                                            <option value="Meeting Cancelled due to Insuffucient Power Backup">Insuffucient Power
                                                Backup</option>
                                            <option value="Meeting Cancelled due to Emergency">Emergency</option>
                                            <option value="Meeting Cancelled due to Reschedule request">Reschedule request</option>
                                            <option value="Meeting Cancelled for Other Reasons">Other Reasons</option>
                                        </select>
                                    </div>
                                    <div class="single-des clearfix reason">
                                        <asp:Label ID="Label1" runat="server" Width="100%" CssClass="label">Reason <span style="color:red">*</span></asp:Label>
                                        <input type="text" class="form-control" runat="server" width="100%" maxlength="70"
                                            id="txtCancelSubject" />
                                    </div>
                                    <br />
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnCancel" class="btn btn-secondary" data-dismiss="modal">
                        Cancel</button>
                    <button type="button" id="btnSave" class="btn btn-primary">
                        Proceed</button>
                </div>
            </div>
        </div>
    </div>
    <div class="modal" id="modelEdit" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-xl" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">
                        Edit Meeting</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body2">
                    <div class="container-fluid">
                        <div class="row">
                            <div class="col-md-6">
                                <div class="designation-area clearfix">
                                    <br />
                                    <div id="dvParticipantsEdit">
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-8">
                                <div class="designation-area clearfix">
                                    <button id="btnResetForm" class="btn btn-primary" style="display: none;">
                                    </button>
                                    <asp:Label ID="lblSubject" runat="server" Width="100%" CssClass="label">Subject line</asp:Label>
                                    <input type="text" class="form-control" runat="server" width="100%" maxlength="70"
                                        id="txtSubject" disabled="disabled" />
                                </div>
                            </div>
                            <%--<div class="col-lg-2">
                                <div class="custom-control custom-checkbox single-des clearfix chkModeMGR">
                                    <input type="checkbox" class="custom-control-input" id="chkSubject" name="grpMode" />
                                    <label class="custom-control-label" for="chkModeMGR">
                                        Edit
                                    </label>
                                </div>
                            </div>--%>
                        </div>
                        <div class="row schedule">
                            <div class="col-lg-4">
                                <div class="designation-area clearfix">
                                    <asp:Label ID="lblFDate" runat="server" Width="100%" CssClass="label">Meeting Start Time </asp:Label>
                                    <input type="text" class="form-control" runat="server" width="100%" maxlength="70"
                                        id="txtFrmDate" onkeydown="return (event.keyCode!=86);" disabled="disabled" />
                                </div>
                            </div>
                            <div class="col-lg-4">
                                <div class="designation-area clearfix">
                                    <asp:Label ID="lblTDate" runat="server" Width="100%" CssClass="label">Meeting End Time </asp:Label>
                                    <input type="text" class="form-control" runat="server" width="100%" maxlength="70"
                                        id="txtToDate" onkeydown="return (event.keyCode!=86);" disabled="disabled" />
                                </div>
                            </div>
                            <div class="col-lg-2">
                                <div class="designation-area clearfix">
                                    <p>
                                        &nbsp;</p>
                                    <div class="custom-control custom-checkbox single-des clearfix" style="display: none;">
                                        <input type="checkbox" class="custom-control-input" id="chkDate" />
                                        <label class="custom-control-label" for="chkDate">
                                            Edit Date
                                        </label>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <div class="designation-area clearfix">
                                    <div class="custom-control custom-checkbox single-des clearfix chkModeMGR">
                                        <input type="checkbox" class="custom-control-input" id="chkModeMGR" name="grpMode" />
                                        <label class="custom-control-label" for="chkModeMGR">
                                            Include Manager Joint Work
                                        </label>
                                    </div>
                                    <div class="single-des clearfix ddlMGR" style="display: none;">
                                        <asp:Label ID="lblMGR" runat="server" CssClass="label">Manager Name</asp:Label>
                                        <asp:DropDownList ID="ddlMGR" runat="server" CssClass="selectpicker" multiple data-live-search="true">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-lg-6">
                                <div class="designation-area clearfix">
                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblDoc" runat="server" CssClass="label">Doctor Name </asp:Label>
                                        <asp:DropDownList ID="ddldoc" runat="server" CssClass="selectpicker" multiple data-live-search="true">
                                        </asp:DropDownList>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <button type="button" id="btnEditCancel" class="btn btn-secondary" data-dismiss="modal">
                        Cancel</button>
                    <button type="button" id="btnEdit" class="btn btn-primary">
                        Update</button>
                </div>
            </div>
        </div>
    </div>
    </form>
    <script src="../../JsFiles/jquery-3.4.1.js"></script>
    <script src="../../JsFiles/jquery-ui.js"></script>
    <script src="../../assets/js/popper.min.js"></script>
    <script src="https://unpkg.com/tooltip.js/dist/umd/tooltip.min.js"></script>
    <script src="../../css/bootstrap-4.3.1-dist/js/bootstrap.min.js"></script>
    <script src="../../JsFiles/jquery.dataTables.min.js"></script>
    <script src="../../JsFiles/dataTables.fixedColumns.min.js"></script>
    <script src="../../JsFiles/dataTables.responsive.min.js"></script>
    <script src="../../JsFiles/dataTables.select.min.js"></script>
    <script src="../../JsFiles/dataTables.buttons.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/bootstrap-select.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/moment.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/daterangepicker.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/bootstrap-datetimepicker.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-confirm.min.js"></script>
    <script src="https://cdn.datatables.net/buttons/1.6.4/js/buttons.print.min.js"></script>
    <%--<!-- importing app scripts (load order is important) -->
    <script type="text/javascript" src="../../MS_G/authConfig.js"></script>
    <script type="text/javascript" src="../../MS_G/graphConfig.js"></script>
    <script type="text/javascript" src="../../MS_G/ui.js"></script>

    <!-- <script type="text/javascript" src="./authRedirect.js"></script>   -->
    <!-- uncomment the above line and comment the line below if you would like to use the redirect flow -->
    <script type="text/javascript" src="../../MS_G/authPopup.js"></script>
    <script type="text/javascript" src="../../MS_G/graph.js"></script>--%>
    <script src="../../JScript/Service_CRM/MS_Teams/MS_Teams_List.js"></script>
    <div class="container">
        <div class="row">
            <div id="loader" style="display: none">
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="dot">
                </div>
                <div class="lading">
                </div>
            </div>
        </div>
    </div>
</body>
</html>
