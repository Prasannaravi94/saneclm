<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChangePassword.aspx.cs" Inherits="MasterFiles_Options_ChangePassword" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Password Maintenance</title>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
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
            $('#btnGo').click(function () {


                var Name1 = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (Name == "") { alert("Select Fieldforce Name."); $('#ddlFieldForce').focus(); return false; }
                if ($("#txtOldPwd").val() == "") { alert("Enter Old Password."); $('#txtOldPwd').focus(); return false; }
                if ($("#txtNewPwd").val() == "") { alert("Enter New Password."); $('#txtNewPwd').focus(); return false; }
                if ($("#txtConfirmPwd").val() == "") { alert("Enter Confirm Password."); $('#txtConfirmPwd').focus(); return false; }
            });
        });
    </script>

    <style type="text/css">
        .modal {
            position: fixed;
            top: 0;
            left: 0;
            background-color: black;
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
    </style>
    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
</head>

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
<body>
    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server"></div>
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <br />
                        <h2 class="text-center" id="hHeading" runat="server"></h2>
                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">
                                <asp:Label ID="lblFF" runat="server" CssClass="label">Mode<span style="color: Red;padding-left:5px;">*</span></asp:Label>
                                <asp:DropDownList ID="ddlFFType" runat="server" AutoPostBack="true"
                                    OnSelectedIndexChanged="ddlFFType_SelectedIndexChanged">
                                    <asp:ListItem Value="0" Text="Alphabetical"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Team" Selected="True"></asp:ListItem>
                                </asp:DropDownList>
                            </div>
                            <div class="single-des clearfix">
                                <asp:DropDownList ID="ddlAlpha" runat="server" AutoPostBack="true" CssClass="custom-select2 nice-select" Visible="false"
                                    OnSelectedIndexChanged="ddlAlpha_SelectedIndexChanged">
                                </asp:DropDownList>
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="lblFFname" runat="server" Text="FieldForce Name" CssClass="label"></asp:Label>
                                <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" AutoPostBack="true"></asp:DropDownList>
                                <asp:DropDownList ID="ddlSF" runat="server" Visible="false"></asp:DropDownList>
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="Label1" runat="server" CssClass="label">Old Password<span style="color: Red;padding-left:5px;">*</span></asp:Label>
                                <asp:TextBox ID="txtOldPwd" runat="server" CssClass="input" Width="100%" MaxLength="15"
                                    TextMode="Password"></asp:TextBox>
                            </div>

                            <div class="single-des clearfix">
                                <asp:Label ID="Label2" runat="server" CssClass="label">New Password<span style="color: Red;padding-left:5px;">*</span></asp:Label>
                                <asp:TextBox ID="txtNewPwd" runat="server" CssClass="input" Width="100%" MaxLength="15"
                                    TextMode="Password"></asp:TextBox>
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="Label3" runat="server" CssClass="label">Confirm Password<span style="color: Red;padding-left:5px;">*</span></asp:Label>
                                <asp:TextBox ID="txtConfirmPwd" runat="server" CssClass="input" Width="100%"
                                    MaxLength="15" TextMode="Password"></asp:TextBox>
                            </div>
                        </div>
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <br />
                            <asp:Button ID="btnGo" runat="server" Width="70px" Height="25px" Text="Save" CssClass="savebutton" OnClick="btnGo_Click" />
                            &nbsp;
                                <asp:Button ID="btnClear" runat="server" CssClass="savebutton" Width="60px" Height="25px" Text="Clear"
                                    OnClick="btnClear_Click" />
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <center>
                <table align="center">
                    <tr>
                        <td></td>
                    </tr>
                </table>
            </center>
            <br />
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../../Images/loader.gif" alt="" />
            </div>
        </div>
        <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>
</body>
</html>
