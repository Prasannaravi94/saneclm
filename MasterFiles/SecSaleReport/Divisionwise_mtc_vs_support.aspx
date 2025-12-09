<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Divisionwise_mtc_vs_support.aspx.cs" Inherits="MasterFiles_Reports_divisionwise_mtc_vs_support" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl1" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>divisionwise mtc vs support</title>
    <style type="text/css">
        .padding {
            padding: 3px;
        }

        .chkboxLocation label {
            padding-left: 5px;
        }

        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }

    </style>

    <script type="text/javascript">
        var popUpObj;

      
        function showModalPopUp_MGR(hq, hqcode,sub_code, fmon, fyr, subname) {
           // alert("hello you");
            //popUpObj = window.open("MissedCallReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObj = window.open("rpt_divisionwise_mtc_vs_support.aspx?hq="+ hq +"&hqcode="+ hqcode +"&sf_code=" + sub_code + "&Frm_Month=" + fmon + "&Frm_year=" + fyr + " &sf_name=" + subname,
  "ModalPopUp"//,
  //"toolbar=no," +
  //"scrollbars=yes," +
  //"location=no," +
  //"statusbar=no," +
  //"menubar=no," +
  //"addressbar=no," +
  //"resizable=yes," +
  //"width=800," +
  //"height=600," +
  //"left = 0," +
  //"top=0"
  );
            popUpObj.focus();
            $(popUpObj.document.body).ready(function () {

                var ImgSrc = "https://s12.postimg.org/bfrm3leql/load3.gif"


                $(popUpObj.document.body).append('<div class="preload"> <img src="' + ImgSrc + '"  style=" width:200px; height: 200px;position: fixed;top: 10%;left: 10%;"  alt="" /></div>');


            });
            // LoadModalDiv();
        }
      

    </script>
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

                
                var HQ = $('#<%=ddlHQ.ClientID%> :selected').text();
                if (HQ == "---Select---") { alert("Select HQ"); $('#ddlHQ').focus(); return false; }

                var subName = $('#<%=ddlsub.ClientID%> :selected').text();
                if (subName == "---Select---") { alert("Select subdivision"); $('#ddlsub').focus(); return false; }

               var sub_code = document.getElementById('<%=ddlsub.ClientID%>').value;
                
                var HQcode = document.getElementById('<%=ddlHQ.ClientID%>').value;
                var frmMonYear = document.getElementById('<%=txtFromMonthYear.ClientID%>').value.split('-');
                var Month1 = new Date(frmMonYear[0] + '-1-01').getMonth() + 1 == "NaN" ? new Date(frmMonYear[0] + '-1-01').getMonth() + 1 :
                    new Date(frmMonYear[0] + '01, 0001').getMonth() + 1;
                var Year1 = frmMonYear[1];
               
     


                
               // alert("hello me");
                showModalPopUp_MGR(HQ, HQcode,sub_code, Month1, Year1, subName);
            })
        })
    </script>

    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
            if ($('#SfType').val() == 1) {
                $("#ddlMR").next(".select2-container").hide();
                $('#lblMR').hide();
            }
        });
    </script>

</head>
<body>
    <form id="form1" runat="server">
        <div id="Divid" runat="server">
        </div>
        <input id="SfType" type="hidden" value='<%= Session["sf_type"] %>' />
        <div class="container home-section-main-body position-relative clearfix">
            <div class="row justify-content-center">
                <div class="col-lg-5">
                    <h2 class="text-center" id="hHeading" runat="server"></h2>

                    <div class="designation-area clearfix">
                        <div class="single-des clearfix">
                            <asp:Label ID="Lblmain" Visible="False" runat="server" CssClass="label" Text="divisionwise mtc vs support"></asp:Label>
                        </div>
                        <div class="single-des clearfix">
                            <asp:Label ID="lblDivision" Visible="false" runat="server" CssClass="label" Text="Division "></asp:Label>
                            <asp:DropDownList ID="ddlDivision" runat="server" CssClass="nice-select"
                                OnSelectedIndexChanged="ddlDivision_SelectedIndexChanged" AutoPostBack="true">
                            </asp:DropDownList>
                        </div>
                      
                        <div class="single-des clearfix">
                            <asp:Label ID="lblFF" runat="server" CssClass="label" Text="FieldForce Name" Visible="false"></asp:Label>
                            <asp:DropDownList ID="ddlFFType" runat="server" AutoPostBack="true" Visible="false"
                                OnSelectedIndexChanged="ddlFFType_SelectedIndexChanged">
                                <asp:ListItem Value="0" Text="Alphabetical"></asp:ListItem>
                                <asp:ListItem Value="1" Text="Team" Selected="True"></asp:ListItem>

                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <asp:DropDownList ID="ddlAlpha" runat="server" AutoPostBack="true" Visible="false"
                                OnSelectedIndexChanged="ddlAlpha_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix" style="margin-top: -20px;">

                            <asp:DropDownList ID="ddlFieldForce"   runat="server" AutoPostBack="true" CssClass="custom-select2 nice-select" OnSelectedIndexChanged="ddlFieldForce_SelectedIndexChanged" Width="100%" Visible="false">
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <asp:DropDownList ID="ddlSF" runat="server" Visible="false">
                            </asp:DropDownList>
                        </div>
                         <div class="single-des clearfix">
                            <asp:Label ID="lblHQ" runat="server" Text="HQ Name" CssClass="label" ></asp:Label>
                            <asp:DropDownList ID="ddlHQ" runat="server" CssClass="custom-select2 nice-select"  Width="100%">
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <asp:Label ID="lblMR" runat="server" Text="Subdivision Name" CssClass="label" ></asp:Label>
                            <asp:DropDownList ID="ddlsub" runat="server" CssClass="custom-select2 nice-select"  Width="100%">
                            </asp:DropDownList>
                        </div>
                        <div class="single-des clearfix">
                            <div class="row">
                                <div class="col-lg-6">
                                    <asp:Label ID="lblFrmMoth" runat="server" Text="Month-Year" CssClass="label"></asp:Label>
                                    <asp:TextBox ID="txtFromMonthYear" runat="server" CssClass="nice-select" ReadOnly="true"></asp:TextBox>
                                </div>
                               
                               
                            </div>
                        </div>
                        
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <br />
                            <asp:Button ID="btnSubmit" runat="server" Text="View" CssClass="savebutton" OnClick="btnSubmit_Click1" />
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <asp:Table ID="tbl" runat="server" BorderStyle="Solid" BorderWidth="1" GridLines="Both"
            Width="60%">
        </asp:Table>
        <br />
        <br />
        <div class="loading" align="center">
            Loading. Please wait.<br />
            <br />
            <img src="../../Images/loader.gif" alt="" />
        </div>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>

        <!-- Bootstrap Datepicker -->
        <script type="text/javascript" src="../../assets/js/datepicker/jquery-1.8.3.min.js"></script>
        <script type="text/javascript" src="../../assets/js/datepicker/bootstrap.min.js"></script>
        <link href="../../assets/css/datepicker/jquery-1.8.3.min.js" rel="stylesheet" />
        <link href="../../assets/css/datepicker/bootstrap-datepicker.css" rel="stylesheet" />
        <script type="text/javascript" src="../../assets/js/datepicker/bootstrap-datepicker.js"></script>
        <script type="text/javascript">
            $(function () {
                $('[id*=txtFromMonthYear]').datepicker({
                    changeMonth: true,
                    changeYear: true,
                    format: "M-yyyy",
                    viewMode: "months",
                    minViewMode: "months",
                    language: "tr"
                });

                
            });
        </script>
    </form>
</body>
</html>
