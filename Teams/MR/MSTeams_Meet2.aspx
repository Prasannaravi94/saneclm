<%@ Page Language="C#" AutoEventWireup="true" CodeFile="MSTeams_Meet.aspx.cs" Inherits="MasterFiles_MR_Bulk_Messaging"
    EnableEventValidation="false" %>

<%--<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>--%>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Teams Meeting Invite</title>
    <%--<link type="text/css" rel="stylesheet" href="../../../css/style.css" />--%>
    <link href="../../assets/css/style.css" rel="stylesheet" />
    <link id="cssMenu" runat="server" rel="stylesheet" />
    <link rel="icon" href="../../Images/favicon.ico" />
    <link href="../../css/bootstrap-4.3.1-dist/css/bootstrap.min.css" rel="stylesheet" />
    <%--<link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/css/bootstrap.min.css"
        integrity="sha384-BVYiiSIFeK1dGmJRAkycuHAHRg32OmUcww7on3RYdg4Va+PmSTsz/K68vbdEjh4u"
        crossorigin="anonymous" />--%>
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
    <link href="../../css/Msg/editor.css" rel="stylesheet" />
    <link href="../../css/MS_Teams/MS_Teams.css" rel="stylesheet" />
    <!-- msal.min.js can be used in the place of msal.js; included msal.js to make debug easy -->
    <script src="https://alcdn.msauth.net/browser/2.1.0/js/msal-browser.js" integrity="sha384-M9bRB06LdiYadS+F9rPQnntFCYR3UJvtb2Vr4Tmhw9WBwWUfxH8VDRAFKNn3VTc/"
        crossorigin="anonymous"></script>
    <!-- msal.js with a fallback to backup CDN -->
    <script type="text/javascript">
        if (typeof Msal === 'undefined') document.write(unescape("%3Cscript src='https://alcdn.msftauth.net/browser/2.1.0/js/msal-browser.js' type='text/javascript' crossorigin='anonymous' %3E%3C/script%3E"));
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <%--<input id="MS_Teams_SfCode" type="hidden" value='<%= Session["sf_Code"] %>' />
        <input id="MS_Teams_SfType" type="hidden" value='<%= Session["Designation"] %>' />
        <input id="MS_Teams_DivCode" type="hidden" value='<%= Session["Division_Code"] %>' />--%>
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
        <div class="row d-flex justify-content-center">
            <div class="btn-group btn-toggle">
                <button id="btnSchedule" class="btn btn-primary" data-toggle="collapse" data-target="dvMsg">
                    Schedule Meeting</button>
                <button id="btnRequest" class="btn btn-light" data-toggle="collapse" data-target="dvMail">
                    Request Form</button>
            </div>
        </div>
        <%--<nav class="navbar navbar-expand-lg navbar-dark bg-default">
                <a class="navbar-brand" href="/"></a>
                <div class="btn-group ml-auto dropleft">
                    <button type="button" id="SignIn" class="btn btn-secondary" onclick="signIn()">
                        Sign In
                    </button>
                </div>
            </nav>
            <br />
            <div id="card-div" class="col-md-3" style="display: none">
                <div class="card text-center">
                    <div class="card-body">
                        <h5 class="card-title" id="WelcomeMessage"></h5>
                    </div>
                </div>
            </div>--%>
        <div class="row">
            <div class="col-sm-12">
                <div class="pull-right">
                    <%--<a href="#" class="help" title="Help" data-toggle='modal' data-target='#modelHelp'>Help&nbsp;<i class="fa fa-question-circle"></i></a>--%>
                </div>
            </div>
        </div>
        <div id="dvMail">
            <br />
            <div class="row">
                <div class="col-lg-12">
                    <div class="designation-area clearfix">
                        <button id="btnResetForm" class="btn btn-primary" style="display: none;">
                        </button>
                        <asp:Label ID="lblSubject" runat="server" Width="100%" CssClass="label">Enter Subject line</asp:Label>
                        <input type="text" class="form-control" runat="server" width="100%" maxlength="70"
                            id="txtSubject" />
                    </div>
                </div>
            </div>
            <div class="row schedule">
                <%--<div class='col-md-4'>
                    <div class="form-group">
                        <div class='input-group date' id='datetimepicker6'>
                            <input type='text' class="form-control" />
                            <span class="input-group-addon"><span class="fa fa-calendar"></span></span>
                        </div>
                    </div>
                </div>
                <div class='col-md-4'>
                    <div class="form-group">
                        <div class='input-group date' id='datetimepicker7'>
                            <input type='text' class="form-control" />
                            <span class="input-group-addon"><span class="fa fa-calendar"></span></span>
                        </div>
                    </div>
                </div>--%>
                <div class="col-lg-4">
                    <div class="designation-area clearfix">
                        <asp:Label ID="lblFDate" runat="server" Width="100%" CssClass="label">Meeting Start Time </asp:Label>
                        <input type="text" class="form-control" runat="server" width="100%" maxlength="70"
                            id="txtFrmDate" />
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="designation-area clearfix">
                        <asp:Label ID="lblTDate" runat="server" Width="100%" CssClass="label">Meeting End Time </asp:Label>
                        <input type="text" class="form-control" runat="server" width="100%" maxlength="70"
                            id="txtToDate" />
                    </div>
                </div>
                <div class="col-lg-4">
                    <div class="designation-area clearfix">
                        <br />
                        <button id="btnGO" type="button" class="btn btn-primary btn-sm">
                            Get Meeting Link</button>
                        <div id="dvMeetingLink" style="display: none;">
                        </div>
                    </div>
                </div>
            </div>
            <div class="row">
                <div class="col-lg-12">
                    <div class="designation-area clearfix">
                        <div class="single-des clearfix MailContent" style="display: none;">
                            <asp:Label ID="lblMail" runat="server" Width="100%" CssClass="label">Enter Mail Content <span style="color:red">*</span></asp:Label>
                            <textarea id="txtEditorMail" disabled="disabled" runat="server"></textarea>
                        </div>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <div class="col-lg-12">
                <asp:Label ID="lblRecipient" runat="server" Width="100%" CssClass="label">Select Recipient(s) </asp:Label>
            </div>
        </div>
        <div class="row">
            <br />
            <div class="col-lg-12">
                <div class="designation-area clearfix">
                    <div class="single-des clearfix">
                        <asp:Label ID="lblMode" runat="server" CssClass="label">Mode:&nbsp;&nbsp;&nbsp;&nbsp;&nbsp;</asp:Label>
                        <div class="custom-control custom-radio custom-control-inline">
                            <input type="radio" class="custom-control-input" id="rdModeDoc" name="grpMode" checked />
                            <label class="custom-control-label" for="rdModeDoc">
                                Doctors</label>
                        </div>
                        <div class="custom-control custom-checkbox custom-control-inline ">
                        </div>
                        <%--<div class="custom-control custom-checkbox custom-control-inline ddlMGR" >
                            <asp:Label ID="lblMGR" runat="server" CssClass="label">Manager Name <span style="color:red">*</span></asp:Label>
                            <asp:DropDownList ID="ddlMGR" runat="server" CssClass="selectpicker"
                            data-live-search="true">
                        </asp:DropDownList>
                        </div>--%>
                        <%--<div class="custom-control custom-radio custom-control-inline">
                                <input type="radio" class="custom-control-input" id="rdModeFF" name="grpMode" />
                                <label class="custom-control-label" for="rdModeFF">Option 2</label>
                            </div>
                            <div class="custom-control custom-radio custom-control-inline">
                                <input type="radio" class="custom-control-input" id="defaultGroupExample3" name="grpMode" />
                                <label class="custom-control-label" for="defaultGroupExample3">Option 3</label>
                            </div>--%>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <br />
            <div class="col-lg-6">
                <div class="designation-area clearfix">
                    <div class="single-des clearfix">
                        <asp:Label ID="lblFieldForceName" runat="server" Width="100%" CssClass="label">FieldForce Name <span style="color:red">*</span></asp:Label>
                        <asp:DropDownList ID="ddlFieldForce" Width="100%" runat="server" CssClass="selectpicker"
                            data-live-search="true">
                        </asp:DropDownList>
                    </div>
                    <div class="custom-control custom-checkbox single-des clearfix chkModeMGR">
                        <input type="checkbox" class="custom-control-input" id="chkModeMGR" name="grpMode" />
                        <label class="custom-control-label" for="chkModeMGR">
                            Include Manager Joint Work
                        </label>
                    </div>
                    <div class="single-des clearfix ddlMGR" style="display: none;">
                        <asp:Label ID="lblMGR" runat="server" CssClass="label">Manager Name <span style="color:red">*</span></asp:Label>
                        <asp:DropDownList ID="ddlMGR" runat="server" CssClass="selectpicker" multiple data-live-search="true">
                        </asp:DropDownList>
                    </div>
                </div>
            </div>
            <%--<div class="col-lg-3">
                    <div class="designation-area clearfix">
                        <div class="single-des clearfix">
                            <asp:Label ID="lblBase" runat="server" Width="100%" CssClass="label">Base Level <span style="color:red">*</span></asp:Label>
                            <asp:DropDownList ID="ddlBase" Width="100%" runat="server" CssClass="selectpicker" data-live-search="true">
                            </asp:DropDownList>
                        </div>
                    </div>
                </div>--%>
            <div class="col-lg-6">
                <br />
                <div class="designation-area clearfix pull-right">
                    <div class="single-des clearfix">
                        <a href="#" class="Recipient" title="Recipient(s)" data-toggle='modal' style="font-weight: bold;
                            font-size: 16px;" data-target='#modelSelection'><span id="spCount">(0)</span> Recipient(s)
                            Selected &nbsp;</a>
                    </div>
                </div>
            </div>
        </div>
        <div class="row">
            <br />
            <div class="col-lg-12">
                <div id="grdDoctors">
                    <%--<table id="tblMSG" class="display compact nowrap row-border cell-border order-column">
                            <thead>
                                <tr>
                                    <th>#
                                    </th>
                                    <th class="grdHeader">Listed Doctor Code
                                    </th>
                                    <th>Listed Doctor Name
                                    </th>
                                    <th>Category
                                    </th>
                                    <th>Speciality
                                    </th>
                                    <th>Qualification
                                    </th>
                                    <th>Class
                                    </th>
                                    <th>Territory
                                    </th>
                                    <th>Email
                                    </th>
                                    <th>Mobile
                                    </th>
                                </tr>
                            </thead>
                            <tbody>
                            </tbody>
                        </table>--%>
                </div>
                <div class="w-100 designation-submit-button text-center clearfix">
                    <br />
                    <input type="button" id="btnSend" runat="server" value="Send Invite" class="btn btn-primary" />
                </div>
            </div>
        </div>
    </div>
    <div class="modal fade" id="modelHelp" tabindex="-1" role="dialog" aria-labelledby="lblHelp"
        aria-hidden="true">
        <div class="modal-dialog">
            <div class="modal-content">
                <div class="modal-header">
                    <button type="button" class="close" data-dismiss="modal">
                        <span aria-hidden="true" class="">× </span><span class="sr-only">Close</span>
                    </button>
                    <h4 class="modal-title" id="lblHelp">
                        Help</h4>
                </div>
                <div class="modal-body1">
                    <p style="font-weight: 200;">
                        Search:</p>
                    <ul class="list-unstyled">
                        <li>For Multiple Value Search Use Vertical Bar Symbol '|' (without quotes) between keywords
                            <ul>
                                <li>For Ex: KEYWORD1|KEYWORD2</li>
                            </ul>
                            <br />
                        </li>
                        <li>For Exact Keyword Match use Caret Symbol '^' (without quotes) at the start of the
                            Keyword
                            <ul>
                                <li>For Ex: ^KEYWORD1</li>
                            </ul>
                        </li>
                    </ul>
                </div>
            </div>
        </div>
    </div>
    <div class="modal" id="modelSelection" tabindex="-1" role="dialog">
        <div class="modal-dialog modal-xl" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title">
                        Selection List</h5>
                    <button type="button" class="close" data-dismiss="modal" aria-label="Close">
                        <span aria-hidden="true">&times;</span>
                    </button>
                </div>
                <div class="modal-body">
                    <div class="container-fluid">
                        <div class="row">
                            <br />
                            <div class="col-lg-12">
                                <div id="grdSelection">
                                </div>
                                <div class="w-100 designation-submit-button text-center clearfix">
                                </div>
                            </div>
                        </div>
                    </div>
                </div>
                <div class="modal-footer">
                    <%--<button type="button" class="btn btn-secondary" data-dismiss="modal">
                            Cancel</button>
                        <button type="button" id="btnSave" class="btn btn-primary">
                            Update</button>--%>
                </div>
            </div>
        </div>
    </div>
    </form>
    <script type="text/javascript" src="../../JsFiles/jquery-3.4.1.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-ui.js"></script>
    <script type="text/javascript" src="../../assets/js/popper.min.js"></script>
    <script type="text/javascript" src="../../css/bootstrap-4.3.1-dist/js/bootstrap.min.js"></script>
    <!-- Latest compiled and minified JavaScript -->
    <%--<script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.7/js/bootstrap.min.js"
        integrity="sha384-Tc5IQib027qvyjSMfHjOMaLkfuWVxZxUPnCJA7l2mCWNIpG9mGCD8wGNIcPD7Txa"
        crossorigin="anonymous"></script>--%>
    <script type="text/javascript" src="../../JsFiles/jquery.dataTables.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/dataTables.fixedColumns.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/dataTables.responsive.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/dataTables.select.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/dataTables.buttons.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/bootstrap-select.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/moment.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/daterangepicker.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/bootstrap-datetimepicker.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-confirm.min.js"></script>
    <script type="text/javascript" src="../../JsFiles/Msg/editor.js"></script>
    <script type="text/javascript" src="../../JsFiles/Msg/dist/bs-custom-file-input.min.js"></script>
    <script type="text/javascript" src="https://cdn.datatables.net/buttons/1.6.4/js/buttons.print.min.js"></script>
    <%--    <!-- importing app scripts (load order is important) -->
    <script type="text/javascript" src="../../MS_G/authConfig.js"></script>
    <script type="text/javascript" src="../../MS_G/graphConfig.js"></script>
    <script type="text/javascript" src="../../MS_G/ui.js"></script>

    <!-- <script type="text/javascript" src="./authRedirect.js"></script>   -->
    <!-- uncomment the above line and comment the line below if you would like to use the redirect flow -->
    <script type="text/javascript" src="../../MS_G/authPopup.js"></script>
    <script type="text/javascript" src="../../MS_G/graph.js"></script>--%>
    <script src="../../JsFiles/jquery.ajax-cross-origin.min.js" type="text/javascript"></script>
    <script type="text/javascript" src="../../JScript/Service_CRM/MS_Teams/MS_Teams2.js"></script>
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
