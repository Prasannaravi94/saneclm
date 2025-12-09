<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Activity_Screen_Creation.aspx.cs" Inherits="MasterFiles_Activity_Screen_Creation" %>

<%--<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>--%>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Activity - Add Parameter</title>
    <link type="text/css" rel="stylesheet" href="../css/style.css" />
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

        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }

        .none {
            display: none;
        }

        .visible {
            display: block;
        }
    </style>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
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
    <script type="text/javascript" src="../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            //   $('input:text:first').focus();
            $('input:text').bind("keydown", function (e) {
                var n = $("input:text").length;
                if (e.which == 13) { //Enter key
                    e.preventDefault(); //to skip default behavior of the enter key
                    var curIndex = $('input:text').index(this);

                    if ($('input:text')[curIndex].value == '') {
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
                var act = $('#<%=ddlact.ClientID%> :selected').text();
                if (act == "--Select Activity--") { alert("Select Activity."); $('#ddlact').focus(); return false; }
                if ($("#txtCap").val() == "") { alert("Enter Caption Name."); $('#txtCap').focus(); return false; }
            var order = $('#<%=ddlorder.ClientID%> :selected').text();
                if (order == "--Select--") { alert("Select Order By."); $('#ddlorder').focus(); return false; }
                if ($('#rdoman input:checked').length == 0)
                { alert('Select Mandatory'); return false; }

                  var actf = $('#<%=ddlaf.ClientID%> :selected').text();
                if (actf == "---Select---") { alert("Select Activity For."); $('#ddlaf').focus(); return false; }

                var con = $('#<%=ddlControl.ClientID%> :selected').text();
                var val = $('#<%=ddlControl.ClientID%> :selected').val();
                    var val2 = $('#<%=ddlControl.ClientID%> :selected').index();
               
                if (con == "--Select Control--") { alert("Select Control."); $('#ddlControl').focus(); return false; }
               
                if (val == "1" || val == "2" || val == "3") {

                    if ($("#txtMax").val() == "") { alert("Enter Max Length."); $('#txtMax').focus(); return false; }
                }
                else if (val == "8" || val == "9") {
                    var tab = $('#<%=ddltable.ClientID%> :selected').text();
                    if (tab == "--Select Master--") { alert("Select Master."); $('#ddltable').focus(); return false; }
                }

            });
        });
    </script>
    <script type="text/javascript">
        function showDrop(select) {
            if (select.value == 0) {
                document.getElementById('lblMax').style.display = "none";
                document.getElementById('txtMax').style.display = "none";
                document.getElementById('chkCal').style.display = "none";
                document.getElementById('chktime').style.display = "none";
                document.getElementById('lblsingle').style.display = "none";
                document.getElementById('ddltable').style.display = "none";
                document.getElementById('lbldoll').style.display = "none";
               // document.getElementById('chkdoll').style.display = "none";
                document.getElementById('ddldoll').style.display = "none";
                document.getElementById('lbltab').style.display = "none";
                document.getElementById('ddltab').style.display = "none";
                document.getElementById('lblrow').style.display = "none";
                document.getElementById('txtrow').style.display = "none";

            }
            else if (select.value == 1 || select.value == 2 || select.value == 3) {
                document.getElementById('lblMax').style.display = "block";
                document.getElementById('txtMax').style.display = "block";
                document.getElementById('chkCal').style.display = "none";
                document.getElementById('chktime').style.display = "none";
                document.getElementById('lblsingle').style.display = "none";
                document.getElementById('ddltable').style.display = "none";
                document.getElementById('lbldoll').style.display = "none";
               // document.getElementById('chkdoll').style.display = "none";
                document.getElementById('ddldoll').style.display = "none";
                document.getElementById('lbltab').style.display = "none";
                document.getElementById('ddltab').style.display = "none";
                document.getElementById('lblrow').style.display = "none";
                document.getElementById('txtrow').style.display = "none";
            }

            else if (select.value == 4 || select.value == 5) {
                document.getElementById('lblMax').style.display = "none";
                document.getElementById('txtMax').style.display = "none";
                document.getElementById('chkCal').style.display = "block";
                document.getElementById('chktime').style.display = "none";
                document.getElementById('lblsingle').style.display = "none";
                document.getElementById('ddltable').style.display = "none";
                document.getElementById('lbldoll').style.display = "none";
              //  document.getElementById('chkdoll').style.display = "none";
                document.getElementById('ddldoll').style.display = "none";
                document.getElementById('lbltab').style.display = "none";
                document.getElementById('ddltab').style.display = "none";
                document.getElementById('lblrow').style.display = "none";
                document.getElementById('txtrow').style.display = "none";

            }
            else if (select.value == 6 || select.value == 7) {
                document.getElementById('lblMax').style.display = "none";
                document.getElementById('txtMax').style.display = "none";
                document.getElementById('chkCal').style.display = "none";
                document.getElementById('chktime').style.display = "block";
                document.getElementById('lblsingle').style.display = "none";
                document.getElementById('ddltable').style.display = "none";
                document.getElementById('lbldoll').style.display = "none";
               // document.getElementById('chkdoll').style.display = "none";
                document.getElementById('ddldoll').style.display = "none";
                document.getElementById('lblrow').style.display = "none";
                document.getElementById('txtrow').style.display = "none";

            }
            else if (select.value == 8 || select.value == 9) {
                document.getElementById('lblMax').style.display = "none";
                document.getElementById('txtMax').style.display = "none";
                document.getElementById('chkCal').style.display = "none";
                document.getElementById('chktime').style.display = "none";
                document.getElementById('lblsingle').style.display = "block";
                document.getElementById('ddltable').style.display = "block";
                document.getElementById('lbldoll').style.display = "none";
              //  document.getElementById('chkdoll').style.display = "none";
                document.getElementById('ddldoll').style.display = "none";
                document.getElementById('lbltab').style.display = "none";
                document.getElementById('ddltab').style.display = "none";
                document.getElementById('lblrow').style.display = "none";
                document.getElementById('txtrow').style.display = "none";

            }
            else if (select.value == 10) {
                document.getElementById('lblMax').style.display = "none";
                document.getElementById('txtMax').style.display = "none";
                document.getElementById('chkCal').style.display = "none";
                document.getElementById('chktime').style.display = "none";
                document.getElementById('lblsingle').style.display = "none";
                document.getElementById('ddltable').style.display = "none";
                document.getElementById('lbldoll').style.display = "none";
               // document.getElementById('chkdoll').style.display = "none";
                document.getElementById('ddldoll').style.display = "none";
                document.getElementById('lbltab').style.display = "none";
                document.getElementById('ddltab').style.display = "none";
                document.getElementById('lblrow').style.display = "none";
                document.getElementById('txtrow').style.display = "none";

            }
            else if (select.value == 11) {
                document.getElementById('lblMax').style.display = "none";
                document.getElementById('txtMax').style.display = "none";
                document.getElementById('chkCal').style.display = "none";
                document.getElementById('chktime').style.display = "none";
                document.getElementById('lblsingle').style.display = "none";
                document.getElementById('ddltable').style.display = "none";
                document.getElementById('lbldoll').style.display = "block";
              //  document.getElementById('chkdoll').style.display = "block";
                document.getElementById('ddldoll').style.display = "block";
                document.getElementById('lbltab').style.display = "none";
                document.getElementById('ddltab').style.display = "none";
                document.getElementById('lblrow').style.display = "none";
                document.getElementById('txtrow').style.display = "none";

            }
            else if (select.value == 12 || select.value == 13) {
                document.getElementById('lblMax').style.display = "none";
                document.getElementById('txtMax').style.display = "none";
                document.getElementById('chkCal').style.display = "none";
                document.getElementById('chktime').style.display = "none";
                document.getElementById('lblsingle').style.display = "none";
                document.getElementById('ddltable').style.display = "none";
                document.getElementById('lbldoll').style.display = "none";
                //  document.getElementById('chkdoll').style.display = "block";
                document.getElementById('ddldoll').style.display = "none";
                document.getElementById('lbltab').style.display = "block";
                document.getElementById('ddltab').style.display = "block";
                document.getElementById('lblrow').style.display = "none";
                document.getElementById('txtrow').style.display = "none";

            }
            else if (select.value == 14) {
                document.getElementById('lblMax').style.display = "none";
                document.getElementById('txtMax').style.display = "none";
                document.getElementById('chkCal').style.display = "none";
                document.getElementById('chktime').style.display = "none";
                document.getElementById('lblsingle').style.display = "none";
                document.getElementById('ddltable').style.display = "none";
                document.getElementById('lbldoll').style.display = "none";
                //  document.getElementById('chkdoll').style.display = "block";
                document.getElementById('ddldoll').style.display = "none";
                document.getElementById('lbltab').style.display = "none";
                document.getElementById('ddltab').style.display = "none";
                document.getElementById('lblrow').style.display = "block";
                document.getElementById('txtrow').style.display = "block";

            }
                  
        }
    </script>
    <link href="//netdna.bootstrapcdn.com/bootstrap/3.2.0/css/bootstrap.min.css" rel="stylesheet"/>
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <%--<ucl:Menu ID="menu1" runat="server" />--%>
            <br />
              <asp:Panel ID="pnl" runat="server">
            <table width="80%">
                <tr>
                       <td style="width: 12%" />
                    <td>
                        <asp:Button ID="BtnCreate" runat="server" CssClass="BUTTON"  Text="Create - Activity" Width="120px"
                            Height="25px" OnClick="BtnCreate_Click"  />&nbsp;
                        <asp:Button ID="btnscreen" runat="server" CssClass="BUTTON" BackColor="LightGreen" Text="Activity - Add Parameter" Width="180px"
                            Height="25px"  />&nbsp;
                          <asp:Button ID="btnCustomized" runat="server" CssClass="BUTTON"  Text="Customized Master" Width="120px" OnClick="btnCustomized_Click" 
                            Height="25px"  />&nbsp;
                     
                    </td>
                     <td style="width: 38%" />
                    <td>
                          <asp:Button ID="btnBack" runat="server" CssClass="BUTTON"  Text="Back" Width="80px" OnClick="btnBack_Click" 
                            Height="25px"  />&nbsp;
                    </td>
                    <td>
                    </td>
                </tr>
            </table>
        </asp:Panel>
            <br />
            <center>
       
        <table >
            <tbody>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblAct" runat="server" Text="Activity Name" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                          <div class="row-fluid">
                      <asp:DropDownList ID="ddlact" data-live-search="true" 
                             class="selectpicker" runat="server" onblur="this.style.backgroundColor='White'" AutoPostBack="true"
                            onfocus="this.style.backgroundColor='#E0EE9D'" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;height:28px" TabIndex="2" OnSelectedIndexChanged="ddlact_SelectedIndexChanged">
                          
                                                </asp:DropDownList>
                              </div>
                    </td>                    
                </tr>
                 <tr>
                    <td align="left" class="stylespc">
                        </td>
                     </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblName" runat="server" Text="Caption Name" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtCap" runat="server" Width="250" SkinID="MandTxtBox" MaxLength="150"></asp:TextBox>
                        &nbsp;&nbsp;

                        <asp:DropDownList ID="ddlorder" runat="server" onblur="this.style.backgroundColor='White'" 
                            onfocus="this.style.backgroundColor='#E0EE9D'" SkinID="ddlRequired" TabIndex="2">
                           
                          
                        </asp:DropDownList>
                    </td>
                    
                </tr>
                 <tr>
                         <td>
                          <asp:Label ID="lblman" runat="server" Text="Mandatory"
                           SkinID="lblMand" ></asp:Label>
                         </td>
                         <td align="left" class="stylespc">

                           <asp:RadioButtonList ID="rdoman" runat="server"  RepeatDirection="Horizontal"
                                    Font-Bold="true" >
                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                    <asp:ListItem Value="0">No</asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                        </tr>

                 <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblCon" runat="server" SkinID="lblMand" >Parameter Type</asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                      <%-- <asp:DropDownList ID="ddlControl" runat="server" onblur="this.style.backgroundColor='White'"
                            onfocus="this.style.backgroundColor='#E0EE9D'" SkinID="ddlRequired" TabIndex="2" >                           
                         
                        </asp:DropDownList>--%>
                         <select id="ddlControl" runat="server" onblur="this.style.backgroundColor='White'"
                            onfocus="this.style.backgroundColor='#E0EE9D'" name="form_select" tabindex="2" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;height:28px" onchange="showDrop(this)">
                                    
                                </select>
                    </td>
             </tr>
                <tr>
                     <td align="left" class="stylespc" >
                        <asp:Label ID="lblMax" runat="server" SkinID="lblMand" CssClass="none" >Max Length</asp:Label>
                    
                              <asp:Label ID="lblrow" runat="server" SkinID="lblMand" CssClass="none" >No of Rows</asp:Label>
                   
                      
                               <asp:Label ID="lblsingle" runat="server" SkinID="lblMand" CssClass="none" >Select Master</asp:Label>
                              <asp:Label ID="lbldoll" runat="server" SkinID="lblMand" CssClass="none" >Currency</asp:Label>
                          <asp:Label ID="lbltab" runat="server" SkinID="lblMand" CssClass="none" >Select Table</asp:Label>
                             </td>
                              <td align="left" class="stylespc" >
                          <asp:TextBox ID="txtMax" runat="server" Width="50" CssClass="none" SkinID="MandTxtBox" MaxLength="6"></asp:TextBox>
                      <asp:TextBox ID="txtrow" runat="server" Width="50" CssClass="none" SkinID="MandTxtBox" MaxLength="6"></asp:TextBox>
                     
                       <asp:Label runat="server" ID="chkCal" CssClass="none" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;">
                             
                                <input type="checkbox" id="chk"  checked="checked" />Calender</asp:Label>
                      
                              <asp:Label runat="server" ID="chktime" CssClass="none" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;">
                    
                                <input type="checkbox" id="chk2"  checked="checked" />H:M</asp:Label>
                      
                           
                  
                         
                        
                       <select id="ddltable" runat="server" onblur="this.style.backgroundColor='White'"
                            onfocus="this.style.backgroundColor='#E0EE9D'" name="form_select"  tabindex="2" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;height:28px;display:none">
                                    <option value="0">--Select Master--</option>
                                    <option value="1">Product Brand</option>
                                    <option value="2">Product</option>
                           <option value="3">Customer</option>
                           <option value="4">Chemist</option>
                           <option value="5">Stockist/Distributor</option>
                           <option value="6">Input</option>
                           <option value="7">Sub Division</option>
                           <option value="8">Campaign</option>
                           <option value="9">Unlisted Doctor</option>
                           <option value="10">Salesforce</option>      
                             </select>
                      <div>
                           
                         <%--<asp:Label runat="server" ID="chkdoll" CssClass="none" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;">
                    
                          <input type="checkbox" id="chkd"  checked="checked" /></asp:Label>--%>
                    
                      <select id="ddldoll" runat="server" onblur="this.style.backgroundColor='White'"
                            onfocus="this.style.backgroundColor='#E0EE9D'" name="form_select" tabindex="2" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;height:28px;display:none">
                                   
                                    <option value="1">Rs</option>
                                    <option value="2">Dollar</option>
                           <option value="3">Euro</option>
                           <option value="4">Yen</option>
                           
                         </select>
                            <select id="ddltab" runat="server" onblur="this.style.backgroundColor='White'"
                            onfocus="this.style.backgroundColor='#E0EE9D'" name="form_select" tabindex="2" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;height:28px;display:none" >
                                    
                                </select>
                      </div>
                           
                       
                    </td>
                </tr>
                <tr>
                          <td align="left" class="stylespc" >
                                 <asp:Label ID="lblfor" runat="server" CssClass="none" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;" >For</asp:Label>
                              </td>
                     <td align="left" class="stylespc" >
                          <select id="ddlfor" runat="server" onblur="this.style.backgroundColor='White'"
                            onfocus="this.style.backgroundColor='#E0EE9D'" name="form_select" tabindex="2" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;height:28px;display:none">
                                   
                                    <option value="N">Normal</option>
                                    <option value="M">Manager</option>
                              </select>
                              </td>
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="Label1" runat="server" Text="Table Group" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                      
                        <asp:DropDownList ID="ddlGroup" runat="server" onblur="this.style.backgroundColor='White'" 
                            onfocus="this.style.backgroundColor='#E0EE9D'" SkinID="ddlRequired" TabIndex="2">
                           
                          
                        </asp:DropDownList>
                    </td>
                    
                </tr>
                
                <tr>
                    <td align="left" class="stylespc">
                         <asp:Label ID="lblaf" runat="server" Text="Activity For" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:DropDownList ID ="ddlaf" runat="server" onblur="this.style.backgroundColor='White'" 
                            onfocus="this.style.backgroundColor='#E0EE9D'" SkinID="ddlRequired" TabIndex="2">
                          <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
                            <asp:ListItem Value="1">DCR</asp:ListItem>
                            <asp:ListItem Value="2">TP</asp:ListItem>
                            <asp:ListItem Value="3">TP/DCR</asp:ListItem>
                        </asp:DropDownList>
                    </td>

                </tr>
              </tbody>
       </table>
                 <asp:HiddenField ID="hidCreateID" runat="server" />
       
                <br />
                <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="BUTTON" Width="50px" Height="30px" OnClick="btnSubmit_Click" />
                 &nbsp;&nbsp;
       <asp:Button ID="btnReset" runat="server" Text="Reset"   BackColor="LightBlue" Width="60px" Height="30px" 
                OnClientClick="return clearall()" OnClick="btnReset_Click" />
                <br />
        <br />
                <h2 id="head" style="font-size:large;font-weight:bold;color:blueviolet" runat="server"></h2>
                 <br />
        <asp:GridView ID="grdActivity" runat="server" Width="85%" HorizontalAlign="Center" GridLines="None" 
             AutoGenerateColumns="false" CssClass="mGridImg" AlternatingRowStyle-CssClass="alt" EmptyDataText="No Records Found" 
            OnRowCommand="grdActivity_RowCommand" OnRowDataBound ="grdActivity_RowDataBound"
              onrowupdating="grdActivity_RowUpdating" onrowediting="grdActivity_RowEditing" onrowcancelingedit="grdActivity_RowCancelingEdit"
            >
            <HeaderStyle Font-Bold="False" />
            <SelectedRowStyle BackColor="BurlyWood" />
            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
            <Columns>
               
                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="20" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Create_Id" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblCreate" runat="server" Text='<%#Eval("Creation_Id")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                  <asp:TemplateField HeaderText="Caption" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblCap" runat="server" Text='<%# Bind("Field_Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Activity Name" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblAct_Name" runat="server" Text='<%# Bind("Activity_Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                   <asp:TemplateField HeaderText="Control" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="60" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblMode" runat="server" Text='<%# Bind("Control_Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                   <asp:TemplateField HeaderText="Mandatory" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="15" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblMan" runat="server" Text='<%# Bind("Mandatory") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="For" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15" HeaderStyle-HorizontalAlign="Center">
                    <ItemTemplate>
                        <asp:Label ID="lblfor" runat="server" Text='<%# Bind("For_act") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                   <asp:TemplateField HeaderText="Active" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="40" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblact" runat="server" Text='<%# Bind("Active_Flag") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
              
                 <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20" HeaderStyle-HorizontalAlign="Center">
                    <ControlStyle ForeColor="DarkBlue" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="True">
                    </ControlStyle>
                    <ItemStyle ForeColor="DarkBlue" Font-Bold="False"></ItemStyle>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandArgument='<%# Eval("Creation_Id") %>'
                            CommandName="Edit">Edit
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                  <asp:TemplateField HeaderText="Deactivate" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15" HeaderStyle-HorizontalAlign="Center">
                    <ControlStyle ForeColor="DarkBlue" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="True">
                    </ControlStyle>
                    <ItemStyle ForeColor="DarkBlue" Font-Bold="False"></ItemStyle>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDeactivate" runat="server" CommandArgument='<%# Eval("Creation_Id")  + ";" +Eval("Active_Flag")%>'
                            CommandName="Deactivate">Deactivate
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="Existing Order" ItemStyle-Width="6%" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                   <asp:Label ID="lblexist" runat="server" Text='<%# Bind("Order_by") %>'></asp:Label>
                                    </ItemTemplate>
                                </asp:TemplateField>
                 <asp:TemplateField HeaderText="New Order" ItemStyle-Width="6%" ItemStyle-HorizontalAlign="Center" HeaderStyle-HorizontalAlign="Center">
                                    <ItemTemplate>
                                        <asp:TextBox ID="txtSlNo" runat="server" onkeypress="CheckNumeric(event);"  MaxLength="3" Width="60%" SkinID="MandTxtBox"></asp:TextBox>
                                    </ItemTemplate>
                                </asp:TemplateField>
            </Columns>
                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
        </asp:GridView>
                <br />
            
            <asp:Button ID="btnGen" runat="server" Width="110px" Height="25px" Text="Generate - Sl No" CssClass="BUTTON" Visible="false"
                onclick="btnGen_Click" />
        
            <asp:Button ID="btnClear" runat="server" Width="60px" Height="25px" Text="Clear" CssClass="BUTTON" Visible="false"
                onclick="btnClear_Click" />
       
          </center>
        </div>
            <script src="https://ajax.googleapis.com/ajax/libs/jquery/1.11.2/jquery.min.js"></script>
  <script src="https://maxcdn.bootstrapcdn.com/bootstrap/3.3.2/js/bootstrap.min.js"></script>
  <script src="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/js/bootstrap-select.min.js"></script>

    </form>
</body>
</html>
