<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Cusomized_Report_Name_Creation.aspx.cs" Inherits="MasterFiles_Customized_Report_Cusomized_Report_Name_Creation" %>
<%@ Register Src="~/MasterFiles/Customized_Report/Customized_menu.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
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
                if ($("#txtname").val() == "") { alert("Enter Report Name."); $('#txtname').focus(); return false; }
              
            });
        });
    </script>
    <style type="text/css">

        [type="checkbox"]:not(:checked), [type="checkbox"]:checked {
    position: absolute;
    left: -9999px;
  
}

    [type="checkbox"]:not(:checked) + label, [type="checkbox"]:checked + label {
        position: relative;
        padding-left: 2.15em;
        cursor: pointer;
        vertical-align: top;
        line-height: 20px;
        margin: 2px 0;
        display: block;
    }

        /* checkbox aspect */
        [type="checkbox"]:not(:checked) + label:before, [type="checkbox"]:checked + label:before {
            content: '';
            position: absolute;
            left: 0;
            top: 0;
            width: 0.8em;
            height: 0.8em;
            border: 2px solid #ccc;
            background: #fff;
            border-radius: 4px;
            box-shadow: inset 0 1px 3px rgba(0,0,0,.1);
            margin-left: 3px;
        }

    [type="checkbox"]:checked + label {
        color: #0077ff;
    }

        /* checked mark aspect */
        [type="checkbox"]:not(:checked) + label:after, [type="checkbox"]:checked + label:after { 

           content: '';
            position: absolute;
            left: 0;
            top: 0;
            width: 0.6em;
            height: 0.6em;
            border: 4px solid #ccc;
            background: #ff5349;
            border-radius: 4px;
            box-shadow: inset 0 1px 3px rgba(0,0,0,.1);
            margin-left: 3px;

                      /*content: '\25FC';
                      position: absolute;
                      top: .4em;
                      left: .3em;                   
                      font-size: 1.3em;
                      line-height: 0.3; 
                      color: #0077ff;
                      transition: all .2s;*/
                      /* color: #09ad7e;*/
        }
    /* checked mark aspect changes */
    [type="checkbox"]:not(:checked) + label:after {
        opacity: 0;
        transform: scale(0);
    }

    [type="checkbox"]:checked + label:after{
        opacity: 1;
        transform: scale(1);
    }
/* disabled checkbox */
[type="checkbox"]:disabled:not(:checked) + label:before, [type="checkbox"]:disabled:checked + label:before {
    box-shadow: none;
    border-color: #bbb;
    background-color: #ddd;
    /*left: .2em;*/
}

[type="checkbox"]:disabled:checked + label:after {
    /*top: .4em;
    left: .4em;*/
    color: #0077ff;
}

[type="checkbox"]:disabled + label {
    color: #0077ff;
}
/* accessibility */
[type="checkbox"]:checked:focus + label:before, [type="checkbox"]:not(:checked):focus + label:before {
    /*border: 2px dotted blue;*/
}

/* hover style just for information */
label:hover:before {
    border: 2px solid #4778d9 !important;
}

.div_fixed {
    position: fixed;
    top: 400px;
    right: 5px;
}

.checkboxes label {
    display: block;
    float: left;
    font-weight: normal;
    font-family: inherit;
    margin-left: 10px;
 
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
.mydatagrid
{
width: 50%;
border: solid 2px black;
min-width: 50%;
}
.header
{
background-color: #646464;
font-family: Arial;
color: White;

height: 25px;
text-align: center;
font-size: 16px;
}

.rows
{
background-color: #fff;
font-family: Verdana;
font-size: 14px;
color: #000;
min-height: 25px;
text-align: left;
border: none 0px transparent;
}
.rows:hover
{
background-color: #ff8000;
font-family: Verdana;
color: #fff;
text-align: left;
}
.selectedrow
{
background-color: #ff8000;
font-family: Verdana;
color: #fff;
font-weight: bold;
text-align: left;
}
/*.mydatagrid a
{
background-color: Transparent;
padding: 5px 5px 5px 5px;
color: #fff;
text-decoration: none;
font-weight: bold;
}*/

.mydatagrid a:hover /** FOR THE PAGING ICONS HOVER STYLES**/
{
background-color: #000;
color: #fff;
}
.mydatagrid span /** FOR THE PAGING ICONS CURRENT PAGE INDICATOR **/
{

color: #000;
padding: 5px 5px 5px 5px;
}
.pager
{
background-color: #646464;
font-family: Verdana;
color: White;
height: 30px;
text-align: left;
}

.mydatagrid td
{
padding: 5px;
}
.mydatagrid th
{
padding: 5px;
border:1px solid black;
}
  .border1 {
            text-decoration: line-through Red;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div>
    
    <ucl:Menu ID="menu1" runat="server" />
    </div>
        <center>
        <h2 id="head" runat="server" style="color:orangered">Customized Report - Name Creation</h2>

            <br />
           
                 <asp:Label ID="lblName" runat="server" Font-Bold="true" ForeColor="orangered" Font-Names="Verdana" Font-Size="14px">Name of the Report</asp:Label>
                                <asp:TextBox ID="txtname" width="300px"
                                    runat="server" MaxLength="100" onkeypress="AlphaNumeric_NoSpecialChars(event);"> </asp:TextBox>
            
            <br />
              <br />
          
             <asp:Label ID="Label1" runat="server" Font-Bold="true" ForeColor="orangered" Font-Names="Verdana" Font-Size="16px">Default Parameter</asp:Label>
            <asp:CheckBoxList ID="chkdefault" runat="server" RepeatDirection="Horizontal" RepeatColumns="6"></asp:CheckBoxList>
            <br />

               <asp:Button ID="btnSave" runat="server" CssClass="savebtn" Text="Save" OnClick="btnSave_Click" />

            <br />
           <br />
             <asp:GridView ID="grdReport" runat="server" CssClass="mydatagrid" AutoGenerateColumns="false" Width="60%"
 HeaderStyle-CssClass="header" RowStyle-CssClass="rows" OnRowCommand="grdReport_RowCommand" >
                 <Columns>
                            
                            <asp:TemplateField HeaderText="S.No" ItemStyle-HorizontalAlign="Left" HeaderStyle-Width="40px">
                                <ItemTemplate>
                                    <asp:Label ID="lblSNo" runat="server" Text='<%# (grdReport.PageIndex * grdReport.PageSize) + ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                               
                                </ItemTemplate>
                            </asp:TemplateField>
                       <asp:TemplateField HeaderText="Report Id" Visible="false" >
                                <ItemTemplate>
                                    <asp:Label ID="lblReportid" runat="server" Text='<%#Eval("Sl_No")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Report Name"  >
                                <ItemTemplate>
                                    <asp:Label ID="lblReport" runat="server" Text='<%#Eval("Report_Name")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                      <asp:TemplateField HeaderText="Parameter"  ItemStyle-HorizontalAlign="Center" >
                                <ItemTemplate>
                                    <asp:Label ID="lblpara" runat="server" Text='<%#Eval("cnt")%>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                     <asp:HyperLinkField HeaderText="Click Here" ItemStyle-ForeColor="Black"  Text="Click Here to Add Parameter" DataNavigateUrlFormatString="Customized_Report_Generation.aspx?Sl_No={0}&Report_Name={1}"
                                    DataNavigateUrlFields="Sl_No,Report_Name" ItemStyle-HorizontalAlign="Center">
                                   
                                </asp:HyperLinkField>
                      <asp:TemplateField HeaderText="Click Here to Delete" ItemStyle-HorizontalAlign="Center"  >
                                <ItemTemplate>
                              
                                     <asp:LinkButton ID="lnkbutDeactivate"  runat="server" CommandArgument='<%# Eval("Sl_No") %>'
                                                        CommandName="Deactivate"  OnClientClick="return confirm('Do you want to Delete the Report');">   <img src="../../Images/Delete.png" alt="" />
                                                    </asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>

                 </Columns>
                 </asp:GridView>
        </center>
    </form>
</body>
</html>
