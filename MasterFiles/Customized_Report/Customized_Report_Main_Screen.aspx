<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Customized_Report_Main_Screen.aspx.cs" Inherits="MasterFiles_Customized_Report_Customized_Report_Main_Screen" %>

<%@ Register Src="~/MasterFiles/Customized_Report/Customized_menu.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
    <link href="https://fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap"
    rel="stylesheet">
<link rel="stylesheet" href="../../assets/css/font-awesome.min.css">
<link rel="stylesheet" href="../../assets/css/nice-select.css">
<link rel="stylesheet" href="../../assets/css/bootstrap.min.css">
<link rel="stylesheet" href="../../assets/css/style.css">
<link rel="stylesheet" href="../../assets/css/responsive.css">

<link rel="stylesheet" href="../../assets/css/Calender_CheckBox.css">
      <style type="text/css">
        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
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
    <script type="text/javascript">
        var popUpObj;
        var randomnumber = Math.floor((Math.random() * 100) + 1);
        function showModalPopUp(sfcode, fmon, fyr, tmon, tyr, sf_name, Report_Id, Parameter, mode) {
            //popUpObj = window.open("VisitDetailsReport_Level1.aspx?sfcode=" + sfcode + "&cmon=" + cmon + "&cyr=" + cy,
            popUpObj = window.open("rpt_Customized_Report_Main_Screen.aspx?sfcode=" + sfcode + "&FMonth=" + fmon + "&FYear=" + fyr + "&TMonth=" + tmon + "&TYear=" + tyr + "&sf_name=" + sf_name + "&Report_Id=" + Report_Id + "&Parameter=" + Parameter + "&mode=" + mode + "&XlsDown=1",
        "ModalPopUp" + randomnumber//,
        //"toolbar=no," +
        //"scrollbars=yes," +
        //"location=no," +
        //"statusbar=no," +
        //"menubar=no," +
        //"addressbar=no," +
        //"resizable=yes," +
        //"width=900," +
        //"height=600," +
        //"left = 0," +
        //"top=0"
        );
            popUpObj.focus();
            //
            $(popUpObj.document.body).ready(function () {
                //var ImgSrc = "https://s3.postimg.org/d8ztbxaub/loading14.gif"
                var ImgSrc = "https://s8.postimg.cc/rpts09jwl/triangle_square_animation_ook.gif"
                $(popUpObj.document.body).append('<div><p style="color:orange;">Loading Please Wait.....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:250px; height: 200px;position: fixed;top: 20%;left: 30%;"  alt="" /></div>');
            });
        }


       

    </script>

    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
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
            $('#btnGo').click(function () {
                var SName = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (SName == "---Select Clear---") { alert("Select Field Force Name."); $('#ddlFieldForce').focus(); return false; }
               

                if ($("#txtFromMonthYear").val() == "") { alert("Enter From Month-Year."); $('#txtFromMonthYear').focus(); return false; }
                if ($("#txtToMonthYear").val() == "") { alert("Enter To Month-Year."); $('#txtToMonthYear').focus(); return false; }
                var sf_Code = document.getElementById('<%=ddlFieldForce.ClientID%>').value;
                 var mode = document.getElementById('<%=ddlmode.ClientID%>').value;
           
                var frmMonYear = document.getElementById('<%=txtFromMonthYear.ClientID%>').value.split('-');
           
              
                var fromMon = new Date(frmMonYear[0] + '-1-01').getMonth() + 1 == "NaN" ? new Date(frmMonYear[0] + '-1-01').getMonth() + 1 :
                    new Date(frmMonYear[0] + '01, 0001').getMonth() + 1;
                
                var fromYear = frmMonYear[1];
            
               // alert(fdate);
               
                var ToMonYear = document.getElementById('<%=txtToMonthYear.ClientID%>').value.split('-');              
                var ToMon = new Date(ToMonYear[0] + '-1-01').getMonth() + 1 == "NaN" ? new Date(ToMonYear[0] + '-1-01').getMonth() + 1 :
                    new Date(ToMonYear[0] + '01, 0001').getMonth() + 1;
                var ToYear = ToMonYear[1];
                var diff = (ToYear - fromYear) * 12 + (ToMon - fromMon) + 1;
            
                var Report_Id = document.getElementById('hdnreport').value;
                var Parameter = document.getElementById('hdnpara').value;
                if (fromMon > ToMon && fromYear == ToYear) {

                    alert("To Month must be greater than From Month"); return false;
                }
                else if (fromYear > ToYear) {
                    alert("To Year must be greater than From Year"); return false;
                }
               // alert(fromMon);
                // alert(ToMon);
                if (diff > 3)
                {
                    alert("Kindly Select Maximum 3 month"); return false;
                }
                showModalPopUp(sf_Code, fromMon, fromYear, ToMon, ToYear, SName, Report_Id, Parameter, mode);



            });
        });
    </script>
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


    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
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
           <br />
        </div>
        <asp:HiddenField ID="hdnpara" runat="server" />
        <asp:HiddenField ID="hdnreport" runat="server" />
         <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <h2 class="text-center" id="head" runat="server"></h2>
            <div class="designation-area clearfix">
                 <div class="single-des clearfix">
                                <asp:Label ID="Label1" runat="server" CssClass="label" Text="Mode"></asp:Label>

                                <asp:DropDownList ID="ddlmode" runat="server" CssClass="custom-select2 nice-select" Width="100%">
                                 <asp:ListItem Value="1" Text="ALL"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="MGR Only"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="MR Only"></asp:ListItem>
                                </asp:DropDownList>
                               
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="lblFF" runat="server" CssClass="label" Text="Field Force Name"></asp:Label>

                                <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" Width="100%">
                                    <%--<onselectedindexchanged="ddlFieldForce_SelectedIndexChanged">--%>
                                </asp:DropDownList>
                                <asp:DropDownList ID="ddlSF" runat="server" CssClass="nice-select" Visible="false">
                                </asp:DropDownList>
                            </div>

                            <div class="single-des clearfix">
                                <div style="float: left; width: 45%">
                                    <asp:Label ID="lblFMonth" runat="server" CssClass="label" Text="From Month-Year"></asp:Label>
                                    <%--<asp:TextBox ID="txtFromMonthYear" runat="server" CssClass="nice-select" ReadOnly="true"></asp:TextBox>--%>
                                    <input type="text" id="txtFromMonthYear" runat="server" class="nice-select" ReadOnly="true"/>
                                </div>
                                <div style="float: right; width: 45%">
                                    <asp:Label ID="lblTMonth" runat="server" CssClass="label" Text="To Month-Year"></asp:Label>
                                    <%--<asp:TextBox ID="txtToMonthYear" runat="server" CssClass="nice-select" ReadOnly="true"></asp:TextBox>--%>
                                    <input type="text" id="txtToMonthYear" runat="server" class="nice-select" ReadOnly="true"/>
                                </div>
                             
                            </div>

                       </div>
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <br />
                            <asp:Button ID="btnGo" runat="server" Text="Go" CssClass="savebtn" />
                            <br /><br />
                        <asp:LinkButton ID="lnkExcel" runat="server" Text="Download Excel" OnClick="lnkExcel_click" />
                        </div>
                    </div>
                </div>
            </div>
         <iframe id="ifmRep" runat="server" style='border: 0;display:none;'></iframe>
          <script src="../../assets/js/jQuery.min.js"></script>
    <script src="../../assets/js/popper.min.js"></script>
    <script src="../../assets/js/bootstrap.min.js"></script>
    <script src="../../assets/js/jquery.nice-select.min.js"></script>
    <script src="../../assets/js/main.js"></script>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
              <!-- Bootstrap -->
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
                    language: "tr",
                    onSelect: function (selected) {
                        var dt = new Date(selected);
                        dt.setDate(dt.getDate() + 4);
                        $('[id*=txtToMonthYear]').datepicker("option", "minDate", dt);
                    }

                });

                
                $('[id*=txtToMonthYear]').datepicker({
                    changeMonth: true,
                    changeYear: true,
                    format: "M-yyyy",
                    viewMode: "months",
                    minViewMode: "months",
                    language: "tr"
                });
                $('[id*=txtFromMonthYear]').on('changeDate', function (ev) {
                    $('[id*=txtFromMonthYear]').datepicker('hide');
                });
                $('[id*=txtToMonthYear]').on('changeDate', function (ev) {
                    $('[id*=txtToMonthYear]').datepicker('hide');
                });
            });
        </script>
    </form>
</body>
</html>
