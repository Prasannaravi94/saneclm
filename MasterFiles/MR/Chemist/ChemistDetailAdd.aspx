<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ChemistDetailAdd.aspx.cs"
    Inherits="MasterFiles_MR_Chemist_ChemistDetailAdd" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%--<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu2" TagPrefix="ucl" %>--%>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Chemist Detail Add</title>
    <%--  <link type="text/css" rel="stylesheet" href="../../../css/style.css" />  --%>
    <%-- <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />--%>
    <link href="../../../assets/css/Calender_CheckBox.css" rel="stylesheet" />
    <script src="../../../JsFiles/common_form_1.js" type="text/javascript"></script>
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


        .space {
            padding: 3px 3px;
        }

        .sp {
            padding-left: 11px;
        }

        .style6 {
            padding: 3px 3px;
            height: 28px;
        }

        .marRight {
            margin-right: 35px;
        }

        #chkPatientClass {
            width: 300px;
        }

        .blink_me {
            -webkit-animation-name: blinker;
            -webkit-animation-duration: 1s;
            -webkit-animation-timing-function: linear;
            -webkit-animation-iteration-count: infinite;
            -moz-animation-name: blinker;
            -moz-animation-duration: 1s;
            -moz-animation-timing-function: linear;
            -moz-animation-iteration-count: infinite;
            animation-name: blinker;
            animation-duration: 1s;
            animation-timing-function: linear;
            animation-iteration-count: infinite;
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
    <script type="text/javascript" src="../../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript" src="../../../JsFiles/CommonValidation.js"></script>
    <%--<script type="text/javascript">
        $(document).ready(function () {
            $('input:text:first').focus();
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
                            $('#btnSave').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });
            $('#btnSave').click(function () {
                if ($("#txtName").val() == "") { alert("Enter Doctor Name."); $('#txtName').focus(); return false; }
                var qual = $('#<%=ddlQual.ClientID%> :selected').text();
                if (qual == "---Select---") { alert("Select Qualification."); $('#ddlQual').focus(); return false; }
                var spec = $('#<%=ddlSpec.ClientID%> :selected').text();
                if (spec == "---Select---") { alert("Select Speciality."); $('#ddlSpec').focus(); return false; }
                var cat = $('#<%=ddlCatg.ClientID%> :selected').text();
                if (cat == "---Select---") { alert("Select Category."); $('#ddlCatg').focus(); return false; }
                var clas = $('#<%=ddlClass.ClientID%> :selected').text();
                var area = $('#<%=ddlTerritory.ClientID%> :selected').text();
                if (area == "---Select---") { alert("Select Area Cluster Name."); $('#ddlTerritory').focus(); return false; }
                if (clas == "---Select---") { alert("Select Class."); $('#ddlClass').focus(); return false; }
                if ($("#txtAddress1").val() == "") { alert("Enter Line-1."); $('#txtAddress1').focus(); return false; }
                if ($("#txtCity").val() == "") { alert("Enter City."); $('#txtCity').focus(); return false; }
                if ($("#txtPin").val() == "") { alert("Enter Pincode."); $('#txtPin').focus(); return false; }
                if ($("#txtMobile").val() == "") { alert("Enter Mobile."); $('#txtMobile').focus(); return false; }

                var st = $('#<%=ddlState.ClientID%> :selected').text();
                if (st == "---Select---") { alert("Select State."); $('#ddlState').focus(); return false; }
            });
        });
    </script>--%>
    <script type="text/javascript">
        function valid() {
            if ($("#txtName").val().trim() == "") {
                alert("Enter Pharmacy Name."); $('#txtName').focus(); return false;
            }
            if ($("#txtAddress").val().trim() == "") {
                alert("Enter Chemists Address."); $('#txtAddress').focus(); return false;
            }

            //if ($("#txtAddress").val().trim() == "") {
            //    alert("Enter Chemists Address."); $('#txtAddress').focus(); return false;
            //}

            if ($("#txtContact").val().trim() == "") { alert("Enter Contact."); $('#txtContact').focus(); return false; }

             if ($("#txtEmail").val().trim() == "") {
                 alert("Enter Email."); $('#txtEmail').focus(); return false;
             }

             var data = $("#txtEmail").val();
             var atSign = data.indexOf("@");
             var dotSign = data.indexOf(".");
             if (atSign < 1 || dotSign < atSign + 2 || dotSign + 2 >= data.length) {
                 alert("Invalid Email format. Please add @ and .");
                 return false;
            }

             var ddlCat = $('#<%=ddlCat.ClientID%> :selected').text();
            if (ddlCat == "---Select---") { alert("Select Categories as per potential."); $('#ddlCat').focus(); return false; }

             var ddlCatval = $('#<%=ddlCat.ClientID%>').val();
             if (ddlCatval == '13')
             {
                 //if ($("#txtPhone").val().trim() == "" || $("#txtPhone").val().trim().length < 8) { alert("Please Enter Correct Phone."); $('#txtPhone').focus(); return false; }
                 if ($("#txtPhone").val().trim() == "") { alert("Please Enter Phone"); $('#txtPhone').focus(); return false; }
             }
            if ($("#txtMobile").val().trim() == "") { alert("Enter Mobile."); $('#txtMobile').focus(); return false; }

            var Terr = $('#<%=ddlTerritory.ClientID%> :selected').text();
             if (Terr == "---Select---") {
                 alert("Select Territory.");
                 $('#ddlTerritory').focus();
                 return false;
             }
            <%-- var DrpPham = $('#<%=DrpPham.ClientID%> :selected').text();
             if (DrpPham == "Select") {alert("Select Zone.");$('#DrpPham').focus();return false;}--%>

             var ddlMr = $('#<%=ddlMr.ClientID%> :selected').text();
             if (ddlMr == "Select") { alert("Select Title."); $('#ddlMr').focus(); return false; }

            
            
             <%--var ddlCat = $('#<%=ddlClass.ClientID%> :selected').text();
             if (ddlCat == "---Select---") { alert("Select Class."); $('#ddlClass').focus(); return false; }--%>

            var cls = $('#<%=ddlClass.ClientID%> :selected').text();
             if (cls == "---Select---") {
                 alert("Select Class");
                 $('#ddlClass').focus();
                 return false;
             }
        }

         </script>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server">
            </div>
          <%--  <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </asp:ToolkitScriptManager>--%>
            <%--<ucl:Menu ID="menu1" runat="server" />--%>

              
            <div class="container home-section-main-body position-relative clearfix">
                <br />
               
                <div class="row justify-content-center">
                    <div class="col-lg-11">
                           <a href="ListedDR_DetailAdd_cus.aspx" >..</a> 
                        <h2 class="text-center">Chemists Add</h2>
                        <asp:Panel ID="pnlsf" runat="server" HorizontalAlign="center">
                            <asp:Label ID="lblTerrritory" runat="server" Visible="true"></asp:Label>
                        </asp:Panel>
                        <br />
                        <center>
                            <span class="blink_me">
                                <%--<asp:Label ID="lblFN" runat="server" Font-Bold="true" Font-Size="14px" ForeColor="Red">While typing, Kindly avoid Special Character like " ' " \ < > "</asp:Label></span>--%>
                        </center>
                        <br />

                        <div class="row ">
                            <div class="col-lg-1">
                            </div>
                            <div class="col-lg-5">
                                <div class="designation-area clearfix" style="padding-top: 30px">
                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblName" CssClass="label" runat="server"><span style="color: Red;padding-left:5px;">*</span> Name of Pharmacy</asp:Label>
                                       
                                        <asp:TextBox ID="txtName" runat="server" Width="100%" onfocus="this.style.backgroundColor='#E0EE9D'"
                                onblur="this.style.backgroundColor='White'" Text='<%#Eval("Chemists_Name")%>' CssClass="input" MaxLength="30" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,30,this)" onpaste="onlyAlphabets(event,30,this)" onDrag="return false" onDrop="return false" autocomplete=off  >
                                        </asp:TextBox>
                                    </div>
                                    <div class="single-des clearfix">
                            <asp:Label ID="lblAddress" CssClass="label" runat="server"><span style="Color:Red">*</span>Chemists Address</asp:Label>
                            <asp:TextBox ID="txtAddress" runat="server" CssClass="input" Text='<%#Eval("Chemists_Address1")%>'
                                onfocus="this.style.backgroundColor='#E0EE9D'"
                                onblur="this.style.backgroundColor='White'" Width="100%" MaxLength="150" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,150,this)" onpaste="onlyAlphabets(event,150,this)" onDrag="return false" onDrop="return false" autocomplete=off  ></asp:TextBox>                       
                                    </div>

                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblchemERP" CssClass="label" runat="server" Text="Chemist ERP Code"></asp:Label>
                            <asp:TextBox ID="txtchemERP" runat="server" CssClass="input" Text='<%#Eval("Chemist_ERP_Code")%>'
                                onfocus="this.style.backgroundColor='#E0EE9D'"
                                onblur="this.style.backgroundColor='White'" Width="100%" MaxLength="30" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,30,this)" onpaste="onlyAlphabets(event,30,this)" onDrag="return false" onDrop="return false" autocomplete=off  ></asp:TextBox>
                                    </div>

                                    <div class="single-des clearfix">
                                         <asp:Label ID="lblemail" runat="server" CssClass="label"><span style="Color:Red">*</span>Email Id</asp:Label>
                             <asp:TextBox ID="txtEmail" runat="server" CssClass="input" Text='<%#Eval("Chemists_Email")%>' Width="100%" MaxLength="30" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,30,this)" onpaste="onlyAlphabets(event,30,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)"></asp:TextBox>
                                    </div>
                                    <div class="single-des clearfix">
                                         <asp:Label ID="lblPlace" runat="server" CssClass="label" Text="Area / Place Name"></asp:Label>
                            <asp:TextBox ID="txtplace" runat="server"  CssClass="input"  Text='<%#Eval("Chemists_Fax")%>' Width="100%" MaxLength="30" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,30,this)" onpaste="onlyAlphabets(event,30,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)"></asp:TextBox>
                                    </div>
                                    <div class="single-des clearfix">
                                         <asp:Label ID="lblmobile" runat="server" CssClass="label"><span style="Color:Red">*</span>Mobile No</asp:Label>
                             <asp:TextBox ID="txtMobile" runat="server" CssClass="input" Text='<%#Eval("Chemists_Mobile")%>' Width="100%" MaxLength="15" onkeypress="return onlyNumbers(event,15);" onkeydown="onlyNumbers(event,15);" onpaste="onlyNumbers(event,15);"  ondrag="return false;" ondrop="return false;"></asp:TextBox>
                                    </div>
                                    <div class="single-des clearfix">
                                         <asp:Label ID="lblTitle" CssClass="label" runat="server"><span style="Color:Red">*</span>Title</asp:Label>
                            <asp:DropDownList ID="ddlMr" runat="server" Height="20px" Width="100%" CssClass="nice-select">
                           <asp:ListItem Value="Mr1">Select</asp:ListItem>
                       <asp:ListItem Value="Mr">Mr</asp:ListItem>
                        <asp:ListItem Value="Mrs">Mrs</asp:ListItem>
                         <asp:ListItem Value="Ms">Ms</asp:ListItem>
                    <asp:ListItem Value="SMT">SMT</asp:ListItem>
                           </asp:DropDownList>
                                    </div>
                                </div>
                            </div>

                            <div class="col-lg-5">
                                <div class="designation-area clearfix" style="padding-top: 35px">
                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblDOB" runat="server" Text="Date of Birth " CssClass="label"></asp:Label>
                                        <div class="row">
                                            <div class="col-lg-4">
                                                <asp:DropDownList ID="ddlDobDate" runat="server" CssClass="nice-select" Width="50">
                                                    <asp:ListItem Value="01" Text="DD"></asp:ListItem>
                                                    <asp:ListItem Value="1" Text="01"></asp:ListItem>
                                                    <asp:ListItem Value="2" Text="02"></asp:ListItem>
                                                    <asp:ListItem Value="3" Text="03"></asp:ListItem>
                                                    <asp:ListItem Value="4" Text="04"></asp:ListItem>
                                                    <asp:ListItem Value="5" Text="05"></asp:ListItem>
                                                    <asp:ListItem Value="6" Text="06"></asp:ListItem>
                                                    <asp:ListItem Value="7" Text="07"></asp:ListItem>
                                                    <asp:ListItem Value="8" Text="08"></asp:ListItem>
                                                    <asp:ListItem Value="9" Text="09"></asp:ListItem>
                                                    <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                                    <asp:ListItem Value="11" Text="11"></asp:ListItem>
                                                    <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                                    <asp:ListItem Value="13" Text="13"></asp:ListItem>
                                                    <asp:ListItem Value="14" Text="14"></asp:ListItem>
                                                    <asp:ListItem Value="15" Text="15"></asp:ListItem>
                                                    <asp:ListItem Value="16" Text="16"></asp:ListItem>
                                                    <asp:ListItem Value="17" Text="17"></asp:ListItem>
                                                    <asp:ListItem Value="18" Text="18"></asp:ListItem>
                                                    <asp:ListItem Value="19" Text="19"></asp:ListItem>
                                                    <asp:ListItem Value="20" Text="20"></asp:ListItem>
                                                    <asp:ListItem Value="21" Text="21"></asp:ListItem>
                                                    <asp:ListItem Value="22" Text="22"></asp:ListItem>
                                                    <asp:ListItem Value="23" Text="23"></asp:ListItem>
                                                    <asp:ListItem Value="24" Text="24"></asp:ListItem>
                                                    <asp:ListItem Value="25" Text="25"></asp:ListItem>
                                                    <asp:ListItem Value="26" Text="26"></asp:ListItem>
                                                    <asp:ListItem Value="27" Text="27"></asp:ListItem>
                                                    <asp:ListItem Value="28" Text="28"></asp:ListItem>
                                                    <asp:ListItem Value="29" Text="29"></asp:ListItem>
                                                    <asp:ListItem Value="30" Text="30"></asp:ListItem>
                                                    <asp:ListItem Value="31" Text="31"></asp:ListItem>
                                                </asp:DropDownList>

                                            </div>
                                            <div class="col-lg-4">
                                                <asp:DropDownList ID="ddlDobMonth" runat="server" CssClass="nice-select" Width="50">
                                                    <asp:ListItem Value="01" Text="MM"></asp:ListItem>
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
                                            <div class="col-lg-4">
                                                <asp:DropDownList ID="ddlDobYear" runat="server" CssClass="nice-select" Width="60">
                                                    <asp:ListItem Selected="True" Value="1900" Text="YYYY"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>

                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblDOW" runat="server" CssClass="label" Text="DOW "></asp:Label>
                                        <%-- <asp:TextBox ID="txtDOW" runat="server" SkinID="MandTxtBox" onblur="this.style.backgroundColor='White'" ReadOnly="true"
                    onfocus="this.style.backgroundColor='LavenderBlush'"></asp:TextBox>   
               <asp:CalendarExtender ID="Caldow" runat="server" Format="dd/MM/yyyy" TargetControlID="txtDOW"> </asp:CalendarExtender>--%>
                                        <div class="row">
                                            <div class="col-lg-4">
                                                <asp:DropDownList ID="ddlDowDate" runat="server" CssClass="nice-select" Width="50">
                                                    <asp:ListItem Value="01" Text="DD"></asp:ListItem>
                                                    <asp:ListItem Value="1" Text="01"></asp:ListItem>
                                                    <asp:ListItem Value="2" Text="02"></asp:ListItem>
                                                    <asp:ListItem Value="3" Text="03"></asp:ListItem>
                                                    <asp:ListItem Value="4" Text="04"></asp:ListItem>
                                                    <asp:ListItem Value="5" Text="05"></asp:ListItem>
                                                    <asp:ListItem Value="6" Text="06"></asp:ListItem>
                                                    <asp:ListItem Value="7" Text="07"></asp:ListItem>
                                                    <asp:ListItem Value="8" Text="08"></asp:ListItem>
                                                    <asp:ListItem Value="9" Text="09"></asp:ListItem>
                                                    <asp:ListItem Value="10" Text="10"></asp:ListItem>
                                                    <asp:ListItem Value="11" Text="11"></asp:ListItem>
                                                    <asp:ListItem Value="12" Text="12"></asp:ListItem>
                                                    <asp:ListItem Value="13" Text="13"></asp:ListItem>
                                                    <asp:ListItem Value="14" Text="14"></asp:ListItem>
                                                    <asp:ListItem Value="15" Text="15"></asp:ListItem>
                                                    <asp:ListItem Value="16" Text="16"></asp:ListItem>
                                                    <asp:ListItem Value="17" Text="17"></asp:ListItem>
                                                    <asp:ListItem Value="18" Text="18"></asp:ListItem>
                                                    <asp:ListItem Value="19" Text="19"></asp:ListItem>
                                                    <asp:ListItem Value="20" Text="20"></asp:ListItem>
                                                    <asp:ListItem Value="21" Text="21"></asp:ListItem>
                                                    <asp:ListItem Value="22" Text="22"></asp:ListItem>
                                                    <asp:ListItem Value="23" Text="23"></asp:ListItem>
                                                    <asp:ListItem Value="24" Text="24"></asp:ListItem>
                                                    <asp:ListItem Value="25" Text="25"></asp:ListItem>
                                                    <asp:ListItem Value="26" Text="26"></asp:ListItem>
                                                    <asp:ListItem Value="27" Text="27"></asp:ListItem>
                                                    <asp:ListItem Value="28" Text="28"></asp:ListItem>
                                                    <asp:ListItem Value="29" Text="29"></asp:ListItem>
                                                    <asp:ListItem Value="30" Text="30"></asp:ListItem>
                                                    <asp:ListItem Value="31" Text="31"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                            <div class="col-lg-4">
                                                <asp:DropDownList ID="ddlDowMonth" runat="server" CssClass="nice-select" Width="50">
                                                    <asp:ListItem Value="01" Text="MM"></asp:ListItem>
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
                                            <div class="col-lg-4">
                                                <asp:DropDownList ID="ddlDowYear" runat="server" CssClass="nice-select" Width="60">
                                                    <asp:ListItem Selected="True" Value="1900" Text="YYYY"></asp:ListItem>
                                                </asp:DropDownList>
                                            </div>
                                        </div>
                                    </div>
                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblConper" CssClass="label" runat="server"><span style="Color:Red">*</span>Contact Person</asp:Label>
                            <asp:TextBox ID="txtContact" runat="server" CssClass="input" Text='<%#Eval("Chemists_Contact")%>'
                                onfocus="this.style.backgroundColor='#E0EE9D'"
                                onblur="this.style.backgroundColor='White'" Width="100%" MaxLength="30" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,30,this)" onpaste="onlyAlphabets(event,30,this)" onDrag="return false" onDrop="return false"></asp:TextBox>
                                    </div>
                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblcat" runat="server" CssClass="label"><span style="Color:Red">*</span>Categories as per potential</asp:Label>
                             <asp:DropDownList ID="ddlCat" runat="server" CssClass="nice-select"></asp:DropDownList>
                                    </div>
                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblphone" runat="server" CssClass="label">Phone</asp:Label>
                            <asp:TextBox ID="txtPhone" runat="server" CssClass="input" Text='<%#Eval("Chemists_Phone")%>' Width="100%" MaxLength="15" onkeypress="return onlyNumbers(event,15);" onkeydown="onlyNumbers(event,15);" onpaste="onlyNumbers(event,15);"  ondrag="return false;" ondrop="return false;"></asp:TextBox>
                                    </div>
                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblTerritory" CssClass="label" runat="server"><span style="color: Red;padding-left:5px;">*</span>Territory</asp:Label>
                          <asp:DropDownList ID="ddlTerritory" runat="server" CssClass="nice-select">
                        </asp:DropDownList>
                          <%-- <asp:UpdatePanel ID="updatepanel1" runat="server">
                            <ContentTemplate>--%>
                                <asp:TextBox ID="txtTerritory" runat="server" SkinID="TxtBxAllowSymb" Width="100%"></asp:TextBox>
                                <asp:HiddenField ID="hdnTerritoryId" runat="server"></asp:HiddenField>
                                <asp:PopupControlExtender ID="txtTerritory_PopupControlExtender" runat="server" Enabled="True"
                                    ExtenderControlID="" TargetControlID="txtTerritory" PopupControlID="Panel2" OffsetY="22">
                                </asp:PopupControlExtender>
                                <asp:Panel ID="Panel2" runat="server" Height="116px" Width="100%" BorderStyle="Solid"
                                    BorderWidth="2px" Direction="LeftToRight" ScrollBars="Auto" BackColor="#CCCCCC"
                                    Style="display: none">
                                       <div style="height: 17px; position: relative; background-color: #4682B4; text-transform: capitalize;
                                        width: 100%; float: left" align="right">
                                        <div class="closeLoginPanel">
                                            <a onclick="Sys.Extended.UI.PopupControlBehavior.__VisiblePopup.hidePopup();return false;"
                                                title="Close">X</a>
                                        </div>
                                    </div>
                                    <asp:CheckBoxList ID="ChkTerritory" runat="server" Width="100%" DataTextField="Territory_Name"
                                        DataValueField="Territory_Code" AutoPostBack="True" OnSelectedIndexChanged="ChkTerritory_SelectedIndexChanged"
                                        onclick="checkAll(this);">
                                    </asp:CheckBoxList>
                                </asp:Panel>
                          <%--  </ContentTemplate>
                        </asp:UpdatePanel>--%>
                                        <%--</ContentTemplate>
                                        </asp:UpdatePanel>--%>
                                    </div>
                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblClass" CssClass="label" runat="server"><span style="color: Red;padding-left:5px;">*</span>Class</asp:Label>
                                        <asp:DropDownList ID="ddlClass" runat="server" CssClass="nice-select">
                                        </asp:DropDownList>
                                    </div>

                                </div>
                            </div>

                        </div>
                        <asp:Button ID="btnBack" CssClass="backbutton" Text="Back" runat="server" OnClick="btnBack_Click" />

                        </div>
                        <br />
                    <div class="single-des clearfix">
                            <center>
                                <asp:Button ID="btnUpdate" runat="server" Text="Save" OnClick="btnUpdate_Click" CssClass="savebutton" OnClientClick="return valid();" />
                            
                            </center>
                        </div>

                </div>
                <br />
            </div>
            <br />
            <br />
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../../../Images/loader.gif" alt="" />
            </div>
        </div>
    </form>
</body>
</html>
