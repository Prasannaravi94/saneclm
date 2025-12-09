<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Dr_Visitwise_Location.aspx.cs" Inherits="MasterFiles_MR_ListedDoctor_Listeddr_Prod_Map_New" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl2" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Listed Doctor - Product Tag</title>

    <link href="../../../assets/css/Calender_CheckBox.css" rel="stylesheet" />
    <link href="../../../JScript/Bootstrap/dist/css/bootstrap.css" />

    <script src="http://ajax.aspnetcdn.com/ajax/jQuery/jquery-1.7.js" type="text/javascript"></script>
    <script src="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/jquery-ui.js" type="text/javascript"></script>
    <link href="http://ajax.aspnetcdn.com/ajax/jquery.ui/1.8.16/themes/humanity/jquery-ui.css"
        rel="stylesheet" type="text/css" />


    <script type="text/javascript" src="../../../JsFiles/CommonValidation.js"></script>

    <link href="../../../JScript/DateJs/AlertCSS.css" rel="stylesheet" type="text/css" />


    <script src="../../../JScript/DateJs/ValidationAlertJs.js" type="text/javascript"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("[src*=plus]").live("click", function () {
                if ($(this).closest("tr").next().css('display') == "table-row") {
                    $(this).closest("tr").after("<tr class='camps'><td></td><td colspan = '1000'>" + $(this).next().html() + "</td></tr>")
                    $(this).next().remove();
                } else
                    $(this).closest("tr").next().css('display', 'table-row');
                $(this).attr("src", "../../../Images/minus.png");
            });
            $("[src*=minus]").live("click", function () {
                $(this).attr("src", "../../../Images/plus.png");
                $(this).closest("tr").next().css('display', 'none');
            });

        });
    </script>
    <script type="text/javascript">
        function ChkFn(x) {
            aid = x.id.split('_');
            y = document.getElementById('grdDoctor_' + aid[1] + '_grdCampaign_' + aid[3] + '_chkCatName')
            z = document.getElementById('grdDoctor_' + aid[1] + '_grdCampaign_' + aid[3] + '_ddlPriority');
            var pval = z.getAttribute('p');
            // alert('|'+pval+'|');
            z.setAttribute('p', ((z.value != '0') ? z.options[z.selectedIndex].text : ""));
            document.getElementById('grdDoctor_' + aid[1] + '_Doc_SubCatName').innerHTML = document.getElementById('grdDoctor_' + aid[1] + '_Doc_SubCatName').innerHTML.replace(y.parentNode.getElementsByTagName('label')[0].innerHTML + ((pval != '') ? ' ( ' + pval + ' )' : '') + ', ', '')
            if (y.checked == true)
                document.getElementById('grdDoctor_' + aid[1] + '_Doc_SubCatName').innerHTML += y.parentNode.getElementsByTagName('label')[0].innerHTML + ((z.value != '0') ? ' ( ' + z.options[z.selectedIndex].text + ' )' : '') + ', '


        }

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

        .textalign {
            text-align: center;
            font-weight: bold;
        }

        .mycheckbox input[type="checkbox"] {
            margin-right: 7px;
        }

        .borderalignment {
            border-bottom: 1px solid #DCE2E8;
            border-right: 1px solid #DCE2E8;
            border-left: 1px solid #DCE2E8;
        }

        .alignment {
            text-align: center;
        }
        .table1 {
            width: 200%;
            max-width:200%;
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
                            //$('#btnSubmit').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });
            $('#btnGo').click(function () {
                var Name = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (Name == "---Select---") { alert("Select Fieldforce Name."); $('#ddlFieldForce').focus(); return false; }
                var Year = $('#<%=ddlYear.ClientID%> :selected').text();
                if (Year == "---Select---") { alert("Select Year."); $('#ddlYear').focus(); return false; }
                var Month = $('#<%=ddlMonth.ClientID%> :selected').text();
                if (Month == "---Select---") { alert("Select Month."); $('#ddlMonth').focus(); return false; }

                var sf_Code = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
                var Year1 = document.getElementById('<%=ddlYear.ClientID%>').value;
                var Month1 = document.getElementById('<%=ddlMonth.ClientID%>').value;

            });
        });
    </script>
    <script type="text/javascript">
        $(function () {
            var $txt = $('input[id$=txtNew]');
            var $ddl = $('select[id$=ddlFieldForce]');
            var $items = $('select[id$=ddlFieldForce] option');

            $txt.keyup(function () {
                searchDdl($txt.val());
            });

            function searchDdl(item) {
                $ddl.empty();
                var exp = new RegExp(item, "i");
                var arr = $.grep($items,
                   function (n) {
                       return exp.test($(n).text());
                   });

                if (arr.length > 0) {
                    countItemsFound(arr.length);
                    $.each(arr, function () {
                        $ddl.append(this);
                        $ddl.get(0).selectedIndex = 0;
                    }
                   );
                }
                else {
                    countItemsFound(arr.length);
                    $ddl.append("<option>No Items Found</option>");
                }
            }

            function countItemsFound(num) {
                $("#para").empty();
                if ($txt.val().length) {
                    $("#para").html(num + " items found");
                }

            }
        });
    </script>

    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
    <link href="../../../assets/css/select2.min.css" rel="stylesheet" />

</head>
<body>
    <form id="form1" runat="server">
        <div>
            <div id="Divid" runat="server">
            </div>

            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <br />
                        <h2 class="text-center" style="border-bottom: none">Dr Visitwise- Location</h2>

                        <div class="designation-area clearfix">
                           <%-- <div class="single-des clearfix">
                                <div class="single-des-option">
                                    <asp:Label ID="lblDr" runat="server" Text="Listed Doctor Name" CssClass="label"></asp:Label>                                  
                                    <asp:DropDownList ID="ddldr" runat="server" CssClass="custom-select2 nice-select">
                                    </asp:DropDownList>

                                </div>
                            </div>--%>
                            <div class="single-des clearfix">
                                <asp:Label ID="lblFilter" runat="server" Text="Filed Force Name" CssClass="label"></asp:Label>
                                <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" Width="100%"></asp:DropDownList>
                                <asp:DropDownList ID="ddlSF" runat="server" Visible="false" CssClass="nice-select"></asp:DropDownList>
                            </div>
                            <div class="single-des clearfix">
                                <div style="float: left; width: 45%">
                                    <asp:Label ID="lblMoth" runat="server" Text="Month" CssClass="label"></asp:Label>
                                    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="nice-select">
                                        <asp:ListItem Value="0" Text="---Select---"></asp:ListItem>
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
                                <div style="float: right; width: 45%">
                                    <asp:Label ID="lblToYear" runat="server" Text="Year" CssClass="label"></asp:Label>
                                    <asp:DropDownList ID="ddlYear" runat="server" CssClass="nice-select">
                                        <asp:ListItem Selected="True" Value="0" Text="---Select---"></asp:ListItem>
                                    </asp:DropDownList>
                                </div>
                            </div>

                        </div>
                        <br />
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <asp:Button ID="btnGo" Text="GO" CssClass="savebutton" runat="server"
                                OnClick="btnGo_Click" />
                            <%--<asp:Button ID="btnGo" runat="server" Width="40px" Height="25px" Text="GO" CssClass="savebutton"
                    OnClick="btnGo_Click" />--%>
                            <asp:Button ID="btnclr" OnClick="btnClear_Click" runat="server" Text="Clear"
                                CssClass="resetbutton"></asp:Button>
                        </div>
                        <asp:HiddenField ID="hndprio" runat="server" />
                        <asp:HiddenField ID="hndpri_yesno" runat="server" />
                        <br />
                    </div>

                    <asp:Button ID="btnBack" runat="server" CssClass="backbutton" Text="Back" OnClick="btnBack_Click" />
                </div>
                <br />
                <div class="row justify-content-center">
                    <asp:Label ID="lblSelect" Text="Select the Fieldforce" runat="server" Visible="false"></asp:Label>
                </div>
                <br />

                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <div class="display-reportMaintable clearfix">
                            <div class="table-responsive" style="scrollbar-width: thin; padding-bottom: 20px;">

                                          <asp:GridView ID="grddr" runat="server" Width="200%" max-width="200%" HorizontalAlign="Center"
                                        AutoGenerateColumns="false" EmptyDataText="No Records Found"
                                        GridLines="None" CssClass="table"  AlternatingRowStyle-CssClass="alt">
                                         <Columns>
                                            <asp:TemplateField HeaderText="#" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblsln" runat="server" Text='<%#  ((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Listed Dr Code" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbldr_code" runat="server" Text='<%#Eval("ListedDrCode")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Listed Dr Name" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblVisitdr" runat="server" Text='<%#Eval("ListedDr_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Qualification" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblqual" runat="server" Text='<%#Eval("Doc_QuaName")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Speciality" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblspclty" runat="server" Text='<%#Eval("Doc_Special_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Category" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcategory" runat="server" Text='<%#Eval("Doc_Cat_Name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Class" Visible="true">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblcls" runat="server" Text='<%#Eval("Doc_ClsName")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Territory Code" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblter_code" runat="server" Text='<%#Eval("territory_code")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Territory">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblter_Name" runat="server" Text='<%#Eval("territory_name")%>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Visited Dates">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblvisitdt" runat="server" ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField HeaderText="Visit 1">
                                                <ItemTemplate>
                                                    <asp:Label ID="visit1" runat="server" ></asp:Label>
                                                </ItemTemplate>
                                             </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Latitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllat1" runat="server" Text='<%# Eval("visit1lat") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Longitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllong1" runat="server" Text='<%# Eval("visit1long") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Visit 2">
                                                <ItemTemplate>
                                                    <asp:Label ID="visit2" runat="server" ></asp:Label>
                                                </ItemTemplate>
                                             </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Latitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllat2" runat="server" Text='<%# Eval("visit2lat") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Longitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllong2" runat="server" Text='<%# Eval("visit2long") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Visit 3">
                                                <ItemTemplate>
                                                    <asp:Label ID="visit3" runat="server" ></asp:Label>
                                                </ItemTemplate>
                                             </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Latitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllat3" runat="server" Text='<%# Eval("visit3lat") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Longitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllong3" runat="server" Text='<%# Eval("visit3long") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Visit 4">
                                                <ItemTemplate>
                                                    <asp:Label ID="visit4" runat="server" ></asp:Label>
                                                </ItemTemplate>
                                             </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Latitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllat4" runat="server" Text='<%# Eval("visit4lat") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Longitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllong4" runat="server" Text='<%# Eval("visit4long") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Visit 5">
                                                <ItemTemplate>
                                                    <asp:Label ID="visit5" runat="server" ></asp:Label>
                                                </ItemTemplate>
                                             </asp:TemplateField>
                                             <asp:TemplateField HeaderText="Latitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllat5" runat="server" Text='<%# Eval("visit5lat") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                              <asp:TemplateField HeaderText="Longitude" Visible="false">
                                                <ItemTemplate>
                                                    <asp:Label ID="lbllong5" runat="server" Text='<%# Eval("visit5long") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                                                             
                                        </Columns>
                                        <EmptyDataRowStyle BackColor="AliceBlue" BorderColor="Black" BorderStyle="Solid"
                                            BorderWidth="2" Font-Bold="True" ForeColor="Black" Height="5px" HorizontalAlign="Center"
                                            VerticalAlign="Middle" />
                                    </asp:GridView>

                            </div>
                        </div>
                    </div>
                </div>
                <br />
                <%--<table align ="center" >
                   <tr>
                     <td colspan="2" align="center">
                        <asp:CheckBoxList ID="chkprd" CssClass="chkboxLocation" CellPadding="10" Visible="false"  RepeatColumns="3" Font-Bold="true" Font-Names="Verdana" Font-Size="11px"  RepeatDirection="vertical"  Width="300px" runat="server">
                        </asp:CheckBoxList>
                    </td>
                   </tr>
                </table>
                --%>
               <%-- <div class="row justify-content-center">
                    <asp:Button ID="btnSubmit" runat="server" Text="Save" CssClass="savebutton" Visible="false"
                        OnClick="btnSubmit_Click" />
                </div>--%>
            </div>
            <br />
            <br />

        </div>
        <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js"></script>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js"></script>
    </form>
</body>
</html>
