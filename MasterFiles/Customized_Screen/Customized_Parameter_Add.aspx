<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Customized_Parameter_Add.aspx.cs" Inherits="MasterFiles_Customized_Screen_Customized_Parameter_Add" %>
<%@ Register Src="~/MasterFiles/Customized_Screen/Customized_Screen_menu.ascx" TagName="Menu" TagPrefix="ucl" %>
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
        <center>
             <h2 id="h1" runat="server" style="color:orangered">Customized Parameter - Add</h2>
        <br />
         <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-5">
                        <h2 class="text-center" id="head" runat="server"></h2>
            <div class="designation-area clearfix">
                 <div class="single-des clearfix">
                                <asp:Label ID="Label1" runat="server" CssClass="label" Text="Mode"></asp:Label>

                                <asp:DropDownList ID="ddlmode" runat="server" CssClass="custom-select2 nice-select" Width="100%">
                                 <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Listed Doctor"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Chemist"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Stockist"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="Unlisted Doctor"></asp:ListItem>
                                    <asp:ListItem Value="5" Text="Hospital"></asp:ListItem>
                                    <asp:ListItem Value="6" Text="CIP"></asp:ListItem>
                                    <asp:ListItem Value="7" Text="Employee Master"></asp:ListItem>
                                </asp:DropDownList>
                               
                            </div>
                            <div class="single-des clearfix">
                                <asp:Label ID="lbltype" runat="server" CssClass="label" Text="Parameter Type"></asp:Label>

                                <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" Width="100%">
                               <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                    <asp:ListItem Value="1" Text="Text Box - Characters"></asp:ListItem>
                                    <asp:ListItem Value="2" Text="Text box - Numeric"></asp:ListItem>
                                    <asp:ListItem Value="3" Text="Text Area"></asp:ListItem>
                                    <asp:ListItem Value="4" Text="Date"></asp:ListItem>
                                    <asp:ListItem Value="5" Text="Date Range"></asp:ListItem>
                                    <asp:ListItem Value="6" Text="Date with Time Range"></asp:ListItem>
                                    <asp:ListItem Value="7" Text="Date Range with Time Range"></asp:ListItem>
                                        <asp:ListItem Value="8" Text="Upload"></asp:ListItem>
                                        <asp:ListItem Value="9" Text="Customized Tables - Single"></asp:ListItem>
                                        <asp:ListItem Value="10" Text="Customized Tables - Multiple"></asp:ListItem>
                                        <asp:ListItem Value="11" Text="Combo Box - Single"></asp:ListItem>
                                         <asp:ListItem Value="12" Text="Combo Box - Multiple"></asp:ListItem>
                                       <asp:ListItem Value="13" Text="Table Type"></asp:ListItem>
                                </asp:DropDownList>
                              
                            </div>
                 <div class="single-des clearfix">
                      <asp:Label ID="Label2" runat="server" CssClass="label" Text="Caption Name"></asp:Label>
                     <asp:TextBox ID="txtname" width="200px"
                                    runat="server" MaxLength="100" onkeypress="AlphaNumeric_NoSpecialChars(event);"> </asp:TextBox>
                     </div>

                            <div class="single-des clearfix">
                                  <asp:Label ID="lblman" runat="server" CssClass="label" Text="Mandatory"></asp:Label>
                              <asp:RadioButtonList ID="rdoman" runat="server"  RepeatDirection="Horizontal"
                                    Font-Bold="true" >
                                    <asp:ListItem Value="1">Yes</asp:ListItem>
                                    <asp:ListItem Value="0">No</asp:ListItem>
                                </asp:RadioButtonList>
                            </div>

                       </div>
                        <div class="w-100 designation-submit-button text-center clearfix">
                            <br />
                            <asp:Button ID="btnGo" runat="server" Text="Go" CssClass="savebtn" />
                            <br />
                        </div>
                    </div>
                </div>
            </div>
            </center>
         <iframe id="ifmRep" runat="server" style='border: 0;display:none;'></iframe>
          <script src="../../assets/js/jQuery.min.js"></script>
    <script src="../../assets/js/popper.min.js"></script>
    <script src="../../assets/js/bootstrap.min.js"></script>
    <script src="../../assets/js/jquery.nice-select.min.js"></script>
    <script src="../../assets/js/main.js"></script>
        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
              <!-- Bootstrap -->
       

    </form>
</body>
</html>
