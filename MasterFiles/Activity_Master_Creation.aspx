<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Activity_Master_Creation.aspx.cs" Inherits="MasterFiles_Activity_Master_Creation" %>

<%--<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>--%>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Create - Activity</title>
      <link type="text/css" rel="stylesheet" href="../css/style.css" />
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
          td.stylespc
        {
            padding-bottom:5px;
            padding-right :5px;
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
                if ($("#txtActSName").val() == "") { alert("Enter Short Name."); $('#txtActSName').focus(); return false; }
                if ($("#txtActName").val() == "") { alert("Enter Activity Name."); $('#txtActName').focus(); return false; }
            });
        });
    </script>
     <script language="javascript" type="text/javascript">
        function popUp(act_id,act_name) {
            strOpen = "Activity_Preview.aspx?Act_Id=" + act_id + "&Act_Name=" + act_name
            window.open(strOpen, 'popWindow', 'toolbar=0,scrollbars=1,location=0,statusbar=1,menubar=0,resizable=1,width=400,height=600,left = 0,top = 0');
        }
    </script>
    <script type = "text/javascript">
            function UncheckOthers(objchkbox) {
                //Get the parent control of checkbox which is the checkbox list
                var objchkList = objchkbox.parentNode.parentNode.parentNode;
                //Get the checkbox controls in checkboxlist
                var chkboxControls = objchkList.getElementsByTagName("input");
                //Loop through each check box controls
                for (var i = 0; i < chkboxControls.length; i++) {
                    //Check the current checkbox is not the one user selected
                    if (chkboxControls[i] != objchkbox && objchkbox.checked) {
                        //Uncheck all other checkboxes
                        chkboxControls[i].checked = false;
                    }
                }
            }
</script>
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
                        <asp:Button ID="BtnCreate" runat="server" CssClass="BUTTON" BackColor="LightGreen" Text="Create - Activity" Width="120px"
                            Height="25px"  />&nbsp;
                        <asp:Button ID="btnscreen" runat="server" CssClass="BUTTON" Text="Activity - Add Parameter" Width="180px"
                            Height="25px" OnClick="btnscreen_Click"  />&nbsp;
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
        <center>
        <br />
        <table >
            <tbody>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblAct" runat="server" Text="Create Activity Short Name &nbsp;" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtActSName" runat="server" Width="100" SkinID="MandTxtBox" MaxLength="6"></asp:TextBox>
                    </td>                    
                </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblName" runat="server" Text="Create Activity Name &nbsp;" SkinID="lblMand"></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtActName" runat="server" Width="250" SkinID="MandTxtBox" MaxLength="50"></asp:TextBox>
                    </td>
                    
                </tr>
                 <tr>
                     <td align="left" class="stylespc">
                        <asp:Label ID="lblType" runat="server" SkinID="lblMand" >Mode</asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:DropDownList ID="ddlDesType" runat="server" onblur="this.style.backgroundColor='White'"
                            onfocus="this.style.backgroundColor='#E0EE9D'" SkinID="ddlRequired" TabIndex="2">
                           
                            <asp:ListItem Text="MR" Value="1"></asp:ListItem>
                            <asp:ListItem Text="MGR" Value="2"></asp:ListItem>
                              <asp:ListItem Text="MR & MGR" Value="3"></asp:ListItem>
                        </asp:DropDownList>
                    </td>
                </tr>
                 <tr>
                     <td align="left" class="stylespc">
                    <asp:Label ID="lblfor" runat="server">For</asp:Label>
                </td>
                <td align="left" class="stylespc" >
                   
                      <asp:ListBox ID="lstfor" runat="server"  SelectionMode="Multiple" CssClass="ddl" Width="250px" 
                            >
                            <asp:ListItem Value="0" Text="Common Activity"></asp:ListItem>
                          <asp:ListItem Value="1" Text="Doctors"></asp:ListItem>
                          <asp:ListItem Value="2" Text="Chemists"></asp:ListItem>
                          <asp:ListItem Value="3" Text="Stockists"></asp:ListItem>
                          <asp:ListItem Value="4" Text="Unlisted Doctors"></asp:ListItem>
                          <asp:ListItem Value="5" Text="Hospitals"></asp:ListItem>
                           <asp:ListItem Value="6" Text="CIP"></asp:ListItem>
                      </asp:ListBox>
                </td>
                   
                       
                </tr>
            
                <tr>
                        <td align="left" class="stylespc">
                    <asp:Label ID="Label1" Visible="false" runat="server">Type</asp:Label></td>
                    <td align="left" class="stylespc">
                           
                           <asp:CheckBoxList ID="rdoact" Visible="false" runat="server"  RepeatDirection="Horizontal" AutoPostBack="true"
                                    Font-Bold="true" OnSelectedIndexChanged="rdoact_SelectedIndexChanged" >
                                    <asp:ListItem Value="O" onclick="UncheckOthers(this);"> Other Activity </asp:ListItem>
                                    <asp:ListItem Value="M" onclick="UncheckOthers(this);"> Multiple Activity </asp:ListItem>
                                </asp:CheckBoxList>
                           </td>

                </tr>
                    <asp:Panel ID="pnlact" runat="server" Visible="false">
                 <tr>

                   <td>
                          <asp:Label ID="lblavail" runat="server" Text="Available" 
                           SkinID="lblMand" ></asp:Label>
                         </td>
                         <td align="left" class="stylespc">

                           <asp:RadioButtonList ID="rdoavail" runat="server"  RepeatDirection="Horizontal" 
                                    Font-Bold="true" >
                                    <asp:ListItem Value="1"> Yes </asp:ListItem>
                                    <asp:ListItem Value="0"> No </asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                     </tr>
                <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lblract" runat="server" Text="Related Activity" SkinID="lblMand"  ></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                          <div class="row-fluid">
                      <asp:DropDownList ID="ddlact" data-live-search="true"   
                             class="selectpicker" runat="server" onblur="this.style.backgroundColor='White'" 
                            onfocus="this.style.backgroundColor='#E0EE9D'" style="FONT-SIZE: 8pt;COLOR: black;FONT-FAMILY: Verdana;height:28px" TabIndex="2" >
                          
                                                </asp:DropDownList>
                              </div>
                    </td>         
                </tr>
                 <tr>
                    <td align="left" class="stylespc">
                        <asp:Label ID="lbloth" runat="server" Text="Other Activity &nbsp;" SkinID="lblMand" ></asp:Label>
                    </td>
                    <td align="left" class="stylespc">
                        <asp:TextBox ID="txtOther" runat="server" Width="100" SkinID="MandTxtBox" MaxLength="30"></asp:TextBox>
                    </td>                    
                </tr>
                 <tr>

                   <td>
                          <asp:Label ID="lblapp" runat="server" Text="Approval System Needed" 
                           SkinID="lblMand" ></asp:Label>
                         </td>
                         <td align="left" class="stylespc">

                           <asp:RadioButtonList ID="rdoapp" runat="server"  RepeatDirection="Horizontal" 
                                    Font-Bold="true" >
                                    <asp:ListItem Value="1"> Yes </asp:ListItem>
                                    <asp:ListItem Value="0"> No </asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                     </tr>
                <tr>

                   <td>
                          <asp:Label ID="lblby" runat="server" Text="Approval By" 
                           SkinID="lblMand" ></asp:Label>
                         </td>
                         <td align="left" class="stylespc">

                           <asp:RadioButtonList ID="rdoappby" runat="server"  RepeatDirection="Horizontal"
                                    Font-Bold="true" >
                                    <asp:ListItem Value="0"> Line Manager </asp:ListItem>
                                    <asp:ListItem Value="1"> Admin </asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                     </tr>
                  <tr>

                   <td>
                          <asp:Label ID="lbltran" runat="server" Text="Transaction Involved" 
                           SkinID="lblMand" ></asp:Label>
                         </td>
                         <td align="left" class="stylespc">

                           <asp:RadioButtonList ID="rdoTrans" runat="server"  RepeatDirection="Horizontal" 
                                    Font-Bold="true" >
                                    <asp:ListItem Value="1"> Yes </asp:ListItem>
                                    <asp:ListItem Value="0"> No </asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                     </tr>
                  <tr>

                   <td>
                          <asp:Label ID="lbledi" runat="server" Text="Editable " 
                           SkinID="lblMand" ></asp:Label>
                         </td>
                         <td align="left" class="stylespc">

                           <asp:RadioButtonList ID="rdoEdit" runat="server"  RepeatDirection="Horizontal" 
                                    Font-Bold="true" >
                                    <asp:ListItem Value="1"> Yes </asp:ListItem>
                                    <asp:ListItem Value="0"> No </asp:ListItem>
                                </asp:RadioButtonList>
                                </td>
                     </
                      tr>
                <tr>
                      <td>
                    <asp:Label ID="lblord" runat="server" Text="Order By " Visible="false"
                           SkinID="lblMand" ></asp:Label>
                          </td>
                    <td>

                     <asp:DropDownList ID="ddlorder" runat="server" onblur="this.style.backgroundColor='White'"  Visible="false"
                            onfocus="this.style.backgroundColor='#E0EE9D'" SkinID="ddlRequired" TabIndex="2">
                           
                          
                        </asp:DropDownList>
                        </td>
                </tr>
                    </asp:Panel>
              </tbody>
       </table>
       <asp:HiddenField ID="hidActID" runat="server" />
       <br />
       <asp:Button ID="btnSubmit" runat="server" Text="Create" BackColor="LightBlue" Width="60px" Height="25px" 
               onclick="btnSubmit_Click" OnClientClick="return fncheck()" />
       &nbsp;&nbsp;
       <asp:Button ID="btnReset" runat="server" Text="Reset"   BackColor="LightBlue" Width="60px" Height="25px" 
                OnClientClick="return clearall()" OnClick="btnReset_Click" />
            <br />
       <br />
               <h2 id="head" style="font-size:large;font-weight:bold;color:blueviolet" runat="server">Activity List</h2>
       <br />

        <asp:GridView ID="grdActivity" runat="server" Width="80%" HorizontalAlign="Center" GridLines="None" 
             AutoGenerateColumns="false" CssClass="mGridImg" AlternatingRowStyle-CssClass="alt" EmptyDataText="No Records Found" 
            OnRowCommand="grdActivity_RowCommand"  OnRowDataBound ="grdActivity_RowDataBound"
              onrowupdating="grdActivity_RowUpdating" onrowediting="grdActivity_RowEditing" onrowcancelingedit="grdActivity_RowCancelingEdit"
            >
            <HeaderStyle Font-Bold="False" />
            <SelectedRowStyle BackColor="BurlyWood" />
            <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
            <Columns>
               
                <asp:TemplateField HeaderText="S.No" ItemStyle-Width="20">
                    <ItemTemplate>
                        <asp:Label ID="lblSNo" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Act_Id" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblAct_Id" runat="server" Text='<%#Eval("Activity_SlNo")%>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                  <asp:TemplateField HeaderText="Short Name" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="60">
                    <ItemTemplate>
                        <asp:Label ID="lblAct_ShortName" runat="server" Text='<%# Bind("Activity_SName") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Name" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="100">
                    <ItemTemplate>
                        <asp:Label ID="lblAct_Name" runat="server" Text='<%# Bind("Activity_Name") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>

                   <asp:TemplateField HeaderText="Mode" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="40" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblMode" runat="server" Text='<%# Bind("Activity_Mode") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                   <asp:TemplateField HeaderText="Type" ItemStyle-HorizontalAlign="center" ItemStyle-Width="40">
                    <ItemTemplate>
                        <asp:Label ID="lbltype" runat="server" Text='<%# Bind("type") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
               <asp:TemplateField HeaderText="Active" ItemStyle-HorizontalAlign="Left" ItemStyle-Width="40" Visible="false">
                    <ItemTemplate>
                        <asp:Label ID="lblact" runat="server" Text='<%# Bind("Active_Flag") %>'></asp:Label>
                    </ItemTemplate>
                </asp:TemplateField>
                 <asp:TemplateField HeaderText="Edit" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="20">
                    <ControlStyle ForeColor="DarkBlue" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="True">
                    </ControlStyle>
                    <ItemStyle ForeColor="DarkBlue" Font-Bold="False"></ItemStyle>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkEdit" runat="server" CommandArgument='<%# Eval("Activity_SlNo") %>'
                            CommandName="Edit">Edit
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Preview" ItemStyle-HorizontalAlign="Center" HeaderStyle-Width="120px">
                                    <ItemTemplate>
                                        <asp:LinkButton ID="lnkPrevie" runat="server" CausesValidation="False" Text='Preview'
                                         OnClientClick='<%# "return popUp(\"" + Eval("Activity_SlNo") + "\",\"" + Eval("Activity_Name")  + "\");" %>' >
                                        </asp:LinkButton>
                                    </ItemTemplate>
                                </asp:TemplateField>
                  <asp:TemplateField HeaderText="Deactivate" ItemStyle-HorizontalAlign="Center" ItemStyle-Width="15" HeaderStyle-HorizontalAlign="Center">
                    <ControlStyle ForeColor="DarkBlue" Font-Size="XX-Small" Font-Names="Verdana" Font-Bold="True">
                    </ControlStyle>
                    <ItemStyle ForeColor="DarkBlue" Font-Bold="False"></ItemStyle>
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkDeactivate" runat="server" CommandArgument='<%# Eval("Activity_SlNo")  + ";" +Eval("Active_Flag")%>'  
                            CommandName="Deactivate">Deactivate
                        </asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
                <EmptyDataRowStyle ForeColor="Black" BackColor="AliceBlue" Height="5px" BorderColor="Black" BorderStyle="Solid" BorderWidth="2" Font-Bold="True" HorizontalAlign="Center" VerticalAlign="Middle" />
        </asp:GridView>
       <br />  
       </center>    
    </div>
          <link type="text/css" href="../css/multiple-select.css" rel="Stylesheet" />

        <script type="text/javascript" src="../JsFiles/multiple-select_2.js"></script>
        <script type="text/javascript">

            $('[id*=lstfor]').multipleSelect(
                {
                    enableFiltering: true,
                    maxHeight: 250,
                    enableCaseInsensitiveFiltering: true,
                    includeSelectAllOption: true,
                    buttonWidth: '150px'
                });

        </script>
    </form>
</body>
</html>
