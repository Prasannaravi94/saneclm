<%@ Page Language="C#" AutoEventWireup="true" CodeFile="LeavePolicy_Setup.aspx.cs" Inherits="MasterFiles_Options_LeavePolicy_Setup" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <%--<link type="text/css" rel="stylesheet" href="../../css/style.css" />--%>
    <script src="http://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />

    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <link href="../../JScript/DateJs/AlertCSS.css" rel="stylesheet" type="text/css" />
    <script src="../../JScript/DateJs/ValidationAlertJs.js" type="text/javascript"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <style type="text/css">
        #Pnltable .input {
            width: 100%;
        }
    </style>


    <script type="text/javascript">
        function Validate() {
            var radio = document.getElementById('<%=rdoHSInbetween.ClientID %>');
            var listItemArray = radio.getElementsByTagName('input');
            var isValid = false;
            for (var i = 0; i < listItemArray.length; i++) {
                if (listItemArray[i].checked) {
                    isValid = true;
                    break;
                }
            }
            if (isValid == false) {
                alert("select Inbetween Holidays/Sunday will be considered as Leave");
                return false;
            }



            var radio1 = document.getElementById('<%=rdoStartHoliday.ClientID %>');
            var listItemArray1 = radio1.getElementsByTagName('input');
            var isValid1 = false;
            for (var i = 0; i < listItemArray1.length; i++) {
                if (listItemArray1[i].checked) {
                    isValid1 = true;
                    break;
                }
            }
            if (isValid1 == false) {
                alert("select Leave Starts with Holiday to be allowed");
                return false;
            }

            var radio2 = document.getElementById('<%=rdoEndHoliday.ClientID %>');
            var listItemArray2 = radio2.getElementsByTagName('input');
            var isValid2 = false;
            for (var i = 0; i < listItemArray2.length; i++) {
                if (listItemArray2[i].checked) {
                    isValid2 = true;
                    break;
                }
            }
            if (isValid2 == false) {
                alert("select Leave Ends with Holiday to be allowed");
                return false;
            }

            var radio3 = document.getElementById('<%=rdoStartSunday.ClientID %>');
            var listItemArray3 = radio3.getElementsByTagName('input');
            var isValid3 = false;
            for (var i = 0; i < listItemArray3.length; i++) {
                if (listItemArray3[i].checked) {
                    isValid3 = true;
                    break;
                }
            }
            if (isValid3 == false) {
                alert("select Leave Starts with Sunday to be allowed");
                return false;
            }


            var radio4 = document.getElementById('<%=rdoEndSunday.ClientID %>');
            var listItemArray4 = radio4.getElementsByTagName('input');
            var isValid4 = false;
            for (var i = 0; i < listItemArray4.length; i++) {
                if (listItemArray4[i].checked) {
                    isValid4 = true;
                    break;
                }
            }
            if (isValid4 == false) {
                alert("select Leave Ends with Sunday to be allowed");
                return false;
            }

            var radio5 = document.getElementById('<%=rdoLeaveExConti.ClientID %>');
            var listItemArray5 = radio5.getElementsByTagName('input');
            var isValid5 = false;
            for (var i = 0; i < listItemArray5.length; i++) {
                if (listItemArray5[i].checked) {
                    isValid5 = true;
                    break;
                }
            }
            if (isValid5 == false) {
                alert("select Inbetween Holiday/Weekoff Consider Continuity");
                return false;
            }

            var radio6 = document.getElementById('<%=rdoNationalHoliday.ClientID %>');
            var listItemArray6 = radio6.getElementsByTagName('input');
            var isValid6 = false;
            for (var i = 0; i < listItemArray6.length; i++) {
                if (listItemArray6[i].checked) {
                    isValid6 = true;
                    break;
                }
            }
            if (isValid6 == false) {
                alert("select Inbetween National Holiday will be Consider as Leave");
                return false;
            }
        }
    </script>
    <script type="text/javascript">

        function gridValidate() {
            var grid = document.getElementById("<%=grdLeave.ClientID %>");
            var inputs = grid.getElementsByTagName("INPUT");

            var isValid = true;
            for (var i = 0; i < inputs.length; i++) {

                if (inputs[i].type == "text") {
                    var label = inputs[i].parentNode.getElementsByTagName("SPAN")[0];
                    if (inputs[i].value == "") {
                        alert('Enter all Values');
                        isValid = false;
                        break;
                    } else {
                        //return true;
                        if (inputs[i].value > inputs.length) {
                            //alert('Enter Valid No');
                            alert('Serial No Should not more than ' + inputs.length);
                            isValid = false;
                            break;
                        }
                        else {
                            //return true;
                            for (var j = 0; j < inputs.length; j++) {
                                if (i != j) {
                                    if (inputs[i].value == inputs[j].value) {
                                        alert('Duplicate Serial No Exist!');
                                        isValid = false;
                                        //break;
                                    }
                                    else {
                                        //return true;
                                    }
                                }
                                if (isValid == false) {
                                    break;
                                }
                            }
                        }
                    }

                }

                if (isValid == false) {
                    break;
                }
            }

            return isValid;
        }
    </script>
   <script type="text/javascript" src="../../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../../JsFiles/jquery-1.10.1.js"></script>
    <link href="../../../assets/css/select2.min.css" rel="stylesheet" />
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
            <ucl:Menu ID="menu1" runat="server" />
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <h2 class="text-center" style="border-bottom: none !important;" runat="server">Leave Policy Setup</h2>

                        <div class="row justify-content-center">
                            <div class="col-lg-3">
                                <div class="designation-area clearfix">

                                    <div class="single-des clearfix">
                                        <asp:Label ID="lblLeaveType" runat="server" Text="Leave Type" CssClass="label"></asp:Label>
                                        <asp:DropDownList ID="ddlLeaveType" runat="server" CssClass="custom-select2 nice-select" OnSelectedIndexChanged="ddlLeaveType_SelectedIndexChanged" AutoPostBack="true"></asp:DropDownList>
                                    </div>

                                    <div class="w-100 designation-submit-button text-center clearfix">
                                        <asp:Button ID="btnGo" runat="server" Text="Go" OnClick="btnGo_Click" CssClass="savebutton" Width="30%" />
                                    </div>
                                </div>
                            </div>
                        </div>
                        <br />
                        <br />
                        <div class="row justify-content-center">
                            <div class="col-lg-6">
                                <asp:Panel ID="Pnltable" runat="server" Visible="false">
                                    <div class="designation-area clearfix card border-primary" style="padding: 30px">
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label1" runat="server" Text="Maximum Continuous days" CssClass="label"> </asp:Label>
                                            <asp:TextBox ID="txtMaxContdays" runat="server" CssClass="input"></asp:TextBox>
                                        </div>

                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label2" runat="server" Text="Maximum days per Month" CssClass="label"> </asp:Label>
                                            <asp:TextBox ID="txtMaxdaysMonth" runat="server" CssClass="input"></asp:TextBox>
                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label3" runat="server" Text="No of Minimum days" CssClass="label"> </asp:Label>
                                            <asp:TextBox ID="txtMinDays" runat="server" CssClass="input"></asp:TextBox>
                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label4" runat="server" Text="Inbetween Holidays/Sunday will be considered as Leave" CssClass="label"> </asp:Label>

                                            <asp:RadioButtonList ID="rdoHSInbetween" runat="server" RepeatDirection="Horizontal" CssClass="pull-right" OnSelectedIndexChanged="rdoHSInbetween_SelectedIndexChanged" AutoPostBack="true">
                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                <asp:ListItem Value="0">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>

                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label13" runat="server" Text="Inbetween National Holidays will be considered as Leave" CssClass="label"> </asp:Label>

                                            <asp:RadioButtonList ID="rdoNationalHoliday" runat="server" RepeatDirection="Horizontal" CssClass="pull-right">
                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                <asp:ListItem Value="0">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>


                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label5" runat="server" Text="Leave Starts with Holiday to be allowed" CssClass="label"> </asp:Label>

                                            <asp:RadioButtonList ID="rdoStartHoliday" runat="server" RepeatDirection="Horizontal" CssClass="pull-right">
                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                <asp:ListItem Value="0">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label8" runat="server" Text="Leave Ends with Holiday to be allowed" CssClass="label"> </asp:Label>

                                            <asp:RadioButtonList ID="rdoEndHoliday" runat="server" RepeatDirection="Horizontal" CssClass="pull-right">
                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                <asp:ListItem Value="0">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label9" runat="server" Text="Leave Starts with Sunday to be allowed" CssClass="label"> </asp:Label>

                                            <asp:RadioButtonList ID="rdoStartSunday" runat="server" RepeatDirection="Horizontal" CssClass="pull-right">
                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                <asp:ListItem Value="0">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label10" runat="server" Text="Leave Ends with Sunday to be allowed" CssClass="label"> </asp:Label>

                                            <asp:RadioButtonList ID="rdoEndSunday" runat="server" RepeatDirection="Horizontal" CssClass="pull-right">
                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                <asp:ListItem Value="0">No</asp:ListItem>
                                            </asp:RadioButtonList>

                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label7" runat="server" Text="" CssClass="label"> </asp:Label>

                                            <asp:CheckBoxList ID="chkboxLeave" runat="server" DataTextField="Leave_Name" DataValueField="Leave_Code"
                                                CssClass="pull-right" RepeatColumns="4" RepeatDirection="vertical"
                                                TabIndex="7">
                                            </asp:CheckBoxList>
                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label12" runat="server" Text="(Inbetween Holiday/Weekoff Consider Continuity)" CssClass="label"> </asp:Label>

                                            <asp:RadioButtonList ID="rdoLeaveExConti" runat="server" RepeatDirection="Horizontal" CssClass="pull-right">
                                                <asp:ListItem Value="1">Yes</asp:ListItem>
                                                <asp:ListItem Value="0">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label6" runat="server" Text="Leave Taken Before days" CssClass="label"> </asp:Label>

                                            <asp:TextBox ID="txtTakenBefore" runat="server" CssClass="input"></asp:TextBox>
                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label11" runat="server" Text="Maximum Continuous days for Attachment" CssClass="label"> </asp:Label>

                                            <asp:TextBox ID="txtAttachment" runat="server" CssClass="input"></asp:TextBox>
                                        </div>
                                        <div class="w-100 designation-submit-button text-center clearfix">
                                            <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="savebutton" Visible="false" OnClick="btnSubmit_Click" OnClientClick="return Validate()" />
                                        </div>
                                    </div>
                                </asp:Panel>


                                <asp:Panel ID="Panel1" runat="server" Visible="false">
                                    <div class="designation-area clearfix card border-primary" style="padding: 30px">
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label14" runat="server" Text="Calender Year"
                                                CssClass="label"> </asp:Label>
                                            <asp:RadioButtonList ID="rdoCalenderYear" runat="server" RepeatDirection="Horizontal"
                                                CssClass="pull-right">
                                                <asp:ListItem Value="F">Full Year</asp:ListItem>
                                                <asp:ListItem Value="H">Half Year</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="single-des clearfix">
                                            <asp:Label ID="Label17" runat="server" Text="Leave Balance Sequencial deduction Method Automatic"
                                                CssClass="label"> </asp:Label>
                                            <asp:RadioButtonList ID="rdodeduction" runat="server" RepeatDirection="Horizontal"
                                                CssClass="pull-right">
                                                <asp:ListItem Value="Y">Yes</asp:ListItem>
                                                <asp:ListItem Value="N">No</asp:ListItem>
                                            </asp:RadioButtonList>
                                        </div>
                                        <div class="single-des clearfix">
                                            <div class="display-table clearfix">
                                                <div class="table-responsive" style="scrollbar-width: thin;">
                                                    <asp:GridView ID="grdLeave" runat="server" Width="80%" HorizontalAlign="Center"
                                                        EmptyDataText="No Records Found" AllowSorting="True" AutoGenerateColumns="false"
                                                        GridLines="None" CssClass="table">
                                                        <Columns>
                                                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Left">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblSNumber" runat="server" Text='<%#  (grdLeave.PageIndex * grdLeave.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Leave Code" Visible="false">
                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblLeaveCode" runat="server" Text='<%#Bind("Leave_code")%>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                            <asp:TemplateField HeaderText="Leave Name" 
                                                                ItemStyle-HorizontalAlign="Left">

                                                                <ItemTemplate>
                                                                    <asp:Label ID="lblLeaveName" runat="server" Text='<%# Bind("Leave_SName") %>'></asp:Label>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>

                                                            <asp:TemplateField HeaderText="New S.No" ItemStyle-Width="50%" 
                                                                ItemStyle-HorizontalAlign="Center">
                                                                <ItemTemplate>
                                                                    <asp:TextBox ID="txtSlNo" onkeypress="CheckNumeric(event);" runat="server" MaxLength="3" Text='<%# Bind("Leave_Sl_No") %>'
                                                                        Width="50%" CssClass="input"></asp:TextBox>
                                                                </ItemTemplate>
                                                            </asp:TemplateField>
                                                        </Columns>
                                                        <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black"
                                                            BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center"
                                                            VerticalAlign="Middle" />
                                                    </asp:GridView>
                                                </div>
                                            </div>
                                        </div>
                                        <div class="w-100 designation-submit-button text-center clearfix">
                                            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="savebutton"  OnClick="btnSave_Click" OnClientClick="return gridValidate()" />

                                        </div>
                                    </div>


                                </asp:Panel>

                            </div>
                        </div>

                    </div>
                </div>
            </div>

            <br />
            <br />
            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../../Images/loader.gif" alt="" />
            </div>
        </div>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>
</body>
</html>
