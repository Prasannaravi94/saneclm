<%@ Page Language="C#" AutoEventWireup="true" CodeFile="DoctorBusinessEdit.aspx.cs" Inherits="MasterFiles_DoctorBusinessEdit" %>
<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Doctor Business - Edit</title>
    <script type="text/javascript" src="../../JsFiles/common_form_1.js"></script>
    	<link type="text/css" rel="stylesheet" href="../css/style.css"/>
		<link href="../../../assets/css/select2.min.css" rel="stylesheet" />
	    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
	    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
     <style type="text/css">
        .divgrid {
            height: 315px;
            width: 700px;
        }

            .divgrid table {
                width: 350px;
            }

                .divgrid table th {
                    background-color: #666699;
                    color: #fff;
                }

        .dtxt {
            border: 1px solid #ffffFF;
            border-radius: 4px;
            margin: 2px;
            width: 70px;
            text-align: center;
            background-image: url('css/download%20(2).png');
            background-position: 88px;
            background-repeat: no-repeat;
            text-indent: 0.01px; /*In Firefox*/
        }

        .dd {
            border: 1px solid #1E90FF;
            border-radius: 4px;
            margin: 2px;
            width: 70px;
            background-image: url('css/download%20(2).png');
            background-position: 88px;
            background-repeat: no-repeat;
            text-indent: 0.01px; /*In Firefox*/
        }

        .tbListedDr {
            width: 100%;
            background-color: white;
        }

        /*.tbListedDr th span {
                color: white !important;
            }*/

        body {
            font-size: 62.5%;
            background: none !important;
            background-color: #fafdff !important;
        }

        .bodycolor {
            background: none !important;
            background-color: #fafdff !important;
        }

        .chklabel {
            color: #636d73;
            font-size: 12px;
            font-weight: 401;
            text-transform: uppercase;
            text-align: center;
            padding-left: 10px;
        }

        .textbox {
            border-radius: 8px !important;
            border: 1px solid #d1e2ea !important;
            background-color: #f4f8fa !important;
            color: #90a1ac !important;
            font-size: 14px !important;
            padding-right: 10px !important;
            height: 30px !important;
            text-align: right !important;
        }

        .tbRCPAth {
            background-color: #f1f5f8;
            height: 50px;
            width: 20%;
            text-align: center;
        }

        .display-table .table th:first-child {
            border-radius: 0px 0 0 0px !important;
            background-color: #f1f5f8 !important;
            color: #636d73 !important;
            font-size: 12px !important;
            font-weight: 401 !important;
            border-left: 0px solid #F1F5F8 !important;
        }

        .display-table .table th {
            font-size: 12px !important;
            font-weight: 401 !important;
        }

        .display-table .table tr:nth-child(2) td:first-child {
            background-color: #fff !important;
            color: #ffffff !important;
            border: 1px solid #dee2e6 !important;
        }

        .display-table .table tr td:first-child {
            background-color: #fff !important;
            border: 1px solid #dee2e6 !important;
        }

        .display-table .table td {
            border: 1px solid #DCE2E8 !important;
        }

        .display-table .table tr:nth-child(2) td:first-child {
            color: #636d73 !important;
        }

        .rptCellBorder {
            border: 1px solid;
            border-color: #999999;
        }

        .remove {
            text-decoration: none;
        }

        .mGrid1 {
            width: 100%; /*background:url(menubg.gif) center center repeat-x;*/
            background: white;
            margin-right: 18px;
        }

            .mGrid1 td {
                padding: 2px;
                border: solid 1px Black;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                font-size: small;
                font-family: Calibri;
            }

            .mGrid1 th {
                padding: 4px 2px;
                color: white;
                background: #666699;
                border-color: Black;
                border-left: solid 1px Black;
                border-right: solid 1px Black;
                border-top: solid 1px Black;
                border-bottom: solid 1px Black;
                font-weight: normal;
                font-size: small;
                font-family: Calibri;
            }


        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }

        .footer td {
            border: none;
        }

        .footer th {
            border: none;
        }

        .tbListedDr {
            width: 100%;
            background-color: white;
        }
    </style>
   <%-- <style type="text/css">
        .Grid1 table th, td {
            border: 1px solid !important;
        }
        </style>--%>


    <link rel="stylesheet" href="//cdn.jsdelivr.net/npm/select2@4.0.13/dist/css/select2.min.css"/>
        <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
        <script type="text/javascript" src="//cdn.jsdelivr.net/npm/select2@4.0.13/dist/js/select2.min.js"></script>
        <script type="text/javascript">
            $(function () {
                $("#ddlfld").select2(); 
                $("#ddlmgr").select2(); 
                $("#ddlmon").select2(); 
                $("#ddlyr").select2(); 
            });
        </script>
<link rel="stylesheet" href="//code.jquery.com/ui/1.12.0/themes/base/jquery-ui.css">
<script src="//code.jquery.com/jquery-1.12.4.js"></script>
<script src="//code.jquery.com/ui/1.12.0/jquery-ui.js"></script>

    <script type="text/javascript">

        var j = jQuery.noConflict();
        j(document).ready(function () {
            j('#txtDate').datepicker
            ({
                changeMonth: true,
                changeYear: true,
                yearRange: '1930:' + new Date().getFullYear().toString(),
                dateFormat: 'dd/mm/yy'
            });
        });

    </script>
            <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="//code.jquery.com/jquery-3.6.4.min.js"></script>
     
<script type="text/javascript">
    $(function () {
        $("#Btngo_One").click(function () {
            if (document.getElementById('<%=ddlfld.ClientID%>').value == '') {
                alert("Select Fieldforce Name(Base Level)");
                return false;
            }
            if (document.getElementById('<%=ddlfld.ClientID%>').selectedIndex == 0) {
                alert("Select Fieldforce");
                return false;
            }
            if (document.getElementById('<%=ddlmon.ClientID%>').selectedIndex == 0) {
                alert("Select Month");
                return false;
            }
            if (document.getElementById('<%=ddlyr.ClientID%>').selectedIndex == 0) {
                alert("Select Year");
                return false;
            }
             
            return true;
        });
        });
    function valid()
    {
        var grd = document.getElementById('<%=gvDoctor.ClientID%>')
        var inputs = grd.getElementsByTagName("INPUT");
        var isValid = false;
        for (var i = 0; i < inputs.length; i++) {
            if (inputs[i].type == "checkbox") {
                var id = inputs[i].id
                if (id.indexOf('idchk') != -1) {
                    if (inputs[i].checked == true) {
                        isValid = true;
                    }
                }
                }
            }
            if (isValid == false)
            {
                alert('Select any one');
                return false;
            }
        if (confirm('Do you want to Back to Fieldforce?') == false) {
            return false;
            }
        return isValid
    }
</script>
     
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
    
</head>
<body class="bodycolor" >
    <center>
 
    <form id="form1" runat="server" autocomplete="off">
                <div id="Divid" runat="server">
            </div>
        <center><asp:Label runat="server" ID="lbldsp" Text="Doctor Business - Edit" Font-Bold="true" Font-Size="Large" ForeColor="Blue" Font-Underline="true" Font-Names="verdana"></asp:Label></center><br />
    <div class="row justify-content-center ">
        <br />
        <table  >
            <tr>
                <td align="left" class="stylespc"><asp:Label CssClass="lab" ID="Label1" runat="server" Text="Field Force Name(Mgr):"></asp:Label><br />
                     <asp:DropDownList ID="ddlmgr" CssClass="drop" AutoPostBack="true" runat="server" Width="350" OnSelectedIndexChanged="ddlmgr_OnSelectedIndexChanged" > </asp:DropDownList>
                </td> 
                <td align="left" class="stylespc"><asp:Label CssClass="lab" ID="Label2" runat="server" Text="Base Level(MR):"></asp:Label><br />
                     <asp:DropDownList ID="ddlfld" CssClass="drop" AutoPostBack="false" runat="server" Width="350" > </asp:DropDownList>
                </td> 

                <td  align="left" class="stylespc"> <asp:Label ID="Label3" CssClass="lab" runat="server" Text="Month:"></asp:Label><br />
                     <asp:dropdownlist ID="ddlmon" CssClass="drop"  runat="server" Width="150"></asp:dropdownlist></td>

                 <td  align="left" class="stylespc" >
                       <asp:Label ID="Label7" runat="server" CssClass="lab" Text="Year:"></asp:Label><br />
                    <asp:DropDownList ID="ddlyr" CssClass="drop" runat="server" Width="150"></asp:DropDownList>

                 </td>
 
                 <td  align="left" class="stylespc" valign="bottom" >
                       <asp:Button ID="Btngo_One" runat="server" CssClass="savebutton" Text="Go"  OnClick="Btngo_One_Click" /> 
                 </td>
             </tr>
            <tr>
                <td colspan="5">
                    <asp:Label runat="server" ID="lbldisp" Visible="false" Font-Bold="true" ForeColor="Red" ></asp:Label>
                </td>
            </tr>
            
        </table>
        <br /><br />

        <table style="width:70%" align="center" >
            <tr>
                <td>
                    <div class="col-lg-12">
                        <center>
                             
                            <div class="table-responsive" style="scrollbar-width: thin; overflow: inherit">
                                <asp:GridView ID="gvDoctor" runat="server" AutoGenerateColumns="false" GridLines="None"
                                    HorizontalAlign="Center" Width="80%" AlternatingRowStyle-CssClass="alt" CssClass="mGrid1 table table-bordered tbSSBFS"
                                    RowStyle-HorizontalAlign="Center" ShowFooter="false" FooterStyle-HorizontalAlign="Center" OnRowDataBound="gvDoctor_RowDataBound">
                                    <HeaderStyle Font-Bold="False" ForeColor="White" HorizontalAlign="Center" />
                                    <SelectedRowStyle BackColor="BurlyWood" />
                                    <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                    <Columns>
                                               
                                        <asp:TemplateField HeaderText="S.No">
                                            <ItemTemplate>
                                                <asp:Label ID="lblSNo" runat="server" Text='<%# ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                <asp:HiddenField ID="hTrans_sl_No" runat="server" Value='<%# Eval("Head_Sl_No") %>'></asp:HiddenField>
                                                <asp:HiddenField ID="hsf" runat="server" Value='<%# Eval("Sf_Code") %>'></asp:HiddenField>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="Fieldforce Name" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblfld" ForeColor="Black" runat="server" Text='<%# Eval("Sf_Name") %>'
                                                    SkinID="lblMand"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                        <asp:TemplateField HeaderText="STATUS" ItemStyle-HorizontalAlign="Left">
                                            <ItemTemplate>
                                                <asp:Label ID="lblstus" ForeColor="Black" runat="server" Text='<%# Eval("Status") %>'
                                                    SkinID="lblMand"></asp:Label>
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                            <asp:TemplateField  HeaderText="ALLOW EDIT" ItemStyle-HorizontalAlign="Center" HeaderStyle-VerticalAlign="Top">
                                            <ItemTemplate>
                                                <asp:CheckBox ID="idchk" runat="server" Text=" "  />
                                            </ItemTemplate>
                                        </asp:TemplateField>
                                             
                                                
                                    </Columns>
                                </asp:GridView>
                            </div>
                                
                        </center>
                    </div>
                </td>
            </tr>
            <tr>
                    <td><center><asp:Button ID="btnedit" runat="server" CssClass="savebutton" Text="Back to Fieldforce"  OnClick="Btn_Delete" Visible="false" OnClientClick="return valid()" Width="200" /></center></td>
            </tr>
        </table> 
        
                        
       
        <script src="//ajax.googleapis.com/ajax/libs/jquery/3.3.1/jquery.min.js"></script>
        <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>  
    </form>
    </center>
</body>
</html>

