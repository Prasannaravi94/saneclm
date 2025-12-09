<%@ Page Language="C#" AutoEventWireup="true" CodeFile="RptCallAverage_Half_Day.aspx.cs" Inherits="MasterFiles_Reports_RptCallAverage_Half_Day" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Call Average</title>
    <link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />
        <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script src="https://code.jquery.com/jquery-3.4.1.js" integrity="sha256-WpOohJOqMqqyKL9FccASB9O0KwACQJpFTUBLTYOVvVU=" crossorigin="anonymous"></script>
    <script language="Javascript"  type="text/javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    <script type="text/javascript">
        var popUpObj;
        function showModalPopUp(sfcode, Sf_Name, Division_Code, Mode, FrmDate, ToDate) {
            popUpObj = window.open("Rpt_DCR_View.aspx?sf_code=" + sfcode + "&Sf_Name=" + Sf_Name + "&Division_Code=" + Division_Code + "&Mode=" + Mode + "&FrmDate=" + FrmDate + "&ToDate=" + ToDate,
              "_blank",
    "ModalPopUp", +
    "toolbar=no," +
    "scrollbars=yes," +
    "location=no," +
    "statusbar=no," +
    "menubar=no," +
    "addressbar=no," +
    "resizable=yes," +
    "width=800," +
    "height=600," +
    "left = 0," +
    "top=0"
    );
            popUpObj.focus();
            // LoadModalDiv();
            $(popUpObj.document.body).ready(function () {

                //  var ImgSrc = "../E-Report_DotNet/Images/loading/loading47.gif";

                //                var ImgTxT = "http://i.imgur.com/KUJoe.gifhttps://s10.postimg.org/g0v7h43wp/Text_1.gif";

                var ImgSrc = "https://s14.postimg.org/laa2v19dd/loading_DCR_Status.gif"

                // var ImgSrc = "https://s9.postimg.org/lr9knv0of/loading_Square.gif";


                $(popUpObj.document.body).append('<div><p style="color:red;margin-left:40%">Loading Please Wait ....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:300px; height: 235px;position: fixed;top: 10%;left: 35%;"  alt="" /></div>');
            });
        }
    </script>
     <script type="text/javascript">
         $(function () {
             $('#btnExcel').click(function () {
                 var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
                 location.href = url
                 return false
             })
         })
    </script>
    <style>
    .goog-te-banner-frame, .skiptranslate {
        display: none !important;
    }

    .goog-te-gadget {
        display: block !important;
        color: white !important;
    }

    .goog-logo-link {
        display: none;
    }

    .goog-te-combo {
        color: black !important;
    }
</style>
<%--<script type="text/javascript">
    // For Translate Franch
    getData = function (key) {
        var temp = window.localStorage.getItem(key);
        var ugData = (temp != null && temp.length > 0) ? JSON.parse(temp) : null;
        return ugData;
    }
    function TranslatePG() {
        trnlat = JSON.parse(getData("Language")) || [];
        lngid = window.localStorage.getItem("tLang") || "";
        if (lngid != "") {
            trCtrls = window.localStorage.getItem("Ctrls") || ""; Ctls = trCtrls.split(',');
            for (infx = 0; infx < Ctls.length; infx++) { $(Ctls[infx]).each(function () { $s = ($(this).val()) ? $(this).val() : $(this).html().replace(/[&]nbsp;/g,''); $d = trnlat.filter(function (a) { return a["en_ln"].toLowerCase().trim() == $s.toLowerCase().trim() }); $trl = $(this).attr('tr'); if ($d.length > 0 && $trl != 'fr') { if ($(this).val()) $(this).val($d[0][lngid]); else $(this).html($d[0][lngid]); $(this).addClass('notranslate'); $(this).attr('tr', 'fr') } }); }
            new google.translate.TranslateElement({
                pageLanguage: 'en',
                includedLanguages: 'en,fr,es',
                layout: google.translate.TranslateElement.FloatPosition.TOP_LEFT,
                autoDisplay: false
            }, 'google_translate_element');

            // if any webservice screen then use this 
            setTimeout(function () { TranslatePG(); }, 2000);
        }
    }

    function googleTranslateElementInit() {
        //setTimeout(function () { TranslatePG(); }, 500);
        
        ////new google.translate.TranslateElement({
        ////    pageLanguage: 'en',
        ////    includedLanguages: 'en,fr,es',
        ////    layout: google.translate.TranslateElement.FloatPosition.TOP_LEFT,
        ////    autoDisplay: false
        ////}, 'google_translate_element');
        //$(document).ready(function () {
            if (window.location.hostname == "www.crm.sanclm.info" || window.location.hostname == "crm.sanclm.info") {
                setTimeout(function () {
                    TranslatePG();
                }, 500);
            }
            else {
                //number filter only no translate by Ferooz
                arr = JSON.parse(window.localStorage.getItem("NumberNoTranslate"));
                lngid = window.localStorage.getItem("tLang") || "";
                trCtrls = window.localStorage.getItem("Ctrls") || ""; Ctls = trCtrls.split(',');
                for (infx = 0; infx < Ctls.length; infx++) { $(Ctls[infx]).each(function () { $s = ($(this).val()) ? $(this).val() : $(this).html().replace(/[&]nbsp;/g, ''); $dt = arr.filter(function (a) { return a == $s; }); $trl = $(this).attr('tr'); if ($dt.length > 0 && $trl != 'fr') { if ($(this).val()) { $(this).val($dt[0][lngid]); } else { $(this).html($dt[0][lngid]); $(this).addClass('notranslate'); $(this).attr('tr', 'fr') } } }); }
                new google.translate.TranslateElement({
                    pageLanguage: 'en',
                    includedLanguages: 'en,fr,es',
                    layout: google.translate.TranslateElement.FloatPosition.TOP_LEFT,
                    autoDisplay: false
                }, 'google_translate_element');
            }
        //});
    }
</script>
<script type="text/javascript" src="//translate.google.com/translate_a/element.js?cb=googleTranslateElementInit"></script>--%>
         <script type="text/javascript">
            
            getData = function (key) {
                var temp = window.localStorage.getItem(key);
                var ugData = (temp != null && temp.length > 0) ? JSON.parse(temp) : null;
                return ugData;
            }
            function TranslatePG() {
                trnlat = JSON.parse(getData("Language")) || [];
                lngid = window.localStorage.getItem("tLang") || "";
                GetCurrentLang = JSON.parse(window.localStorage.getItem("LangTo"));
                var RemoveEmpty = trnlat.filter(function (el) { return el[GetCurrentLang] != ""; });

                if (lngid != "") {
                    trCtrls = window.localStorage.getItem("Ctrls") || ""; Ctls = trCtrls.split(',');
                    for (infx = 0; infx < Ctls.length; infx++) {
                        $(Ctls[infx]).each(function () {
                            $s = ($(this).val()) ? $(this).val() : $(this).html().replace(/[&]nbsp;/g, '');
                            $d = RemoveEmpty.filter(function (a) {
                                if (a["en_ln"] != null)
                                { return a["en_ln"].toLowerCase().trim() == $s.toLowerCase().trim() }
                            });
                            $trl = $(this).attr('tr');
                            if ($d.length > 0 && $trl != 'fr') {
                                if ($(this).val())
                                { $(this).val($d[0][lngid]); }
                                else
                                { $(this).html($d[0][lngid]); $(this).addClass('notranslate'); $(this).attr('tr', 'fr') }
                            }
                        });
                    }
                    new google.translate.TranslateElement({
                        pageLanguage: 'en',
                        includedLanguages: 'en,fr,es',
                        layout: google.translate.TranslateElement.FloatPosition.TOP_LEFT,
                        autoDisplay: false
                    }, 'google_translate_element');
                    setTimeout(function () { TranslatePG(); }, 1000);
                }
            }

            function googleTranslateElementInit() {
                //$(document).ready(function () {
                    //Default ENGLISH
                    var hst = window.location.hostname;
                    if (hst == 'crm.sanclm.info') {
                        new google.translate.TranslateElement({
                            pageLanguage: 'en',
                            includedLanguages: 'en',
                            layout: google.translate.TranslateElement.FloatPosition.TOP_LEFT,
                            autoDisplay: false
                        }, 'google_translate_element');
                    }
                    else {
                        setTimeout(function () {
                            TranslatePG();

                            //number filter only no translate by Ferooz
                            arr = JSON.parse(window.localStorage.getItem("NumberNoTranslate"));
                            lngid = window.localStorage.getItem("tLang") || "";
                            trCtrls = window.localStorage.getItem("Ctrls") || ""; Ctls = trCtrls.split(',');
                            for (infx = 0; infx < Ctls.length; infx++) { $(Ctls[infx]).each(function () { $s = ($(this).val()) ? $(this).val() : $(this).html().replace(/[&]nbsp;/g, ''); $dt = arr.filter(function (a) { return a == $s; }); $trl = $(this).attr('tr'); if ($dt.length > 0 && $trl != 'fr') { if ($(this).val()) { $(this).val($dt[0][lngid]); } else { $(this).html($dt[0][lngid]); $(this).addClass('notranslate'); $(this).attr('tr', 'fr') } } }); }
                            new google.translate.TranslateElement({
                                pageLanguage: 'en',
                                includedLanguages: 'en,fr,es',
                                layout: google.translate.TranslateElement.FloatPosition.TOP_LEFT,
                                autoDisplay: false
                            }, 'google_translate_element');
                        }, 500);
                    }
                //});
            }
        </script>
        <script type="text/javascript" src="//translate.google.com/translate_a/element.js?cb=googleTranslateElementInit"></script>
</head>
<body>
    <form id="form1" runat="server">
   <%-- <div>
      <ucl2:Menu2 ID="menu1" runat="server" />
    </div>--%>
    <div>
    <%--<asp:HyperLink Target="_parent"--%>

        <asp:Panel ID="pnlbutton" runat="server">
            <table width="100%">
                <tr>
                    <td width="80%">
                    </td>
                    <td align="right">
                        <table>
                            <tr>
                                <td>
                                    <asp:Button ID="btnPrint" runat="server" Text="Print" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClick="btnPrint_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                         />
                                </td>
                                <td>
                                    <asp:Button ID="btnPDF" runat="server" Text="PDF" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClick="btnPDF_Click" />
                                </td>
                                <td>
                                    <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="RefreshParent();" OnClick="btnClose_Click" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
        </asp:Panel>
    </div>
    <asp:Panel ID="pnlContents" runat="server" Width="100%">
    <div>
        <div align="center">
            <asp:Label ID="lblHead" Text="Call Average Sheet" SkinID="lblMand" Font-Underline="true"
                runat="server"></asp:Label>
        </div>
        <div>
                <table width="100%" align="center">
                    <tr>
                    <td width="2.5%"></td>
                        <td align="left" width="45%">
                            <asp:Label ID="lblIdRegionName" Text="Field Force Name :" runat="server" SkinID="lblMand"></asp:Label>
                            <asp:Label ID="lblRegionName" runat="server" SkinID="lblMand"></asp:Label>
                        </td>
                       
                        <td align="left">
                            <asp:Label ID="lblIDMonth" Text="Month :" runat="server" SkinID="lblMand"></asp:Label>
                            <asp:Label ID="lblMonth" runat="server" SkinID="lblMand"></asp:Label>
                        </td>
                        <td align="left">
                            <asp:Label ID="lblIDYear" Text="Year :" runat="server" SkinID="lblMand"></asp:Label>
                            <asp:Label ID="lblYear" runat="server" SkinID="lblMand"></asp:Label>
                        </td>
                    </tr>
                </table>
           </div>
            <br />
            <table width="100%" align="center">
                <tbody>
                    <tr>
                        <td align="center">
                            <asp:Table ID="tbl"  runat="server" Style="border-collapse: collapse;  border: solid 1px Black;
                                 font-family: Calibri" Font-Size="8pt" GridLines="Both" Width="95%">
                            </asp:Table>
                        </td>
                    </tr>
                </tbody>
            </table>  
            </div>      
    </asp:Panel>
    </form>
</body>
</html>
