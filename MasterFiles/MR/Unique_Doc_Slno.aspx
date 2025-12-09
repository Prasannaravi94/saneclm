<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Unique_Doc_Slno.aspx.cs"
    Inherits="MasterFiles_MR_Unique_Doc_Slno" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Drs UNI No - Generation</title>
     <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <link href="../../JScript/DateJs/AlertCSS.css" rel="stylesheet" type="text/css" />
    <script src="../../JScript/DateJs/ValidationAlertJs.js" type="text/javascript"></script>
   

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
                            $('#btnReset').focus();
                        }
                    }
                }
            });
            $("input:text").on("keypress", function (e) {
                if (e.which === 32 && !this.value.length)
                    e.preventDefault();
            });
            $('#btnReset').click(function () {

                if (confirm("Do you want to Delete all Generated UNI No's and Create Once Again?")) {
                    if (confirm("Are You Sure ?")) {
                        return true;
                    }
                    else {
                        return false;
                    }
                } else {
                    return false;
                }
            });


            $('#btnSubmit').click(function () {
                if (confirm("Do you want to Allowcate all Generated UNI No's")) {
                    return true;
                } else {
                    return false;
                }
            });


        });
    </script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript">
        $(function () {
            var $txt = $('input[id$=txtNew]');
            var $ddl = $('select[id$=ddlFieldForce]');
            var $items = $('select[id$=ddlFieldForce] option');

            $txt.on('keyup', function () {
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
    <style>
        .box {
            border: 3px solid #5f9ea0;
            border-radius: 5px;
            background: #FFFFFF;
        }
    </style>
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
            <br />




            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <br />
                        <h2 id="hHeading" class="text-center" runat="server" style="border-bottom: none !important;"></h2>
                        <div class="row justify-content-center">
                            <div class="col-lg-6">
                                <div class="card border-primary">

                                    <div class="card-header">
                                         <h6 class="card-title">Mode</h6>
                                        <%--<asp:Label ID="lblMode" runat="server" SkinID="lblMand" Width="130px" Text="Mode"></asp:Label>--%>
                                        <asp:DropDownList ID="ddlMode" runat="server"  CssClass="custom-select2 nice-select">
                                            <asp:ListItem Text="All Listed Drs" Value="0"></asp:ListItem>
                                            <asp:ListItem Text="Speciality Wise" Value="1"></asp:ListItem>
                                            <asp:ListItem Text="Subdivision - HQ Wise" Value="2"></asp:ListItem>
                                            <asp:ListItem Text="Division Wise" Value="3"></asp:ListItem>
                                        </asp:DropDownList>
                                    </div>

                                    <div class="card-body">
                                        <div class="designation-area clearfix">
                                            <div class="single-des clearfix">
                                                <asp:Label ID="lbllve" runat="server" Text="No of SlNo Allocated Drs " font-size="Large" Font-Bold="false"
                                                    ></asp:Label> &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                                <asp:Label ID="lblDr_cnt" runat="server" Text="No  "  font-size="Large" Font-Bold="true" ></asp:Label>
                                            </div>
                                            <div class="single-des clearfix">
                                                <asp:Label ID="Label3" runat="server" Text="Not Allocated SlNo " font-size="Large" Font-Bold="false"
                                                    ></asp:Label> &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp; &nbsp;
                                                <asp:Label ID="lblNull_Dr" runat="server" Text="No  " font-size="Large" Font-Bold="true" ></asp:Label>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <br />


                            </div>
                        </div>

                        <div class="w-100 designation-submit-button text-center clearfix">
                            <br />
                            <asp:Button ID="btnSubmit" runat="server" CssClass="savebutton" Text="Allocated SlNo" OnClick="btnSubmit_Click" />
                            <asp:Button ID="btnReset" runat="server" CssClass="savebutton" Text="Reset" OnClick="btnReset_Click" />
                        </div>
                    </div>
                </div>
            </div>


            <div class="loading" align="center">
                Loading. Please wait.<br />
                <br />
                <img src="../../Images/loader.gif" alt="" />
            </div>
        </div>
        <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>
</body>
</html>
