<%@ Page Language="C#" AutoEventWireup="true" CodeFile="AddListeddr_Associate.aspx.cs" Inherits="MasterFiles_MR_ListedDoctor_AddListeddr_Associate" %>

<!DOCTYPE html>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu1" TagPrefix="ucl2" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Associate Listed Doctor Creation</title>
    <script type="text/javascript" src="../../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../../JsFiles/jquery-1.10.1.js"></script>

    <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />
    <link href="../../../assets/css/Calender_CheckBox.css" rel="stylesheet" />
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

        .marRight {
            margin-right: 35px;
        }

        .normal {
            background-color: white;
        }

        .highlight_clr {
            /*background-color: LightBlue;*/
        }

        .clp {
            border-collapse: collapse;
            background-color: White;
        }

        .closeLoginPanel {
            font-family: Verdana, Helvetica, Arial, sans-serif;
            height: 14px;
            font-size: 11px;
            font-weight: bold;
            position: absolute;
            top: -2px;
            right: 1px;
        }

            .closeLoginPanel a {
                /*background-color: Yellow;*/
                cursor: pointer;
                color: Black;
                text-align: center;
                text-decoration: none;
                padding: 3px;
            }

        .width {
            min-width: 230px;
        }
    </style>
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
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
    <script type="text/javascript">
</script>
    <script type="text/javascript">
        <%--  function ValidateEmptyValue() {

            var grid = document.getElementById('<%= grdListedDR.ClientID %>');

            if (grid != null) {

                var Inputs = grid.getElementsByTagName("input");
                var cnt = 0;
                var index = '';
                var isEntry = false;
                for (i = 2; i < Inputs.length; i++) {
                    if (Inputs[i].type == 'text') {
                        if (i.toString().length == 1) {

                            index = cnt.toString() + i.toString();
                        }
                        else {

                            index = i.toString();
                        }
                        var isEmpty = false;
                        var DoctorName = document.getElementById('grdListedDR_ctl' + index + '_ListedDR_Name');
                        var Mobile = document.getElementById('grdListedDR_ctl' + index + '_ListedDr_Mobile');
                        var Email = document.getElementById('grdListedDR_ctl' + index + '_ListedDr_Email');
                        var Designation = document.getElementById('grdListedDR_ctl' + index + '_ddlDesignation');
                        var Category = document.getElementById('grdListedDR_ctl' + index + '_ddlCatg');
                         
                                            
                        var Qual = document.getElementById('grdListedDR_ctl' + index + '_ddlQual');
                        var Class = document.getElementById('grdListedDR_ctl' + index + '_ddlClass');

                        var Speciality = document.getElementById('grdListedDR_ctl' + index + '_ddlspcl');
                        var Territory = document.getElementById('grdListedDR_ctl' + index + '_ddlTerr');
                        if (DoctorName.value != '' && Mobile.value != '' && Email.value != '' && Designation.value != '---select---' && Category.value != '0' && Speciality.value != '0' && Territory.value != '0' && Qual.value != '0' && Class.value!= '0') {
                            isEntry = true;
                        }
                        if (DoctorName.value == '' && Mobile.value != '' && Email.value != '' && Designation.value != '---select---' && Category.value == '0' && Speciality.value == '0' && Territory.value == '0' && Qual.value != '0' && Class.value!= '0') {
                            isEmpty = true;
                        }
                        if ((isEntry == false) || (isEmpty == false)) {
                            var mailformat = /([A-Z0-9a-z_-][^@])+?@[^$#<>?]+?\.[\w]{2,4}/;

                            if (DoctorName.value == '') {
                                alert('Enter Listed Doctor Name');
                                DoctorName.focus();
                                return false;
                            }
                            else if (Mobile.value == '') {
                                alert('Enter Mobile');
                                Mobile.focus();
                                return false;
                            }
                            else if (Email.value == '') {
                                alert('Enter Email');
                                Email.focus();
                                return false;
                            }

                            else if (mailformat.test(Email.value) == false) { alert("Must Valid EMail"); Email.focus(); return false; }

                            else if (Designation.value == '---select---') {
                                alert('Select Designation');
                                Designation.focus();
                                return false;
                            }
                            else if (Category.value == '0') {
                                alert('Select Category');
                                Category.focus();
                                return false;
                            }

                            else if (Speciality.value == '0') {
                                alert('Select Speciality');
                                Speciality.focus();
                                return false;
                            }
                            else if (Qual.value == '0') {
                                alert('Select Qualification');
                                Qual.focus();
                                return false;
                            }
                            else if (Class.value == '0') {
                                alert('Select Class');
                                Class.focus();
                                return false;
                            }

                            else if (Territory.value == '0') {
                                alert('Select Territory');
                                Territory.focus();
                                return false;
                            }
                        }
                    }
                }
            }
            if (isEntry) {
                return true;
            }
        }--%>

        function ValidateEmptyValue() {

            var grid = document.getElementById('<%= grdListedDR.ClientID %>');

            if (grid != null) {

                //var Inputs = grid.getElementsByTagName("input");
                var Inputs = grid.getElementsByClassName("RowsInput");
                var cnt = 0;
                var index = '';
                var isEntry = false;
                var OneRow = 0;
                for (i = 2; i < Inputs.length; i++) {
                    if (Inputs[i].type == 'text') {
                        if (i.toString().length == 1) {

                            index = cnt.toString() + i.toString();
                        }
                        else {

                            index = i.toString();
                        }
                        console.log(index);
                        var isEmpty = false;
                        var DoctorName = document.getElementById('grdListedDR_ctl' + index + '_ListedDR_Name');
                        var Mobile = document.getElementById('grdListedDR_ctl' + index + '_ListedDr_Mobile');
                        var Email = document.getElementById('grdListedDR_ctl' + index + '_ListedDr_Email');
                        var Designation = document.getElementById('grdListedDR_ctl' + index + '_ddlDesignation');
                        var Category = document.getElementById('grdListedDR_ctl' + index + '_ddlCatg');


                        var Qual = document.getElementById('grdListedDR_ctl' + index + '_ddlQual');
                        var Class = document.getElementById('grdListedDR_ctl' + index + '_ddlClass');

                        var Speciality = document.getElementById('grdListedDR_ctl' + index + '_ddlspcl');
                        var Territory = document.getElementById('grdListedDR_ctl' + index + '_ddlTerr');
               
                        if (DoctorName.value != '' && Mobile.value != '' && Email.value != '' && Designation.value != '---select---' && Category.value != '0' && Speciality.value != '0' && Territory.value != '0' && Qual.value != '0' && Class.value != '0') {
                            isEntry = true;
                        }
                        if (DoctorName.value == '' && Mobile.value != '' && Email.value != '' && Designation.value != '---select---' && Category.value == '0' && Speciality.value == '0' && Territory.value == '0' && Qual.value != '0' && Class.value != '0') {
                            isEmpty = true;
                        }
                  
                        if ((isEntry == false) || (isEmpty == false)) {
                            var mailformat = /([A-Z0-9a-z_-][^@])+?@[^$#<>?]+?\.[\w]{2,4}/;

                            //if (DoctorName.value == '') { alert('Enter Listed Doctor Name'); DoctorName.focus(); return false; }

                            if (DoctorName.value != '') {
                                //if (Mobile.value == '') { alert('Enter Mobile'); Mobile.focus(); return false; }

                                //else if (Email.value == '') { alert('Enter Email'); Email.focus(); return false; }

                                //else if (mailformat.test(Email.value) == false) { alert("Must Valid EMail"); Email.focus(); return false; }

                                if (Email.value != '') {
                                    if (mailformat.test(Email.value) == false) { alert("Must Valid EMail"); Email.focus(); return false; }
                                }

                                else if (Designation.value == '---select---') { alert('Select Designation'); Designation.focus(); return false; }

                                else if (Category.value == '0') { alert('Select Category'); Category.focus(); return false; }

                                else if (Speciality.value == '0') { alert('Select Speciality'); Speciality.focus(); return false; }

                                else if (Qual.value == '0') { alert('Select Qualification'); Qual.focus(); return false; }

                                else if (Class.value == '0') { alert('Select Class'); Class.focus(); return false; }

                                else if (Territory.value == '0') { alert('Select Territory'); Territory.focus(); return false; }
                            } else {OneRow = OneRow + 1; }
                            
                        }
                    }
                }
                if (OneRow == 3) { alert('Enter all options in one row'); return false; }
            }
            if (isEntry) {
                return true;
            }
        }
    </script>
    <script type="text/javascript">
        function numeric(evt) {
               evt = (evt) ? evt : window.event;
                var charCode = (evt.which) ? evt.which : evt.keyCode;
                if (charCode > 31 && (charCode < 48 || charCode > 57)) {
                    return false;
                }
                return true;
        }
    </script>
    <style type="text/css">
        .AutoExtender {
            font-family: Verdana, Helvetica, sans-serif;
            font-size: .8em;
            font-weight: normal;
            border: solid 1px #006699;
            line-height: 20px;
            padding: 10px;
            background-color: White;
            margin-left: 10px;
            overflow-y: scroll;
            height: 200px;
        }

        .AutoExtenderList {
            border-bottom: dotted 1px #006699;
            cursor: pointer;
            color: Black;
        }

        .AutoExtenderHighlight {
            color: White;
            background-color: #006699;
            cursor: pointer;
        }

        #divwidth {
            width: 150px !important;
        }

            #divwidth div {
                width: 150px !important;
            }

        .display-table .table td {
            padding: 5px !important;
        }
    </style>
    <script type="text/javascript">
        function HidePopup() {

            var popup = $find('txtTerritory_PopupControlExtender');
            popup.hide();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server" name="frmquickproduct_entry" method="post">

        <div>
            <div id="Divid" runat="server"></div>

            <div class=" home-section-main-body position-relative clearfix">
                <br />
                <div class="row justify-content-center ">
                    <div class="col-lg-5">
                        <h2 class="text-center"><asp:label ID="lbltitle" runat="server"> </asp:label></h2>
                        <asp:Panel ID="pnlsf" runat="server" HorizontalAlign="Center">
                            <asp:Label ID="lblTerrritory" runat="server" Visible="true"></asp:Label>
                        </asp:Panel>
                        <div class="designation-area clearfix">
                            <div class="single-des clearfix">
                                <div class="single-des-option">
                                    <asp:Label ID="lblDr" runat="server" Text="Listed Doctor Name" CssClass="label"></asp:Label>
                                    <asp:DropDownList ID="ddldr" runat="server" CssClass="custom-select2 nice-select"></asp:DropDownList>
                                </div>
                            </div>
                        </div>
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <asp:Button ID="btnGo" Text="GO" CssClass="savebutton" runat="server" OnClick="btnGo_Click" />
                            <asp:Button ID="btnclr" OnClick="btnClear_Click" runat="server" Text="Clear" CssClass="resetbutton"></asp:Button>
                        </div>
                    </div>
                    <div class="col-lg-12">
                        <div class="designation-reactivation-table-area clearfix">
                            <br />
                            <div class="display-table clearfix">
                                <div class="table-responsive" >
                                    <asp:GridView ID="grdListedDR" runat="server" HorizontalAlign="Center" OnRowCreated="grdListedDR_RowCreated"
                                        AutoGenerateColumns="false" AllowPaging="True" PageSize="10" GridLines="None" Style="overflow-x: scroll;"
                                        OnRowDataBound="grdListedDR_RowDataBound" OnPageIndexChanging="grdListedDR_PageIndexChanging"
                                        CssClass="table" PagerStyle-CssClass="gridview1">
                                        <Columns>
                                            <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblSNo" runat="server" Text='<%# ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Initial">
                                                <ItemStyle HorizontalAlign="Center" />
                                                <ItemTemplate>
                                                    <asp:Label ID="lblIni" runat="server" Text="Dr."></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                           
                                            <asp:TemplateField HeaderText="Associate Name" HeaderStyle-HorizontalAlign="Center">
                                                <ItemStyle Width="160px" />
                                                <ItemTemplate>
                                                    <asp:hiddenfield ID="hdnListedDrCode" runat="server" Value='<%#Eval("ListedDrCode")%>'></asp:hiddenfield>
                                                    <asp:TextBox ID="ListedDR_Name" CssClass="input RowsInput" Height="38px" onkeypress="AlphaNumeric_NoSpecialChars(event);" runat="server" Width="150px"
                                                        Text='<%#Eval("ListedDR_Name")%>'></asp:TextBox>
                                                    <asp:AutoCompleteExtender ID="AutoCompleteExtender1" runat="server"
                                                        ServiceMethod="AutoCompleteAjaxRequest"
                                                        ServicePath="~/MasterFiles/MR/ListedDoctor/Webservice/AutoComplete.asmx"
                                                        MinimumPrefixLength="1" CompletionInterval="100"
                                                        EnableCaching="false" CompletionSetCount="10"
                                                        TargetControlID="ListedDR_Name"
                                                        FirstRowSelected="false">
                                                    </asp:AutoCompleteExtender>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Mobile" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="ListedDr_Mobile" onkeypress="return numeric(event);" runat="server" CssClass="input" Height="38px" MaxLength="10" Width="100px" Text='<%#Eval("ListedDr_Mobile")%>'></asp:TextBox>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Email ID" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="ListedDr_Email" runat="server" CssClass="input" Height="38px" MaxLength="250" Width="150px" Text='<%#Eval("ListedDr_Email")%>'></asp:TextBox>
                                                </ItemTemplate>
                                                <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Designation" HeaderStyle-HorizontalAlign="Center" ItemStyle-CssClass="width">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlDesignation" runat="server" CssClass="nice-select" SelectedValue='<%#Eval("doc_designName")%>' >
                                                        <asp:ListItem Value="---select---"></asp:ListItem>
                                                        <asp:ListItem Value="Embryologist"></asp:ListItem>
                                                        <asp:ListItem Value="Andrologist"></asp:ListItem>
                                                        <asp:ListItem Value="Purchase Incharge"></asp:ListItem>
                                                        <asp:ListItem Value="Adminstrator"></asp:ListItem>
                                                        <asp:ListItem Value="Pharmacy Incharge"></asp:ListItem>
                                                        <asp:ListItem Value="Junior Doctor"></asp:ListItem>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Category" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlCatg" runat="server" CssClass="nice-select" DataSource="<%# FillCategory() %>"
                                                        DataTextField="Doc_Cat_SName" DataValueField="Doc_Cat_Code" SelectedValue='<%#Eval("Doc_Cat_Code")%>'>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Speciality" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlspcl" runat="server" CssClass="nice-select" DataSource="<%# FillSpeciality() %>"
                                                        DataTextField="Doc_Special_SName" DataValueField="Doc_Special_Code" SelectedValue='<%#Eval("Doc_Special_Code")%>'>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                           
                                            <asp:TemplateField HeaderText="Qualification" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlQual" runat="server" CssClass="nice-select" DataSource="<%# FillQualification() %>"
                                                        DataTextField="Doc_QuaName" DataValueField="Doc_QuaCode" SelectedValue='<%#Eval("Doc_QuaCode")%>'>
                                                        <%--<asp:ListItem Value="0">-select-</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Class" HeaderStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlClass" runat="server" CssClass="nice-select" DataSource="<%# FillClass() %>"
                                                        DataTextField="Doc_ClsSName" DataValueField="Doc_ClsCode" SelectedValue='<%#Eval("Doc_ClsCode")%>'>
                                                        <%--<asp:ListItem Value="0">-select-</asp:ListItem>--%>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField HeaderText="Territory" HeaderStyle-HorizontalAlign="Center" ItemStyle-CssClass="width">

                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlTerr" runat="server" CssClass="nice-select" DataSource="<%# FillTerritory() %>"
                                                        DataTextField="Territory_Name" DataValueField="Territory_Code" SelectedValue='<%#Eval("Territory_Code")%>'>
                                                    </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                        </Columns>
                                    </asp:GridView>

                                </div>
                            </div>

                        </div>

                        <br />
                        <br />
                        <center>
                            <asp:Button ID="btnSave" CssClass="savebutton" runat="server" Visible="false" Text="Save" OnClick="btnSave_Click" OnClientClick="return ValidateEmptyValue()" />
                            <asp:Button ID="btnClear" CssClass="savebutton" runat="server" Visible="false" Text="Clear" OnClick="btnClear_Click" /></center>
                    </div>
                    <asp:Button ID="btnBack" CssClass="backbutton" PostBackUrl="~/MasterFiles/MR/ListedDoctor/AssociateLstDoctor.aspx" Text="Back" runat="server" />
                </div>
            </div>
            <br />
            <br />
        </div>
        <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../../Images/loader.gif" alt="" />
        </div>
    </form>
</body>
</html>
