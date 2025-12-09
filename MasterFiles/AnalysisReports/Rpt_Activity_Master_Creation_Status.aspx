<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Rpt_Activity_Master_Creation_Status.aspx.cs" Inherits="MasterFiles_AnalysisReports_Rpt_Activity_Master_Creation_Status" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>DCR Activity Status</title>
      <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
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
        #pnlNew
        {
            position: fixed;
            top: 40%;
            left: 30%;
            margin-top: -9em; /*set to a negative number 1/2 of your height*/
            margin-left: -15em; /*set to a negative number 1/2 of your width*/
        }
        .modalBackgroundNew
        {
            background-color: Black;
            filter: alpha(opacity=60);
            opacity: 0.6;
        }
        .modalPopupNew
        {
            background-color: #FFFFFF;
            width: 350px;
            border: 3px solid #0DA9D0;
            padding: 0;
        }
        .modalPopupNew .header
        {
            background-color: #2FBDF1;
            height: 20px;
            color: White;
            line-height: 20px;
            text-align: center;
            font-weight: bold;
            font-size: 14px;
            font-family: Verdana;
        }
        .modalPopupNew .body
        {
            min-height: 120px;
            line-height: 30px;
            text-align: center;
            font-weight: bold;
            padding: 5px;
        }
             .ddl
        {
            border:1px solid #1E90FF;
           border-radius:4px;
            margin:2px;
          font-size:11px;
         font-family:Calibri;
            
                      -webkit-appearance: none; 
        width:300px;
       background-image:url('css/download%20(2).png');
            background-position:88px;
            background-position:88px;
            background-repeat:no-repeat;
            text-indent: 0.01px;/*In Firefox*/
            
        }
    </style>

     <script type="text/javascript">
         $(document).ready(function () {
             //
             $(".btnLstDr").mouseover(function () {
                 $(this).css("color", "Fuchsia");
                 $(this).css("font-weight", "bolder");
                 $(this).css("font-size", "14px");
             });
             $(".btnLstDr").mouseout(function () {
                 $(this).css("color", "black");
                 $(this).css("font-weight", "normal");
                 $(this).css("font-size", "13px");
             });
             //
             $(".btnDrMt").mouseover(function () {
                 $(this).css("color", "blue");
                 $(this).css("font-weight", "bolder");
                 $(this).css("font-size", "14px");
             });
             $(".btnDrMt").mouseout(function () {
                 $(this).css("color", "Fuchsia");
                 $(this).css("font-weight", "normal");
                 $(this).css("font-size", "13px");
             });
             //
             $(".btnDrSn").mouseover(function () {
                 $(this).css("color", "red");
                 $(this).css("font-weight", "bolder");
                 $(this).css("font-size", "14px");
             });
             $(".btnDrSn").mouseout(function () {
                 $(this).css("color", "blue");
                 $(this).css("font-weight", "normal");
                 $(this).css("font-size", "13px");
             });
             //
             $(".btnDrMsd").mouseover(function () {
                 $(this).css("color", "Fuchsia");
                 $(this).css("font-weight", "bolder");
                 $(this).css("font-size", "14px");
             });
             $(".btnDrMsd").mouseout(function () {
                 $(this).css("color", "darkgreen");
                 $(this).css("font-weight", "normal");
                 $(this).css("font-size", "13px");
             });
             //
         });
    </script>


    <script type = "text/javascript">
        var popUpObj;
        function showModalPopUp(sf_code, FMonth, Fyear, Act_SlNo, Act_Name, sf_name, Act_Mode, div_code) {
            popUpObj = window.open("Rpt_Activity_Master_Creation_Status_Zoom.aspx?sf_code=" + sf_code + "&FMonth=" + FMonth + "&Fyear=" + Fyear + "&Act_SlNo=" + Act_SlNo + "&Act_Name=" + Act_Name + "&Act_Mode=" + Act_Mode + "&sf_name=" + sf_name + "&div_code=" + div_code,
            "_blank",
        "ModalPopUp_Level1," +
         "0," +
        "toolbar=no," +
        "scrollbars=1," +
        "location=no," +
        "statusbar=no," +
        "menubar=no," +
        "status=no," +
        "addressbar=no," +
        "resizable=yes," +
        "width=650," +
        "height=450," +
        "left = 0," +
        "top=0"
        );
            popUpObj.focus();

            $(popUpObj.document.body).ready(function () {
                var ImgSrc = "https://s3.postimg.org/h5u7rfuvn/08_spinner.gif"
                $(popUpObj1.document.body).append('<div><p style="color:blue;margin-top:10%;margin-left:40%;">Loading Please Wait....</p></div><div class="preload"> <img src="' + ImgSrc + '"  style=" width:310px; height: 300px;position: fixed;top: 20%;left: 30%;"  alt="" /></div>');
            });

            //LoadModalDiv();
        }
    </script>
        <script  type = "text/javascript">
            function callServerButtonEvent(sfcode, cmonth, cyear, Act_SlNo, mode) {
                document.getElementById('<%=hdnSf_Code.ClientID%>').value = sfcode;
            document.getElementById('<%=hdncyear.ClientID%>').value = cyear;
            document.getElementById('<%=hdncmonth.ClientID%>').value = cmonth;
            document.getElementById('<%=hdnAct_SlNo.ClientID%>').value = Act_SlNo;
            document.getElementById('<%=hdnmode.ClientID%>').value = mode;
            document.getElementById("btnExcelGrid").click();
            }
    </script>
      <script type="text/javascript">
         function callServerButtonEventDCSHC(sfcode, FMonth, Fyear, Act_SlNo, Act_Name, sf_name, Act_Mode) {
            document.getElementById('<%=hdnSf_Code.ClientID%>').value = sfcode;
            document.getElementById('<%=hdncyear.ClientID%>').value = Fyear;
                document.getElementById('<%=hdncmonth.ClientID%>').value = FMonth;
                document.getElementById('<%=hdnAct_SlNo.ClientID%>').value = Act_SlNo;
                document.getElementById('<%=hdnAct_Name.ClientID%>').value = Act_Name;
                document.getElementById('<%=hdnsf_name.ClientID%>').value = sf_name;
                document.getElementById('<%=hdnmode.ClientID%>').value = Act_Mode;
                document.getElementById("btnExcelGrid").click();
        }
    </script>
</head>
<body>
    <form id="form1" runat="server">
    <div>
       <asp:ScriptManager ID="ScriptManager1" runat="server">
        </asp:ScriptManager>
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
                                         OnClientClick="return PrintPanel();"  Visible="false"
                                         />
                                </td>
                                <td>
                                    <asp:Button ID="btnExcel" runat="server" Text="Excel" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                      
                                         />
                                </td>
                             
                                <td>
                                    <asp:Button ID="btnClose" runat="server" Text="Close" Font-Names="Verdana" Font-Size="10px"
                                        BorderColor="Black" BorderStyle="Solid" BorderWidth="1" Height="25px" Width="60px"
                                        OnClientClick="RefreshParent()"
                                        />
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
                    <asp:Label ID="LblForceName" runat="server" Font-Bold="True" Font-Names="Verdana"
                        Font-Size="9pt"></asp:Label>
                </div>
         
        </center>
        <br />
   <br />
       <center>
     
              <asp:Panel ID="Panel2" runat="server">
                
                        <asp:GridView ID="GrdFixation" runat="server" AlternatingRowStyle-CssClass="alt" 
                            AutoGenerateColumns="true" CssClass="mGrids" EmptyDataText="No Records Found" 
                            GridLines="Both" HorizontalAlign="Center"  BorderWidth="1"
                            OnRowCreated="GrdFixation_RowCreated" onrowdatabound="GrdFixation_RowDataBound" 
                            ShowHeader="False" Width="98%" Font-Names="calibri" Font-Size="Small">
                            <HeaderStyle Font-Bold="False" />
                            <PagerStyle CssClass="pgr" />
                            <SelectedRowStyle BackColor="BurlyWood" />
                            <AlternatingRowStyle CssClass="alt" />
                            <RowStyle HorizontalAlign="left" VerticalAlign="Middle" Font-Size="Small" Font-Names="calibri" />
                            <Columns>
                            </Columns>
                            <EmptyDataRowStyle BackColor="AliceBlue" BorderColor="Black" 
                                BorderStyle="Solid" BorderWidth="2" Font-Bold="True" ForeColor="Black" 
                                Height="5px" HorizontalAlign="Center" VerticalAlign="Middle" />
                        </asp:GridView>
                   
            </asp:Panel>
    </center>
        </asp:Panel>
                    <asp:HiddenField ID="hdnSf_Code" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hdncyear" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hdncmonth" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hdnAct_SlNo" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hdnmode" runat="server"></asp:HiddenField>
        <asp:HiddenField ID="hdnAct_Name" runat="server"></asp:HiddenField>
            <asp:HiddenField ID="hdnsf_name" runat="server"></asp:HiddenField>
           <asp:Button ID="btnExcelGrid" runat="server" Font-Names="Verdana" Font-Size="0.01px" BorderColor="White" BorderStyle="Solid" Width="0.01px" Height="0.01px" OnClick="btnExcelGrid_Click" />
    </div>
    </form>
</body>
</html>
