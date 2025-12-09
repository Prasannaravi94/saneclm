<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Customized_Report_Generation.aspx.cs" Inherits="MasterFiles_Customized_Report_Customized_Report_Generation" %>

<%@ Register Src="~/MasterFiles/Customized_Report/Customized_menu.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <style type="text/css">
        * {
            font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, 'Open Sans', 'Helvetica Neue', sans-serif;
            line-height: 1.5;
            box-sizing: border-box;
            color: #44585d;
        }

        body {
            height: 100vh;
            background-color: #ecf0f1;
            padding: 1.5rem;
            margin: 0;
        }

        .container {
            background-color: #fdfdfd;
            width: 100%;
            border-radius: 6px;
            box-shadow: 0 4px 28px rgba(123,151,158,.25);
            border: 1px solid #d6dee1;
            padding: 1rem;
            overflow: scroll;
        }

        h1 {
            margin: 0;
            text-align: center;
        }



        * {
            box-sizing: border-box;
        }

        table {
            border-collapse: collapse;
            border-spacing: 0;
            height: 100%;
            width: 100%;
        }

        .row {
            margin-left: -5px;
            margin-right: -5px;
            display: flex;
            justify-content: space-between;
        }

        .column {
            float: left;
            width: 20%;
            padding: 10px;
            flex-basis: 30%;
        }

        /* Clearfix (clear floats) */
        .row::after {
            content: "";
            clear: both;
            display: flex;
            justify-content: space-between;
        }

        table {
            border-collapse: collapse;
            border-spacing: 0;
            width: 100%;
            border: 1px solid #ddd;
        }

        th, td {
            text-align: left;
            padding: 8px;
        }

        tr:nth-child(even) {
            background-color: #f2f2f2;
        }

        .column2 {
            float: left;
            width: 50%;
            padding: 10px;
            flex-basis: 40%;
        }

        .table {
            border-collapse: collapse;
            border-spacing: 0;
            width: 100%;
            border: 1px solid #ddd;
        }

            .table th, td {
                text-align: left;
                padding: 8px;
            }

            .table th {
                text-align: left;
                padding: 5px;
                font-weight: bolder;
                font-size: 18px;
            }

            .table td {
                text-align: left;
                padding: 5px;
                font-weight: normal;
                font-size: 14px;
            }

            .table label {
                font-family: -apple-system, BlinkMacSystemFont, 'Segoe UI', Roboto, Oxygen, Ubuntu, Cantarell, 'Open Sans', 'Helvetica Neue', sans-serif;
            }

        .savebtn {
            width: 100px;
            height: 32px;
            border-radius: 8px;
            background-image: linear-gradient(to top, #000000 0%, #808080 100%);
            cursor: pointer;
            border: 0px;
            color: #ffffff;
            font-size: 14px;
            font-weight: 600;
            margin: 0 3px;
            padding: 0px;
            margin-top: 5px;
            margin-bottom: 5px;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
        <link href="../../css/bootstrap_Report.css"
            rel="stylesheet" type="text/css" />
        <script type="text/javascript" src="../../JsFiles/bootstrap-3.0.3.min.js"></script>
        <link href="../../css/bootstrap-multiselect.css"
            rel="stylesheet" type="text/css" />
        <script src="../../JsFiles/bootstrap-multiselect.js"
            type="text/javascript"></script>
        <script type="text/javascript">
            $(document).ready(function () {
                $("#btnSave").click(function () {
                    //var chkWork = $("#chkWork input:checked").length;
                    //var chkMaster = $("#chkMaster input:checked").length;
                    //var chklst = $("#chklst input:checked").length;
                    //var chkchem = $("#chkchem input:checked").length;
                    //var chkUnlst = $("#chkUnlst input:checked").length;
                    //var chklstun = $("#chklstun input:checked").length;
                    //var chkJoint = $("#chkJoint input:checked").length;
                    //var chkCat = $("#chkCat input:checked").length;
                    //var chkvisit = $("#chkvisit input:checked").length;
                    //var chkcatin = $("#chkcatin input:checked").length;                
                    //var chkcatvisit = $("#chkcatvisit input:checked").length;
                    //var chkadh = $("#chkadh input:checked").length;
                    //var ChkCall = $("#ChkCall input:checked").length;
                    //var chkCls = $("#chkCls input:checked").length;
                    //var lstSpecA = $("#lstSpecA input:checked").length;
                    //if (lstSpecA > 2)
                    //{
                    //    lstSpecA=1;
                    //}
                    //var lstcamp = $("#lstcamp input:checked").length;
                    //if (lstcamp > 2) {
                    //    lstcamp = 1;
                    //}
                    //var lstExp = $("#lstExp input:checked").length;
                    //if (lstExp > 2) {
                    //    lstExp = 1;
                    //}
                    //var lstBrand = $("#lstBrand input:checked").length;
                    //if (lstBrand > 2) {
                    //    lstBrand = 1;
                    //}
                    //var ChkCore = $("#ChkCore input:checked").length;
                    //var lstFeed = $("#lstFeed input:checked").length;
                    //if (lstFeed > 2) {
                    //    lstFeed = 1;
                    //}
                    //var chkSample = $("#chkSample input:checked").length;
                    //var chktp = $("#chktp input:checked").length;
                    //var chkexp = $("#chkexp input:checked").length;
                    //var ChkLeave = $("#ChkLeave input:checked").length;
                    //var ChkTarget = $("#ChkTarget input:checked").length;
                    //var chkmiss = $("#chkmiss input:checked").length;
                    //var ChkRCPA = $("#ChkRCPA input:checked").length;
                    //var ChkQuiz = $("#ChkQuiz input:checked").length;
                    //var final = chkWork + chkMaster + chklst + chkchem + chkUnlst + chklstun + chkJoint + chkCat + chkvisit + chkcatin + chkcatvisit + chkadh + ChkCall + chkCls + lstSpecA + lstcamp + lstExp + lstBrand + ChkCore + lstFeed + chkSample + chktp + chkexp + ChkLeave + ChkTarget + chkmiss + ChkRCPA + ChkQuiz;
                    //alert(final);
                    if(document.querySelectorAll('input[type="checkbox"]:checked').length >= 21)
                    {
                        alert("Kindly select less than 20 Parameter");
                        return false;
                    }

                    if (document.querySelectorAll('input[type="checkbox"]:checked').length == 0) {
                        alert("Kindly Select One Parameter");
                        return false;
                    }
                });
            });
            
        </script>
        <script type="text/javascript">
            $(function () {
                $('[id*=lstcamp]').multiselect({
                    enableFiltering: true,
                    maxHeight: 150,
                    enableCaseInsensitiveFiltering: true,
                    includeSelectAllOption: false,
                    buttonWidth: '200px',
                    onChange: function (option, checked) {
                        // Get selected options.
                        var selectedOptions = jQuery('#lstcamp option:selected');

                        if (selectedOptions.length >= 5) {
                            // Disable all other checkboxes.
                            var nonSelectedOptions = jQuery('#lstcamp option').filter(function () {
                                return !jQuery(this).is(':selected');
                            });

                            nonSelectedOptions.each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', true);
                                input.parent('li').addClass('disabled');
                            });
                        }
                        else {
                            // Enable all checkboxes.
                            jQuery('#lstcamp option').each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', false);
                                input.parent('li').addClass('disabled');
                            });
                        }
                    }
                });
                /*Add This to Block SHIFT Key*/
                var shiftClick = jQuery.Event("click");
                shiftClick.shiftKey = true;

                $(".multiselect-container li *").click(function (event) {
                    if (event.shiftKey) {
                        //alert("Shift key is pressed");
                        event.preventDefault();
                        return false;
                    }
                    else {
                        //alert('No shift hey');
                    }
                });

                $('[id*=lstSpecA]').multiselect({
                    enableFiltering: true,
                    maxHeight: 150,
                    enableCaseInsensitiveFiltering: true,
                    includeSelectAllOption: false,
                    buttonWidth: '180px',
                    onChange: function (option, checked) {
                        // Get selected options.
                        var selectedOptions = jQuery('#lstSpecA option:selected');

                        if (selectedOptions.length >= 5) {
                            // Disable all other checkboxes.
                            var nonSelectedOptions = jQuery('#lstSpecA option').filter(function () {
                                return !jQuery(this).is(':selected');
                            });

                            nonSelectedOptions.each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', true);
                                input.parent('li').addClass('disabled');
                            });
                        }
                        else {
                            // Enable all checkboxes.
                            jQuery('#lstSpecA option').each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', false);
                                input.parent('li').addClass('disabled');
                            });
                        }
                    }
                });


                /*Add This to Block SHIFT Key*/
                var shiftClick = jQuery.Event("click");
                shiftClick.shiftKey = true;

                $(".multiselect-container li *").click(function (event) {
                    if (event.shiftKey) {
                        //alert("Shift key is pressed");
                        event.preventDefault();
                        return false;
                    }
                    else {
                        //alert('No shift hey');
                    }
                });
                $('[id*=lstExp]').multiselect({
                    enableFiltering: true,
                    maxHeight: 150,
                    enableCaseInsensitiveFiltering: true,
                    includeSelectAllOption: false,
                    buttonWidth: '200px',
                    onChange: function (option, checked) {
                        // Get selected options.
                        var selectedOptions = jQuery('#lstExp option:selected');

                        if (selectedOptions.length >= 5) {
                            // Disable all other checkboxes.
                            var nonSelectedOptions = jQuery('#lstExp option').filter(function () {
                                return !jQuery(this).is(':selected');
                            });

                            nonSelectedOptions.each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', true);
                                input.parent('li').addClass('disabled');
                            });
                        }
                        else {
                            // Enable all checkboxes.
                            jQuery('#lstExp option').each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', false);
                                input.parent('li').addClass('disabled');
                            });
                        }
                    }
                });
                /*Add This to Block SHIFT Key*/
                var shiftClick = jQuery.Event("click");
                shiftClick.shiftKey = true;

                $(".multiselect-container li *").click(function (event) {
                    if (event.shiftKey) {
                        //alert("Shift key is pressed");
                        event.preventDefault();
                        return false;
                    }
                    else {
                        //alert('No shift hey');
                    }
                });
                $('[id*=lstBrand]').multiselect({
                    enableFiltering: true,
                    maxHeight: 150,
                    enableCaseInsensitiveFiltering: true,
                    includeSelectAllOption: false,
                    buttonWidth: '200px',
                    onChange: function (option, checked) {
                        // Get selected options.
                        var selectedOptions = jQuery('#lstBrand option:selected');

                        if (selectedOptions.length >= 5) {
                            // Disable all other checkboxes.
                            var nonSelectedOptions = jQuery('#lstBrand option').filter(function () {
                                return !jQuery(this).is(':selected');
                            });

                            nonSelectedOptions.each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', true);
                                input.parent('li').addClass('disabled');
                            });
                        }
                        else {
                            // Enable all checkboxes.
                            jQuery('#lstBrand option').each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', false);
                                input.parent('li').addClass('disabled');
                            });
                        }
                    }
                });
                /*Add This to Block SHIFT Key*/
                var shiftClick = jQuery.Event("click");
                shiftClick.shiftKey = true;

                $(".multiselect-container li *").click(function (event) {
                    if (event.shiftKey) {
                        //alert("Shift key is pressed");
                        event.preventDefault();
                        return false;
                    }
                    else {
                        //alert('No shift hey');
                    }
                });
                 $('[id*=lstFeed]').multiselect({
                    enableFiltering: true,
                    maxHeight: 150,
                    enableCaseInsensitiveFiltering: true,
                    includeSelectAllOption: false,
                    buttonWidth: '200px',
                    onChange: function (option, checked) {
                        // Get selected options.
                        var selectedOptions = jQuery('#lstFeed option:selected');

                        if (selectedOptions.length >= 5) {
                            // Disable all other checkboxes.
                            var nonSelectedOptions = jQuery('#lstFeed option').filter(function () {
                                return !jQuery(this).is(':selected');
                            });

                            nonSelectedOptions.each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', true);
                                input.parent('li').addClass('disabled');
                            });
                        }
                        else {
                            // Enable all checkboxes.
                            jQuery('#lstFeed option').each(function () {
                                var input = jQuery('input[value="' + jQuery(this).val() + '"]');
                                input.prop('disabled', false);
                                input.parent('li').addClass('disabled');
                            });
                        }
                    }
                });
                /*Add This to Block SHIFT Key*/
                var shiftClick = jQuery.Event("click");
                shiftClick.shiftKey = true;

                $(".multiselect-container li *").click(function (event) {
                    if (event.shiftKey) {
                        //alert("Shift key is pressed");
                        event.preventDefault();
                        return false;
                    }
                    else {
                        //alert('No shift hey');
                    }
                });
            });
        </script>
        <script type="text/javascript">
            function ValidateListBox(sender, args) {
                var options = document.getElementById("<%=lstSpecA.ClientID%>").options;
                if (options.length > 0) {
                    args.IsValid = true;
                }
                else {
                    args.IsValid = false;
                }
            }
        </script>
        <div>
            <ucl:Menu ID="menu1" runat="server" />
        </div>
        <center>
      <%--  <h2 id="head" runat="server" style="color:orangered">Customized Report - Generation</h2>--%>

          
           
                 <%--<asp:Label ID="lblName" runat="server" Font-Bold="true" ForeColor="orangered" Font-Names="Verdana" Font-Size="16px">Name of the Report</asp:Label>
                         &nbsp;&nbsp;    <asp:DropDownList ID="ddlName" AutoPostBack="true" runat="server" style="FONT-SIZE:medium; COLOR: #000000; padding: 2px 4px  0.3em; Height:28px;
    BORDER-TOP-STYLE: groove;    FONT-FAMILY: Verdana;    BORDER-RIGHT-STYLE: groove;    BORDER-LEFT-STYLE: groove;       BORDER-BOTTOM-STYLE: groove; " OnSelectedIndexChanged="ddlName_SelectedIndexChanged"></asp:DropDownList>
            --%>
         
<div class="container custom-scrollbar" style='overflow:scroll; width:100%;height:600px;'>
  <h1 id="head2" runat="server">Customized Report - </h1>

    <div class="row" >
  <div class="column">
    <table class="table">
         <tr>
        <th>Working Info</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkWork" runat="server">

                  <asp:ListItem Value="1">Days in Month <img src='../../Images/12_eye.png'  width='20px'/></asp:ListItem>
                    <asp:ListItem Value="2" Text="FW Days <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="NFW Days <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="4" Text="Leave <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="5" Text="Holiday and Sunday <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
</div>

        <div class="column">
            <table  class="table">
         <tr>
        <th>Master Info</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkMaster" runat="server">

                  <asp:ListItem Value="1" Text="Total Doctors in List <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Total Chemist in List <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Total Unlisted Drs in List <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="4" Text="Total Stockist in List"></asp:ListItem>
                    <asp:ListItem Value="5" Text="Total Hospital in List"></asp:ListItem>
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
        
        <div class="column">
            <table  class="table">
         <tr>
        <th>Listed Dr Info</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chklst" runat="server">

                  <asp:ListItem Value="1" Text="Listed Drs Met <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Listed Drs Seen <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="LstDr Coverage(%)"></asp:ListItem>
                    <asp:ListItem Value="4" Text="LstDr Call Average"></asp:ListItem>
                    <asp:ListItem Value="5" Text="LstDr Missed Call"></asp:ListItem>
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
           <div class="column">
            <table  class="table">
         <tr>
        <th>Chemists Info</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkchem" runat="server">

                 <asp:ListItem Value="1" Text="Chemists Met <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Chemists Seen <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Chem Coverage(%)"></asp:ListItem>
                    <asp:ListItem Value="4" Text="Chem Call Average"></asp:ListItem>
                    <asp:ListItem Value="5" Text="Chem Missed Chemist"></asp:ListItem>
                  
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
      
        </div>
      <div class="row" >
               <div class="column">
            <table class="table">
         <tr>
        <th>Unlisted Drs Info</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkUnlst" runat="server">

                  <asp:ListItem Value="1" Text="Unlisted Drs Met <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Unlisted Drs Seen <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Unlst Coverage(%)"></asp:ListItem>
                    <asp:ListItem Value="4" Text="Unlst Call Average"></asp:ListItem>
                    <asp:ListItem Value="5" Text="Unlst Missed Call"></asp:ListItem>
                  
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
  <div class="column">
    <table class="table">
         <tr>
        <th>Listed Drs + Unlisted Drs</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chklstun" runat="server">

                  <asp:ListItem Value="1" Text="Listed + Unlisted Drs Seen"></asp:ListItem>
                    <asp:ListItem Value="2" Text="LstUnlst Call Average"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Repeated Calls Met"></asp:ListItem>
                    <asp:ListItem Value="4" Text="Repeated Coverage(%)"></asp:ListItem>
                
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
</div>

        <div class="column">
            <table class="table">
         <tr>
        <th>Join Work Info</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkJoint" runat="server">

                  <asp:ListItem Value="1" Text="Joint Work Days <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Joint Calls Met <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Joint Calls seen <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="4" Text="Joint Call Avg"></asp:ListItem>
                  
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
    
        <div class="column">
            <table class="table">
         <tr>
        <th>Category Coverage</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkCat" runat="server">

                  
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
        
                 
          
        </div>
       <div class="row" >
              <div class="column">
            <table class="table">
         <tr>
        <th>Drs Visit</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkvisit" runat="server">
                   <asp:ListItem Value="1" Text="1 Visit Drs <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="2 Visit Drs <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="3 Visit Drs <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="4" Text="More than 3 Visit Drs <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
            <asp:ListItem Value="5" Text="I Visit Coverage(%)"></asp:ListItem>
                    <asp:ListItem Value="6" Text="II Visit Coverage(%)"></asp:ListItem>
                    <asp:ListItem Value="7" Text="III Visit Coverage(%)"></asp:ListItem>
                   <asp:ListItem Value="8" Text="More than III Visit Coverage(%)"></asp:ListItem>
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
           <%-- <div class="column">
            <table>
         <tr>
        <th>Drs Visit Coverage(%)</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkvcov" runat="server">

                        
        
                  
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>--%>
                  <div class="column">
            <table class="table">
         <tr>
        <th>Doctor Category Info</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkcatin" runat="server">

                  
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>

               
     <div class="column">
            <table class="table">
         <tr>
        <th>Doctor Category Visit Info </th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkcatvisit" runat="server">

                  
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
             
             
  <%--  <div class="row" >--%>
     <div class="column">
            <table class="table">
         <tr>
        <th>Doctor Category Call Adherance </th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkadh" runat="server">

                  
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
               </div>
    <div class="row" >
         <div class="column">
            <table class="table">
         <tr>
        <th>Call Type</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="ChkCall" runat="server" RepeatColumns="2">
                      <asp:ListItem Value="1" Text="HQ Days <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="HQ List <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="HQ Met <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="4" Text="HQ Seen <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="5" Text="HQ Coverage(%)"></asp:ListItem>
                     <asp:ListItem Value="6" Text="EX Days <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="7" Text="EX List <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="8" Text="EX Met <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="9" Text="EX Seen <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="10" Text="EX Coverage(%)"></asp:ListItem>
                   <asp:ListItem Value="11" Text="OS Days <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                   <asp:ListItem Value="12" Text="OS List <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="13" Text="OS Met <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="14" Text="OS Seen <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="15" Text="OS Coverage(%)"></asp:ListItem>
                     <asp:ListItem Value="16" Text="Morning Calls"></asp:ListItem>
                     <asp:ListItem Value="17" Text="Evening Calls"></asp:ListItem>
                     <asp:ListItem Value="18" Text="Both Calls"></asp:ListItem>
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
         <div class="column">
            <table class="table">
         <tr>
        <th>Class wise</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="chkCls" runat="server">

                  
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
         
         <div class="column">
            <table class="table">
         <tr>
        <th>Speciality Analysis
   <asp:ListBox ID="lstSpecA" runat="server" SelectionMode="Multiple" Width="150px"
                            ></asp:ListBox>
          

        </th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="ChkSpecA" runat="server" >
                    
                  <asp:ListItem Value="1" Text="List <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Met <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Seen <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                       <asp:ListItem Value="4" Text="Missed"></asp:ListItem>
                    <asp:ListItem Value="5" Text="Coverage(%)"></asp:ListItem>
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
          <div class="column">
            <table class="table">
         <tr>
        <th>Campaign Info
        <asp:ListBox ID="lstcamp" runat="server" SelectionMode="Multiple" Width="150px"
                            ></asp:ListBox></th>
      </tr>
      <tr>
          <td>
                <asp:CheckBoxList ID="Chkcamp" runat="server" >

                      <asp:ListItem Value="1" Text="List <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Met <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Seen <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                  <asp:ListItem Value="4" Text="Missed"></asp:ListItem>
                       <asp:ListItem Value="5" Text="Coverage(%)"></asp:ListItem>
              </asp:CheckBoxList>
                

          </td>
          </tr>
        </table>
            </div>
       
         </div>
    <div class="row" >
       
        <div class="column">
            <table class="table">
         <tr>
        <th>Product Exposure
   <asp:ListBox ID="lstExp" runat="server" SelectionMode="Multiple" Width="150px"
                            ></asp:ListBox>
        </th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="ChkExposure" runat="server">
                    
                  <asp:ListItem Value="1" Text="No. of Detailing Drs <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="No. of Rx Drs"></asp:ListItem>
             
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
          <div class="column">
            <table class="table">
         <tr>
        <th>Brand Exposure</th>
       
      </tr>
      <tr>
          <td>
            <span id="dd" style="font-size:16px;font-weight:bold;color:blue">   Promoted DRs <img src='../../Images/12_eye.png'  width='20px'/>  </span>
             
             <asp:ListBox ID="lstBrand" runat="server" SelectionMode="Multiple" Width="150px"
                            ></asp:ListBox>

          </td>
          </tr>
        </table>
            </div>
           <div class="column">
            <table class="table">
         <tr>
        <th>Core Drs Info</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="ChkCore" runat="server">

                  
                  <asp:ListItem Value="1" Text="Core drs Tagged by Manager"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Met"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Seen"></asp:ListItem>
                       <asp:ListItem Value="4" Text="Missed"></asp:ListItem>
                   <asp:ListItem Value="5" Text="Coverage(%)"></asp:ListItem>
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
          <div class="column">
            <table class="table">
         <tr>
        <th>Call Feedback </th>
       
      </tr>
      <tr>
          <td>
                <span id="d" style="font-size:16px;font-weight:bold;color:blue">   Seen  </span>
              <asp:ListBox ID="lstFeed" runat="server" SelectionMode="Multiple" Width="150px"
                            ></asp:ListBox>

          </td>
          </tr>
        </table>
            </div>
        </div>

    <div class="row" >
       

          <div class="column">
            <table class="table">
         <tr>
        <th>Sample/Input Info</th>
       
      </tr>
      <tr>
          <td>
             
 <asp:CheckBoxList ID="chkSample" runat="server">

                  <asp:ListItem Value="1" Text="Sample Given DRs <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Sample Given Products <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Sample Given Qty <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="4" Text="Input Given DRs <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="5" Text="Input Given Products <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="6" Text="Input Given Qty <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                  
              </asp:CheckBoxList>
                  
           

          </td>
          </tr>
        </table>
            </div>
          <div class="column">
            <table class="table">
         <tr>
        <th>Tour Plan Info</th>
       
      </tr>
      <tr>
          <td>
             
 <asp:CheckBoxList ID="chktp" runat="server">

                  <asp:ListItem Value="1" Text="No.of HQ Planned <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="No.of EX Planned <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="No.of OS Planned <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="4" Text="Actual HQ Worked"></asp:ListItem>
                    <asp:ListItem Value="5" Text="Actual EX Worked"></asp:ListItem>
                    <asp:ListItem Value="6" Text="Actual OS Worked"></asp:ListItem>
                  <asp:ListItem Value="7" Text="No.of TP Deviation Days"></asp:ListItem>
              </asp:CheckBoxList>
                  
           

          </td>
          </tr>
        </table>
            </div>
          <div class="column">
            <table class="table">
         <tr>
        <th>Expense Info</th>
       
      </tr>
      <tr>
          <td>
             
 <asp:CheckBoxList ID="chkexp" runat="server">

                  <asp:ListItem Value="1" Text="HQ Amount (in Rs.)"></asp:ListItem>
                    <asp:ListItem Value="2" Text="EX Amount (in Rs.)"></asp:ListItem>
                    <asp:ListItem Value="3" Text="OS Amount (in Rs.)"></asp:ListItem>
                    <asp:ListItem Value="4" Text="EX Fare (in kms)"></asp:ListItem>
                    <asp:ListItem Value="5" Text="OS Fare (in kms)"></asp:ListItem>
                    <asp:ListItem Value="6" Text="Fixed Expenses"></asp:ListItem>
                  <asp:ListItem Value="7" Text="Miscellaneous"></asp:ListItem>
       <asp:ListItem Value="8" Text="Total Amount"></asp:ListItem>
              </asp:CheckBoxList>
                  
           

          </td>
          </tr>
        </table>
            </div>
           <div class="column">
            <table class="table">
         <tr>
        <th>Leave Info</th>
     
      </tr>
      <tr>
          <td>
            
                     <asp:CheckBoxList ID="ChkLeave" runat="server">
</asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
        </div>
     <div class="row" >
         <div class="column">
            <table class="table">
         <tr>
        <th>Target Info</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="ChkTarget" runat="server">

                  
                  <asp:ListItem Value="1" Text="Target"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Primary Sale"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Secondary Sale"></asp:ListItem>
                    <asp:ListItem Value="4" Text="Achievement"></asp:ListItem>
                    <asp:ListItem Value="5" Text="Growth"></asp:ListItem>

              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
          <div class="column">
            <table class="table">
         <tr>
        <th>Missed Date Info</th>
     
      </tr>
      <tr>
          <td>
                <asp:CheckBoxList ID="chkmiss" runat="server">
              <asp:ListItem Value="1" Text="Missed Posted Days <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Missed Release Days <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Missed Completed Days <img src='../../Images/12_eye.png'  width='20px'/>"></asp:ListItem>
                
</asp:CheckBoxList>
          </td>
          </tr>
        </table>
            </div>
          <div class="column">
            <table class="table">
         <tr>
        <th>RCPA</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="ChkRCPA" runat="server">

                  
                  <asp:ListItem Value="1" Text="RCPA Drs Count"></asp:ListItem>
                    <asp:ListItem Value="2" Text="Total Potential (in Rs.)"></asp:ListItem>
                    <asp:ListItem Value="3" Text="Yield (in Rs.)"></asp:ListItem>
                   
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
             <div class="column">
            <table class="table">
         <tr>
        <th>Online Quiz</th>
       
      </tr>
      <tr>
          <td>
              <asp:CheckBoxList ID="ChkQuiz" runat="server">

                  
                  <asp:ListItem Value="1" Text="No. of Quiz Raised"></asp:ListItem>
                    <asp:ListItem Value="2" Text="No. of Quiz Attended"></asp:ListItem>
                    <asp:ListItem Value="3" Text="No. of Total Questions"></asp:ListItem>
                       <asp:ListItem Value="4" Text="Marks Obtained"></asp:ListItem>
                  <asp:ListItem Value="5" Text="Percentage"></asp:ListItem>
              </asp:CheckBoxList>

          </td>
          </tr>
        </table>
            </div>
              </div>
            <br />
             <asp:Button ID="btnSave" runat="server" CssClass="savebtn" Text="Save" OnClick="btnSave_Click" /> 
            </center>
    </form>
</body>
</html>
