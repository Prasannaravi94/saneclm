<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Rpt_Activity_Master_Creation_Status_Zoom_Daywise.aspx.cs" Inherits="MasterFiles_AnalysisReports_Rpt_Activity_Master_Creation_Status_Zoom_Daywise" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>DCR Activity Status</title>

    <script src="https://code.jquery.com/jquery-1.12.4.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/1.3.3/jspdf.min.js"></script>
    <script src="https://html2canvas.hertzen.com/dist/html2canvas.js"></script>


    <script src="https://code.jquery.com/jquery-1.12.3.min.js"></script>
    <script src="~/Scripts/jquery-1.9.1.js"></script>
    <script src="~/Scripts/jquery.unobtrusive-ajax.js"></script>
    <script type="text/javascript" src="http://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>

    <script type="text/javascript" src="https://code.jquery.com/jquery-2.1.3.js"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/1.3.2/jspdf.debug.js"></script>

    <script type="text/javascript">
        function genpdf() {
            var HTML_Width = $(".canvas_div_pdf".width());
            var HTML_Height = $(".canvas_div_pdf".height());
            var top_left_margin = 15;
            var PDF_Width = HTML_Width + (top_left_margin * 2);
            var PDF_Height = (PDF_Width * 1.5) + (top_left_margin * 2);
            var canvas_image_width = HTML_Width;
            var canvas_image_height = HTML_Height;

            var totalPDFPages = Math.ceil(HTML_Height / PDF_Height) - 1;


            html2canvas($(".canvas_div_pdf"[0], { allowTaint: true }).then(function (canvas) {
                canvas.getContext('2d');

                console.log(canvas.height + "  " + canvas.width);


                var imgData = canvas.toDataURL("image/jpeg", 1.5);
                var pdf = new jsPDF('p', 'pt', [PDF_Width, PDF_Height]);
                pdf.addImage(imgData, 'JPG', top_left_margin, top_left_margin, canvas_image_width, canvas_image_height);

                alert('aaa');

                for (var i = 1; i <= totalPDFPages; i++) {
                    pdf.addPage(PDF_Width, PDF_Height);
                    pdf.addImage(imgData, 'JPG', top_left_margin, -(PDF_Height * i) + (top_left_margin * 4), canvas_image_width, canvas_image_height);
                }
                var d = Date();
                pdf.save('Activity' + d + '.pdf');

            }));
        }
    </script>

    <%--     <script src="https://code.jquery.com/jquery-1.12.4.min.js" integrity="sha256-ZosEbRLbNQzLpnKIkEdrPv7lOy9C27hHQ+Xp8a4MxAQ=" crossorigin="anonymous"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/jspdf/1.3.5/jspdf.min.js"></script>
    <script>
        (function () {
            var
             form = $('.form'),
             cache_width = form.width(),
             a4 = [595.28, 841.89]; // for a4 size paper width and height  

            $('#btnPDF').on('click', function () {
                $('body').scrollTop(0);
                createPDF();
            });
            //create pdf  
            function createPDF() {
                getCanvas().then(function (canvas) {
                    var
                     img = canvas.toDataURL("image/png"),
                     doc = new jsPDF({
                         unit: 'px',
                         format: 'a4'
                     });
                    doc.addImage(img, 'JPEG', 20, 20);
                    doc.save('Bhavdip-html-to-pdf.pdf');
                    form.width(cache_width);
                });
            }

            // create canvas object  
            function getCanvas() {
                form.width((a4[0] * 1.33333) - 80).css('max-width', 'none');
                return html2canvas(form, {
                    imageTimeout: 2000,
                    removeContainer: true
                });
            }

        }());
    </script>
    <script>
        /* 
     * jQuery helper plugin for examples and tests 
     */
        (function ($) {
            $.fn.html2canvas = function (options) {
                var date = new Date(),
                $message = null,
                timeoutTimer = false,
                timer = date.getTime();
                html2canvas.logging = options && options.logging;
                html2canvas.Preload(this[0], $.extend({
                    complete: function (images) {
                        var queue = html2canvas.Parse(this[0], images, options),
                        $canvas = $(html2canvas.Renderer(queue, options)),
                        finishTime = new Date();

                        $canvas.css({ position: 'absolute', left: 0, top: 0 }).appendTo(document.body);
                        $canvas.siblings().toggle();

                        $(window).click(function () {
                            if (!$canvas.is(':visible')) {
                                $canvas.toggle().siblings().toggle();
                                throwMessage("Canvas Render visible");
                            } else {
                                $canvas.siblings().toggle();
                                $canvas.toggle();
                                throwMessage("Canvas Render hidden");
                            }
                        });
                        throwMessage('Screenshot created in ' + ((finishTime.getTime() - timer) / 1000) + " seconds<br />", 4000);
                    }
                }, options));

                function throwMessage(msg, duration) {
                    window.clearTimeout(timeoutTimer);
                    timeoutTimer = window.setTimeout(function () {
                        $message.fadeOut(function () {
                            $message.remove();
                        });
                    }, duration || 2000);
                    if ($message)
                        $message.remove();
                    $message = $('<div ></div>').html(msg).css({
                        margin: 0,
                        padding: 10,
                        background: "#000",
                        opacity: 0.7,
                        position: "fixed",
                        top: 10,
                        right: 10,
                        fontFamily: 'Tahoma',
                        color: '#fff',
                        fontSize: 12,
                        borderRadius: 12,
                        width: 'auto',
                        height: 'auto',
                        textAlign: 'center',
                        textDecoration: 'none'
                    }).hide().fadeIn().appendTo('body');
                }
            };
        })(jQuery);

    </script>--%>


    <script type="text/javascript">
        var pageIndex = 1;
        var pageCount;
        $(function () {
            //Remove the original GridView header
            $("[id$=gvCustomers] tr").eq(0).remove();
        });

        //Load GridView Rows when DIV is scrolled
        $("#dvGrid").on("scroll", function (e) {
            var $o = $(e.currentTarget);
            if ($o[0].scrollHeight - $o.scrollTop() <= $o.outerHeight()) {
                GetRecords();
            }
        });
    </script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script src="../../JsFiles/jquery-1.10.1.js" type="text/javascript"></script>
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=pnlContents.ClientID %>");
            var printWindow = window.open('', '', 'height=400,width=800');
            printWindow.document.write('<html><head>');
            printWindow.document.write('</head><body >');
            printWindow.document.write(panel.innerHTML);
            printWindow.document.write('</body></html>');
            printWindow.document.close();
            setTimeout(function () {
                printWindow.print();
            }, 500);
            return false;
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
    <script type="text/javascript" language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>






    <link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />
    <link type="text/css" href="../../css/multiple-select.css" rel="Stylesheet" />
    <script type="text/javascript" src="../../JsFiles/jquery.effects.core.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery.effects.blind.js"></script>
    <script type="text/javascript" src="../../JsFiles/multiple-select.js"></script>

    <link href="../../css/multiple-select.css" rel="stylesheet" type="text/css" />
    <script src="../../JsFiles/multiple-select.js" type="text/javascript"></script>
    <script type="text/javascript">
        $(function () {
            $('[id*=lstFruits]').multiselect({
                includeSelectAllOption: true
            });
        });
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            $("#pnlNew").hide();

        });

        $(document).keypress(function (e) {

            var key = e.which;
            // alert(key);
            if (key == 116) {
                // if the user pressed 't':
                $("#pnlNew").show();
            }
        });

    </script>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link href="http://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/3.0.3/css/bootstrap.min.css"
        rel="stylesheet" type="text/css" />
    <script type="text/javascript" src="http://cdnjs.cloudflare.com/ajax/libs/twitter-bootstrap/3.0.3/js/bootstrap.min.js"></script>
    <link href="http://cdn.rawgit.com/davidstutz/bootstrap-multiselect/master/dist/css/bootstrap-multiselect.css"
        rel="stylesheet" type="text/css" />
    <script src="http://cdn.rawgit.com/davidstutz/bootstrap-multiselect/master/dist/js/bootstrap-multiselect.js"
        type="text/javascript"></script>
    <style type="text/css">
        #pnlNew {
            position: fixed;
            top: 40%;
            left: 30%;
            margin-top: -9em; /*set to a negative number 1/2 of your height*/
            margin-left: -15em; /*set to a negative number 1/2 of your width*/
        }

        .modalBackgroundNew {
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
        }
             img {
    width: 100px;
}
        .modalPopupNew {
            background-color: #FFFFFF;
            width: 350px;
            border: 3px solid #0DA9D0;
            padding: 0;
        }

            .modalPopupNew .header {
                background-color: #2FBDF1;
                height: 20px;
                color: White;
                line-height: 20px;
                text-align: center;
                font-weight: bold;
                font-size: 14px;
                font-family: Verdana;
            }

            .modalPopupNew .body {
                min-height: 120px;
                line-height: 30px;
                text-align: center;
                font-weight: bold;
                padding: 5px;
            }

        .ddl {
            border: 1px solid #1E90FF;
            border-radius: 4px;
            margin: 2px;
            font-size: 11px;
            font-family: Calibri;
            -webkit-appearance: none;
            width: 300px;
            background-image: url('css/download%20(2).png');
            background-position: 88px;
            background-position: 88px;
            background-repeat: no-repeat;
            text-indent: 0.01px; /*In Firefox*/
        }

        .tableStyle12 {
            font-family: "Trebuchet MS", Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            width: 300px;
        }

            .tableStyle12 th {
                text-align: left;
                background-color: #6B8E23;
                color: #fff;
                text-align: left;
                padding: 25px;
            }
            /*TD and TH Style*/
            .tableStyle12 td, .tableStyle12 th {
                border: 1px solid #dedede; /*Border color*/
                padding: 15px;
            }
                /*Table Even Columns Styles*/
                .tableStyle12 td:nth-child(even) {
                    background-color: #afafaf;
                }
                /*Table ODD Columns Styles*/
                .tableStyle12 td:nth-child(odd) {
                    background-color: #cfcfcf;
                }
                /*Table Column(Data) HOver Style*/
                .tableStyle12 td:hover {
                }

        .tableStyle14 {
            font-family: "Trebuchet MS", Arial, Helvetica, sans-serif;
            border-collapse: collapse;
            width: 900px;
        }
            /*Style for Table Head - TH*/
            .tableStyle14 th {
                text-align: left;
                background-color: #008B8B;
                color: #fff;
                text-align: left;
                padding: 25px;
            }
            /*TD and TH Style*/
            .tableStyle14 td, .tableStyle14 th {
                border: 1px solid #dedede; /*Border color*/
                padding: 15px;
            }
                /*Table Even Columns Styles*/
                .tableStyle14 td:nth-child(even) {
                    background-color: #afafaf;
                }
                /*Table ODD Columns Styles*/
                .tableStyle14 td:nth-child(odd) {
                    background-color: #cfcfcf;
                }
                /*Table Column(Data) HOver Style*/
                .tableStyle14 td:hover {
                    background-color: white;
                }
    </style>






    <%--    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/pdfmake/0.1.22/pdfmake.min.js"></script>
    <script type="text/javascript" src="https://cdnjs.cloudflare.com/ajax/libs/html2canvas/0.4.1/html2canvas.min.js"></script>
    <script type="text/javascript">
        $("body").on("click", "#btnPDF", function () {
            html2canvas($('[id*=pnlActivity]')[0], {
                onrendered: function (canvas) {
                    var data = canvas.toDataURL();
                    var docDefinition = {
                        content: [{
                            image: data,
                            width: 500
                        }]
                    };
                    pdfMake.createPdf(docDefinition).download("Table.pdf");
                }
            });
        });
    </script>--%>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:ScriptManager ID="ScriptManager1" runat="server">
            </asp:ScriptManager>
            <table width="100%">
                <tr>
                    <td width="80%"></td>
                    <td align="right">
                        <table>
                            <tr>
                                <td>
                                    <%--  <asp:Button ID="btnPDF" runat="server" Text="PDF" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px" OnClientClick="return genpdf();"/>--%>
                                    <%-- <Button ID="btnPDF"  OnClick="return genpdf();">pdf</Button>--%>
                                    
                                       <asp:Button ID="btnGenerate" runat="server" Text="PDF" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                         OnClick="btnGenerate_Click" />
                                   <%-- <input type="button" value="pdf" onclick="return genpdf();" />--%>
                                </td>
                                <td>
                                    <asp:Button ID="btnPrint" runat="server" Text="Print" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="return PrintPanel();" Visible="false" />
                                </td>
                                <td>
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px" />
                                </td>

                                <td>
                                    <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="RefreshParent()" />
                                </td>
                            </tr>
                        </table>
                    </td>
                </tr>
            </table>
            <asp:Panel ID="pnlContents" runat="server">
                <center>

                    <div align="center">
                        <asp:Label ID="lblHead" runat="server" Text="DCR Activity Status for the month of "
                            Font-Underline="True" Font-Bold="True" Font-Names="Verdana" Font-Size="11pt"></asp:Label>
                        <br />
                        <br />

                        <center>
                            <asp:Table ID="tbl5" BorderStyle="Solid" BorderWidth="0" Width="75%"
                                CellSpacing="5" CellPadding="5" runat="server">

                                <asp:TableRow HorizontalAlign="Left">
                                    <asp:TableCell BorderWidth="0" CssClass="padding">
                                        <asp:Label ID="lblFF" runat="server" Width="120px" Text="Fieldforce Name " SkinID="lblMand" Font-Bold="true" ></asp:Label>
                                        <asp:Label ID="FF" runat="server" Font-Bold="true" >: </asp:Label>
                                        <asp:Label ID="LblForceName" runat="server" SkinID="lblMand" Font-Bold="true" ForeColor="#ff6666"></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderWidth="0" CssClass="padding">
                                        <asp:Label ID="lblsfhq" runat="server" Width="110px" Text="HQ " SkinID="lblMand" Font-Bold="true" ></asp:Label>
                                        <asp:Label ID="hq" runat="server" Font-Bold="true" >: </asp:Label>
                                        <asp:Label ID="lblHQ" runat="server" SkinID="lblMand" Font-Bold="true"  ForeColor="#ff6666"></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderWidth="0" CssClass="padding">
                                        <asp:Label ID="lbldes" runat="server" Width="120px" Text="Designation " SkinID="lblMand" Font-Bold="true" ></asp:Label>
                                        <asp:Label ID="desig" runat="server" Font-Bold="true" >: </asp:Label>
                                        <asp:Label ID="lblDesig" runat="server" SkinID="lblMand" Font-Bold="true"  ForeColor="#ff6666"></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderWidth="0" CssClass="padding">
                                        <asp:Label ID="lblEmpHd" runat="server" Width="110px" Text="EMP Code " SkinID="lblMand" Font-Bold="true" ></asp:Label>
                                        <asp:Label ID="emp" runat="server" Font-Bold="true" >: </asp:Label>
                                        <asp:Label ID="lblEmp" runat="server" SkinID="lblMand" Font-Bold="true"  ForeColor="#ff6666"></asp:Label>
                                    </asp:TableCell>
                                </asp:TableRow>

                                <asp:TableRow HorizontalAlign="Left">
                                    <asp:TableCell BorderWidth="0" CssClass="padding">
                                        <asp:Label ID="lblDOJHd" Width="120px" runat="server" Text="DOJ " SkinID="lblMand" Font-Bold="true" ></asp:Label>
                                        <asp:Label ID="DOJ" runat="server" Font-Bold="true" >: </asp:Label>
                                        <asp:Label ID="lblDOJ" runat="server" SkinID="lblMand" Font-Bold="true"  ForeColor="#ff6666"></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderWidth="0" CssClass="padding">
                                        <asp:Label ID="lblAct_Date" Width="110px" runat="server" Text="Activity Date " SkinID="lblMand" Font-Bold="true" ></asp:Label>
                                        <asp:Label ID="ActDate" runat="server" Font-Bold="true" >: </asp:Label>
                                        <asp:Label ID="lblDate" runat="server" SkinID="lblMand" Font-Bold="true"  ForeColor="#ff6666"></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderWidth="0" CssClass="padding">
                                        <asp:Label ID="lblAct_Name" Width="120px" runat="server" Text="Activity Name " SkinID="lblMand" Font-Bold="true"></asp:Label>
                                        <asp:Label ID="ActName" runat="server" Font-Bold="true" >: </asp:Label>
                                        <asp:Label ID="lblActName" runat="server" SkinID="lblMand" Font-Bold="true"  ForeColor="#ff6666"></asp:Label>
                                    </asp:TableCell>
                                    <asp:TableCell BorderWidth="0" CssClass="padding">
                                        <asp:Label ID="lblDoc" runat="server" Width="110px" Text="Doctor Name " SkinID="lblMand" Font-Bold="true" ></asp:Label>
                                        <asp:Label ID="lbldscu" runat="server" Font-Bold="true" >: </asp:Label>
                                        <asp:Label ID="txtDoc" runat="server" SkinID="lblMand" Font-Bold="true"  ForeColor="#ff6666"></asp:Label>
                                    </asp:TableCell>
                                </asp:TableRow>

                            </asp:Table>
                        </center>


                    </div>

                   

                </center>
               
                <center>
                     <asp:Panel ID="pnlActivity" runat="server">
                   <%-- <div class="canvas_div_pdf" id="Target">
                        ffs
                    </div>--%>
                    <table class="tableStyle14" style="vertical-align: top">
                        <thead>
                            <tr>
                                <th>DCR Activity Status
                                </th>
                            </tr>
                        </thead>
                        <tbody>
                            <tr>
                                <td>
                                    <asp:Table ID="tblActivity_SingleDate" runat="server" BorderStyle="Solid" BorderWidth="1" GridLines="Both"
                                        Width="95%">
                                    </asp:Table>
                                </td>
                            </tr>
                        </tbody>
                    </table>
                    <%--</div>--%>
                     </asp:Panel>
                </center>

            </asp:Panel>
        </div>
    </form>
</body>
</html>
