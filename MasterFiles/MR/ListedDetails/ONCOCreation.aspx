<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ONCOCreation.aspx.cs" Inherits="MasterFiles_MR_ListedDetails_ONCOCreation" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src ="~/UserControl/MR_Menu.ascx" TagName ="Menu1" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>ONCO Creation</title>
        <%--<link type="text/css" rel="stylesheet" href="../../../css/style.css" />  --%>
       <link type="text/css" rel="stylesheet" href="../../../css/Grid.css" />
      <style type="text/css">
        .modal
        {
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
        .loading
        {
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
           /*.marRight
        {
            margin-right:35px;
        }*/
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
   <%-- <script type="text/javascript">
        function ValidateEmptyValue() {
            var grid = document.getElementById('<%= grdONCO.ClientID %>');
            if (grid != null) {

                var isEmpty = false;
                var Inputs = grid.getElementsByTagName("input");
                var cnt = 0;
                var index = '';
                for (i = 2; i < Inputs.length; i++) {
                    if (Inputs[i].type == 'text') {
                        if (i.toString().length == 1) {
                            index = cnt.toString() + i.toString();
                        }
                        else {
                            index = i.toString();
                        }
                        var ccuName = document.getElementById('grdONCO_ctl' + index + '_Onco_Name');

                        var Address = document.getElementById('grdONCO_ctl' + index + '_Onco_Address1');
                        var Contact = document.getElementById('grdONCO_ctl' + index + '_Onco_Contact');
                        var phoneNo = document.getElementById('grdONCO_ctl' + index + '_Onco_Phone');
                        var territory = document.getElementById('grdONCO_ctl' + index + '_ddlTerr');
                        if (ccuName.value != '' || Address.value != '' || Contact.value != '' || phoneNo.value != '' || territory.value != '0') {
                            isEmpty = true;
                        }
                        if (ccuName.value != '') {
                            if (Address.value == '') {
                                alert('Enter Address');
                                Address.focus();
                                return false;
                            }
                            if (Contact.value == '') {
                                alert('Enter Contact Name')
                                Contact.focus();
                                return false;
                            }
                            if (phoneNo.value == '') {
                                alert('Enter Phone no')
                                phoneNo.focus();
                                return false;
                            }
                            if (territory.value == '0') {
                                alert('Select territory')
                                territory.focus();
                                return false;
                            }
                        }
                        if (Address.value != '') {
                            if (ccuName.value == '') {
                                alert('Enter Name')
                                ccuName.focus();
                                return false;
                            }
                            if (Contact.value == '') {
                                alert('Enter Contact Name')
                                Contact.focus();
                                return false;
                            }
                            if (phoneNo.value == '') {
                                alert('Enter Phone no')
                                phoneNo.focus();
                                return false;
                            }
                            if (territory.value == '0') {
                                alert('Select territory')
                                territory.focus();
                                return false;
                            }
                        }
                        if (Contact.value != '') {
                            if (ccuName.value == '') {
                                alert('Enter Name')
                                ccuName.focus();
                                return false;
                            }
                            if (Address.value == '') {
                                alert('Enter Address')
                                Address.focus();
                                return false;
                            }
                            if (phoneNo.value == '') {
                                alert('Enter Phone no')
                                phoneNo.focus();
                                return false;
                            }
                            if (territory.value == '0') {
                                alert('Select territory')
                                territory.focus();
                                return false;
                            }
                        }
                        if (phoneNo.value != '') {
                            if (ccuName.value == '') {
                                alert('Enter Name')
                                ccuName.focus();
                                return false;
                            }
                            if (Contact.value == '') {
                                alert('Enter Contact Name')
                                Contact.focus();
                                return false;
                            }
                            if (Address.value == '') {
                                alert('Enter Address')
                                Address.focus();
                                return false;
                            }
                            if (territory.value == '0') {
                                alert('Select territory')
                                territory.focus();
                                return false;
                            }
                        }
                        if (territory.value != '0') {
                            if (ccuName.value == '') {
                                alert('Enter Name')
                                ccuName.focus();
                                return false;
                            }
                            if (Contact.value == '') {
                                alert('Enter Contact Name')
                                Contact.focus();
                                return false;
                            }
                            if (Address.value == '') {
                                alert('Enter Address')
                                Address.focus();
                                return false;
                            }
                            if (phoneNo.value == '') {
                                alert('Enter Phone no')
                                phoneNo.focus();
                                return false;
                            }
                        }

                    }
                }
                    if (isEmpty) {
                        alert('Enter any one Entry')
                        return true;
                    }
                    else
                        
                        return true;
                
               
            }
        }
</script>--%>

 <script type="text/javascript">
     function ValidateEmptyValue() {
         var grid = document.getElementById('<%= grdONCO.ClientID %>');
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
                     var ccuName = document.getElementById('grdONCO_ctl' + index + '_Onco_Name');
                     var territory = document.getElementById('grdONCO_ctl' + index + '_ddlTerr');
                     if (ccuName.value != '' && territory.value != '0') {
                         isEntry = true;
                     }
                     if (ccuName.value == '' && territory.value == '0') {
                         isEmpty = true;
                     }
                     if ((isEntry == false) || (isEmpty == false)) {
                         if (ccuName.value == '') {
                             alert('Enter Name');
                             ccuName.focus();
                             return false;
                         }                       
                         else if (territory.value == '0') {
                             alert('Select territory')
                             territory.focus();
                             return false;
                         }
                     }
                 }
             }

         }
         if (isEntry) {
             return true;
         }
     }
</script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
     <div id="Divid" runat="server">
        </div>

        <div class="container home-section-main-body position-relative clearfix">
            <br />
            <div class="row justify-content-center ">
                <div class="col-lg-11">
                    <h2 class="text-center">ONCO Creation</h2>
                    <asp:Panel ID="pnlsf" runat="server" HorizontalAlign="Right" Style="text-align: center; font-size: 18px;" CssClass="marRight">
                        <asp:Label ID="lblTerrritory" runat="server" Visible="true"></asp:Label>
                    </asp:Panel>
                     <br />
                    <div class="designation-reactivation-table-area clearfix">
                        <div class="display-table clearfix">
                            <div class="table-responsive" style="scrollbar-width: thin;">
                                <table id="Table1" runat="server" width="90%">
                                    <tr>
                                        <td align="right" width="30%">
                                            <%-- <asp:Label ID="lblTerrritory" runat="server" Font-Size="12px" Font-Names="Verdana" Visible="true"></asp:Label>--%>
                                        </td>
                                    </tr>
                                    <tr>
                                        <td align="right" colspan="2">
                                           <%-- <asp:Button ID="btnBack" CssClass="savebutton" Text="Back" runat="server"
                                                OnClick="btnBack_Click" />--%>
                                        </td>
                                    </tr>
                                </table>  
                                 <br />     
                               
                                    <table runat="server" id="tblChemist" width="100%">
                                        <tr>
                                            
                                                        <td>
                                                            <asp:GridView ID="grdONCO" runat="server" Width="100%" HorizontalAlign="Center"
                                                                AutoGenerateColumns="false" AllowPaging="True" PageSize="10" OnRowCreated="grdONCO_RowCreated"
                                                                GridLines="None" CssClass="table" PagerStyle-CssClass="GridView1"
                                                                OnRowDataBound="grdONCO_RowDataBound" EmptyDataText="No Records Found"
                                                                AlternatingRowStyle-CssClass="alt">
                                                                <Columns>
                                                                    <asp:TemplateField HeaderText="#">
                                                                        <ItemTemplate>
                                                                            <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Name of ONCO" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center" ItemStyle-CssClass="align">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="ONCO_Name" runat="server" CssClass="input" Height="40px" onkeypress="AlphaNumeric_NoSpecialChars(event)" MaxLength="250" Text='<%#Eval("ONCO_Name")%>'></asp:TextBox>
                                                                        </ItemTemplate>
                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                    </asp:TemplateField>
                                                                    <asp:TemplateField HeaderText="Address" ItemStyle-HorizontalAlign="Left" HeaderStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:TextBox ID="Address" runat="server" CssClass="input" Height="40px" MaxLength="250" Text='<%#Eval("Address")%>' onkeypress="AlphaNumeric(event);"></asp:TextBox>
                                                                        </ItemTemplate>
                                                                        <ItemStyle HorizontalAlign="Left"></ItemStyle>
                                                                    </asp:TemplateField>
                                                                   
                                                                    <asp:TemplateField HeaderText="Speciality" HeaderStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:DropDownList ID="ddlspec" runat="server" Width="120%" CssClass="nice-select" DataSource="<%# FillCategory() %>"
                                                                                DataTextField="Doc_Special_Name" DataValueField="Doc_Special_Code">
                                                                            </asp:DropDownList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>
                                                                    

                                                                     <asp:TemplateField HeaderText="Territory" HeaderStyle-HorizontalAlign="Center">
                                                                        <ItemTemplate>
                                                                            <asp:DropDownList ID="ddlTerr" runat="server" Width="120%" CssClass="nice-select" DataSource="<%# FillTerritory() %>" 
                                                                                DataTextField="Territory_Name" DataValueField="Territory_Code">
                                                                            </asp:DropDownList>
                                                                        </ItemTemplate>
                                                                    </asp:TemplateField>

                                                                </Columns>
                                                            </asp:GridView>
                                                        </td>
                                                    </tr>
                                                    <tr>
                                                        <td>&nbsp;</td>
                                                    </tr>
                                                    <tr>
                                                        <td align="center">
                                                            <asp:Button ID="btnSave" CssClass="savebutton" runat="server" Text="Save" OnClientClick="return ValidateEmptyValue()"
                                                                OnClick="btnSave_Click" />

                                                            <asp:Button ID="btnClear" CssClass="resetbutton" runat="server" Text="Clear"
                                                                OnClick="btnClear_Click" />
                                                        </td>
                                                    </tr>
                                                </table>
                                           
                                        
                               </div>
                            </div>
                        </div>
                    </div>
                <asp:Button ID="btnBack" runat="server" CssClass="backbutton" Text="Back" OnClick="btnBack_Click" />
            </div>
        </div>
        <br /><br />
      <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../../Images/loader.gif" alt="" />
        </div>
    </div>
    </form>
</body>
</html>
