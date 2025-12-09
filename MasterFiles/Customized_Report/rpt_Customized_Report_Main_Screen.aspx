<%@ Page Language="C#" AutoEventWireup="true" CodeFile="rpt_Customized_Report_Main_Screen.aspx.cs"
    Inherits="MasterFiles_Customized_Report_rpt_Customized_Report_Main_Screen" %>

<%@ Register Assembly="AjaxControlToolkit" Namespace="AjaxControlToolkit" TagPrefix="asp" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Visit Details Field Report</title>
    <%--<link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />--%>

    <meta charset="utf-8">
    <meta http-equiv="X-UA-Compatible" content="IE=edge" />
    <meta name="description" content="" />
    <meta name="viewport" content="width=device-width, initial-scale=1" />
    <link href="//fonts.googleapis.com/css?family=Roboto:300,400,500,700,900&display=swap"
        rel="stylesheet" />
    <link rel="stylesheet" href="../../assets/css/font-awesome.min.css" />
    <link rel="stylesheet" href="../../assets/css/bootstrap.min.css" />
    <link rel="stylesheet" href="../../assets/css/style.css" />
    <link rel="stylesheet" href="../../assets/css/Calender_CheckBox.css" />

    <script type="text/javascript" language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>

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
        $("form1").live("submit", function () {
            ShowProgress();
        });
    </script>
    <script type="text/javascript" language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>


    <script type="text/javascript">

        $(document).live('load', function () {
            $('#GrdDoctor tr').each(function () {
                var vara = $(this).find('td').html();
                if (vara != null)
                    alert($(this).find('td').html());
            });
        });
    </script>
    <%--<link type="text/css" rel="stylesheet" href="../../css/repstyle.css" />--%>
    <style type="text/css">
        .gvHeader th {
            padding: 3px;
            background-color: #DDEECC;
            color: maroon;
            border: 1px solid #bbb;
        }

        .gvRow td {
            padding: 3px;
            background-color: #ffffff;
            border: 1px solid #bbb;
        }

        .gvAltRow td {
            padding: 3px;
            background-color: #f1f1f1;
            border: 1px solid #bbb;
        }

        .gvHeader th:first-child {
            display: none;
        }

        .gvRow td:first-child {
            display: none;
        }

        .gvAltRow td:first-child {
            display: none;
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

        td.stylespc {
            padding-bottom: 5px;
            padding-right: 5px;
        }
        /*Fixed Heading & Fixed Column-Begin*/
        .stickyFirstRow {
            position: sticky;
            position: -webkit-sticky;
            top: 0;
            z-index: 1;
            background: inherit;
            height: 100px;
            left:26px;
        }

        .stickySecondRow {
            position: sticky;
            position: -webkit-sticky;
            top: 99px;
            z-index: 1;
            background: inherit;
        }

        .stickyThirdRow {
            position: sticky;
            position: -webkit-sticky;
            top: 111px;
            z-index: 1;
            background: inherit;
        }

        .display-table3rowspan .table tr:first-child td:first-child {
            position: sticky;
            position: -webkit-sticky;
            top: 0;
            left: 0;
            z-index: 2;
        }

        .display-table3rowspan .table tr:nth-child(n+4) td:first-child, .display-table3rowspan .table tr:nth-child(n+4) td:nth-child(2),
        display-table3rowspan .table tr:nth-child(n+4) td:nth-child(3) {
            z-index: 0;
        }

        .stickyfirstdata {
            position: -webkit-sticky;
            position: sticky;
            left: 0;
            z-index: 1;
        }

        .display-table3rowspan .table tr:first-child td:nth-child(2) {
            position: sticky;
            position: -webkit-sticky;
            top: 0;
            left: 33px;
            background: inherit;
            z-index: 2;
            min-width: 255px;
        }

        .stickySeconddata {
            position: sticky;
            position: -webkit-sticky;
            z-index: 1;
            background: inherit;
            left: 26px;
        }

        .display-table3rowspan .table tr:first-child td:nth-child(3) {
            position: sticky;
            position: -webkit-sticky;
            top: 0;
            left: 275px;
            background: inherit;
            z-index: 2;
            min-width: 165px;
        }

        .stickyThirddata {
            position: sticky;
            position: -webkit-sticky;
            z-index: 1;
            background: inherit;
            left: 275px;
        }
        /*Fixed Heading & Fixed Column-End*/


        .modalPopup {
            background-color: #FFFFFF;
            width: 650px;
            border: 3px solid #0DA9D0;
            border-radius: 12px;
            padding: 0;
        }

            .modalPopup .header {
                background-color: #2FBDF1;
                height: 40px;
                color: White;
                line-height: 30px;
                text-align: center;
                font-weight: bold;
                border-top-left-radius: 6px;
                border-top-right-radius: 6px;
            }

            .modalPopup .footer {
                padding: 6px;
            }

            .modalPopup .yes, .modalPopup .no {
                height: 23px;
                color: White;
                line-height: 23px;
                text-align: center;
                font-weight: bold;
                cursor: pointer;
                border-radius: 4px;
            }

            .modalPopup .yes {
                background-color: #2FBDF1;
                border: 1px solid #0DA9D0;
            }

            .modalPopup .no {
                background-color: #9F9F9F;
                border: 1px solid #5C5C5C;
            }

        .display-table3rowspan .table tr:first-child, .display-table3rowspan .table tr:nth-child(2), .display-table3rowspan .table tr:nth-child(3) {
            border-bottom: 2px solid #dce2e8;
        }

        [type="checkbox"]:not(:checked), [type="checkbox"]:checked {
            position: unset !important;
        }
        #Panel2header {
            cursor: move;
        }
        #Panel3header {
            cursor: move;
        }
        /*.display-table3rowspan .table td {
            padding: 15px 5px;
        }*/
    </style>
    <script type="text/javascript">
        function PrintPanel() {
            var panel = document.getElementById("<%=pnlContents.ClientID %>");
            var printWindow = window.open('', '', '');
            printWindow.document.write('<html><head>');
			 printWindow.document.write('<style type = "text/css">table tr td{border:1px solid black;}</style>');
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
         //$(function () {
        //    $('#btnExcel').click(function () {
        //        var url = 'data:application/vnd.ms-excel,' + encodeURIComponent($('#pnlContents').html())
        //        location.href = url
        //        return false
        //    })
        //})
    </script>
    <script type="text/javascript" language="Javascript">
        function RefreshParent() {
            window.opener.document.getElementById('form1').click();
            window.close();
        }
    </script>
    <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>

    <script type="" language="javascript">


        function AddRow($x) {

            _tR = $x.parentNode.parentNode;
            _nTR = _tR.cloneNode(true);
            _tR.parentNode.appendChild(_nTR);
            clrNRw(_nTR)
        }

        function clrNRw($r) {
            for (var $rl = 0; $rl < $r.childNodes.length; $rl++) {
                $c = $r.childNodes[$rl];
                for (var $i = 0; $i < $c.childNodes.length; $i++) {
                    $o = $c.childNodes[$i];

                    if ($o.id != '' && $o.id != null) {
                        $s = $o.id.split('_');
                        $o.id = $s[0] + '_' + $r.rowIndex
                    }
                    if ($o.type == "checkbox") {
                        $o.checked = false;
                    }
                    else if ($o.tagName == 'SELECT') {
                        $o.selectedIndex = 0;
                    }
                    else if ($o.tagName == 'SPAN') {
                        $o.innerText = "";
                    }
                    else if ($o.value != null && $o.type != "button" && $o.type != "hidden") {
                        $o.value = "";

                    }
                    if ($o.pv != null) $o.pv = '';
                    if ($o.Pval != null) $o.Pval = '';
                }
            }
        }

        function Remove($x, $r, rCnt) {


            var tb = $r.parentNode;
            var Ttb = tb.parentNode

            if (Ttb.rows.length - 1 > rCnt) {
                tb.removeChild($r);
            }

            else
                clrNRw($r);

        }

        function RemoveRow($x, $r, rCnt) {


            var tb = $r.parentNode;
            var Ttb = tb.parentNode

            if (Ttb.rows.length - 1 > rCnt) {
                tb.removeChild($r);
            }

            else
                clrNRw($r);




            // alert(diff);



        }
    </script>
    <%--  <script type="text/javascript">
         function Search_Gridview(strKey) {
           
             var strData = strKey.value.toLowerCase().split();
             var tblData = document.getElementById("<%=GrdFixationMode.ClientID %>");
             var rowData;
             for (var i = 2; i < tblData.rows.length; i++) {
                 var value = $("#GrdFixationMode").find("tr:eq(1)").find("td:eq(1)").text();
               alert(value);
              rowData = tblData.rows[i].innerHTML;
               //  rowData = tblData.rows[0].cells[6].innerText;
               // alert("Header 1:" + tblData.rows[1].cells[2].innerHTML);
                 var styleDisplay = 'none';
                 for (var j = 0; j < strData.length; j++) {
                  
                     if (rowData.toLowerCase().indexOf(strData[j]) >= 0)
                         styleDisplay = '';
                     else {
                         styleDisplay = 'none';
                         break;
                     }
                 }
                 tblData.rows[i].style.display = styleDisplay;
             }
         }
             
        </script>--%>
   
    <script type="text/javascript">
        function Search_Gridview() {

            $('#tblfilter tr:gt(0)').each(function (event) {
                if ($(this).find("td:first").length > 0) {

                    var par = $(this).find('select.prod>option:checked').val();
                    alert(par);
                    var exp = $(this).find('select.prod2>option:checked').val();

                    var parname = $(this).find('select.prod>option:checked').text();


                    var firstColumn = $(this).find("td:eq(2) input[type='text']").val();


                    //if (typeof (secondColumn) != "undefined") {
                    //    var lengthOfSecondColumn = secondColumn.innerText;
                    //    var lengthOfFirstColumn = firstColumn.innerText;

                    //    alert(lengthOfFirstColumn + ' ' + lengthOfSecondColumn)

                    //if (lengthOfSecondColumn > 0) {

                    //    if (lengthOfFirstColumn < 1) {
                    //        alert('Please add value in first column');
                    //        event.preventDefault();
                    //    }
                    //}
                    //   }

                    //   var strData = firstColumn.toLowerCase().split();
                    var tblData = document.getElementById("<%=GrdFixationMode.ClientID %>");

                    var rowData;
                    var columnIndex = '';
                    var columnIndex1 = '';

                    <%--  var ddlparam = document.getElementById("<%=ddlpara.ClientID%>");
              var txtval = document.getElementById("<%=txtvalue.ClientID%>");

                    var gettext = ddlparam.options[ddlparam.selectedIndex].text;

                    var ddlexp = document.getElementById("<%=ddlexp.ClientID%>");
                  var getexp = ddlexp.options[ddlexp.selectedIndex].value;--%>

                    for (var w = 0, col; col = tblData.rows[1].cells[w]; w++) {
                        //var columnIndex = 0;
                        if (tblData.rows[1].cells[w].innerText == parname.toUpperCase()) {

                            //columnIndex++;
                            columnIndex = w + 7;
                            //  alert(parname.toUpperCase());

                            //break;
                        }
                    }

                    if (typeof (columnIndex) != "undefined") {
                        for (var i = 3; i < tblData.rows.length; i++) {
                            //var value = $("#GrdFixationMode").find("tr:eq(1)").find("td:eq(1)").text();
                            // alert(value);
                            //  var rowData2 = tblData.rows[i].cells[1].find;
                            // var trclass = $(this).closest('tr').attr('class');
                            //    alert(trclass);
                            //alert($(this).closest('tr').children('td:first').text());
                            //if ($(this).closest('tr:eq(i)').children('td:first').hasClass("stickyfirstdata"))
                            //if (tblData.rows[i].cells[0].classList.contains('stickyfirstdata'))   //.hasClass('stickyfirstdata'))
                            //{

                            //    columnIndex1 = columnIndex;

                            //}
                            //else
                            //{

                            //    columnIndex1 = columnIndex - 6;
                            //}


                            //alert(tblData.rows[i].cells[columnIndex].innerText);
                            //rowData = tblData.rows[i].cells[columnIndex].innerText;
                            rowData = tblData.rows[i].cells[columnIndex].innerText;
                            // alert(rowData);
                            // alert("Header 1:" + tblData.rows[1].cells[2].innerHTML);
                            var styleDisplay = 'none';

                            var num = parseInt(rowData, 10);
                            var num2 = parseInt(firstColumn, 10);
                            //   for (var j = 0; j < strData.length; j++) {
                            if (exp == "=") {
                                if (num == NaN) {
                                    styleDisplay = 'none';
                                }
                                else if (num == num2) {
                                    styleDisplay = '';
                                }
                                else {

                                    styleDisplay = 'none';

                                }
                            }
                            else if (exp == ">=") {


                                if (num == NaN) {
                                    styleDisplay = 'none';
                                }
                                else if (num >= num2) {
                                    styleDisplay = '';
                                }
                                else {
                                    styleDisplay = 'none';

                                }
                            }
                            else if (exp == "<=") {
                                //  if (rowData.replace(/\s/g, "") == "") {
                                if (num == NaN) {
                                    styleDisplay = 'none';
                                }
                                else if (num <= num2) {
                                    styleDisplay = '';
                                }
                                else {
                                    styleDisplay = 'none';

                                }
                            }
                            else if (exp == ">") {
                                if (num == NaN) {
                                    styleDisplay = 'none';
                                }
                                else if (num > num2) {
                                    styleDisplay = '';
                                }
                                else {
                                    styleDisplay = 'none';

                                }
                            }
                            else if (exp == "<") {
                                if (num == NaN) {
                                    styleDisplay = 'none';
                                }
                                else if (num < num2) {
                                    styleDisplay = '';
                                }
                                else {
                                    styleDisplay = 'none';

                                }
                            }
                            else if (exp == "emp") {
                                if (rowData.replace(/\s/g, "") == "") {
                                    styleDisplay = '';
                                }

                                else {
                                    styleDisplay = 'none';

                                }
                            }
                            else if (exp == "not") {
                                if (rowData.replace(/\s/g, "") != "") {
                                    styleDisplay = '';
                                }

                                else {
                                    styleDisplay = 'none';

                                }
                            }
                            // }
                            tblData.rows[i].style.display = styleDisplay;

                        }
                    }

                }
            })
            $find("ModalPopupExtender2").hide();
        }
    </script>
  
    <script src="https://ajax.googleapis.com/ajax/libs/jquery/2.1.1/jquery.min.js" type="text/javascript"></script>
      <script type="text/javascript">
          function Search_Gridview_New() {
              var rowCount = $('#tblfilter tr').length;
              if (rowCount == 2) {
                  var tblData = document.getElementById("<%=GrdFixationMode.ClientID %>");

                  var rowData;
                  var columnIndex = '';
                  var columnIndex1 = '';
                  var parexp = '';
                  var Parameter = document.getElementById('hdnparameter').value;
                 // alert(Parameter);
                  for (var i = 3; i < tblData.rows.length; i++) {
                      var check = 0;
                      $('#tblfilter tr:gt(0)').each(function (event) {
                          if ($(this).find("td:first").length > 0) {


                              var par = $(this).find('select.prod>option:checked').val();

                              var exp = $(this).find('select.prod2>option:checked').val();

                              var parname = $(this).find('select.prod>option:checked').text();


                              var firstColumn = $(this).find("td:eq(2) input[type='text']").val();

                              parexp = $(this).find('select.prod3>option:checked').text();


                              for (var w = 0, col; col = tblData.rows[1].cells[w]; w++) {
                                  //var columnIndex = 0;
                                  if (tblData.rows[1].cells[w].innerText == parname.toUpperCase()) {

                                      //columnIndex++;
                                      if (Parameter == 5) {
                                          columnIndex = w + 6;
                                      }
                                      else if (Parameter == 6) {
                                          columnIndex = w + 7;
                                      }
                                      else if (Parameter == 7) {
                                          columnIndex = w + 8;
                                      }
                                      else if (Parameter == 8) {
                                          columnIndex = w + 9;
                                      }
                                      else if (Parameter == 9) {
                                          columnIndex = w + 10;
                                      }
                                      else if (Parameter == 10) {
                                          columnIndex = w + 11;
                                      }
                                      else if (Parameter == 11) {
                                          columnIndex = w + 12;
                                      }
                                      else if (Parameter == 12) {
                                          columnIndex = w + 13;
                                      }
                                      //  alert(parname.toUpperCase());

                                      break;
                                  }
                              }

                              //  if (typeof (columnIndex) != "undefined") {


                              rowData = tblData.rows[i].cells[columnIndex].innerText;

                              var styleDisplay = 'none';

                              var num = parseInt(rowData, 10);
                              var num2 = parseInt(firstColumn, 10);
                              //   for (var j = 0; j < strData.length; j++) {
                              if (exp == "=") {
                                  if (num == NaN) {
                                      //   styleDisplay = 'none';
                                      // check = 0;
                                  }
                                  else if (num == num2) {
                                      //  styleDisplay = '';
                                      //check = 1;
                                      check = check + 1;
                                  }
                                  else {
                                      // check = 0;
                                      //   styleDisplay = 'none';

                                  }
                              }
                              else if (exp == ">=") {


                                  if (num == NaN) {
                                      // styleDisplay = 'none';
                                  }
                                  else if (num >= num2) {
                                      // styleDisplay = '';
                                      check = check + 1;
                                  }
                                  else {
                                      //  styleDisplay = 'none';

                                  }
                              }
                              else if (exp == "<=") {
                                  //  if (rowData.replace(/\s/g, "") == "") {
                                  if (num == NaN) {
                                      // styleDisplay = 'none';
                                  }
                                  else if (num <= num2) {
                                      // styleDisplay = '';
                                      check = check + 1;
                                  }
                                  else {
                                      // styleDisplay = 'none';

                                  }
                              }
                              else if (exp == ">") {
                                  if (num == NaN) {
                                      //  styleDisplay = 'none';
                                  }
                                  else if (num > num2) {
                                      //   styleDisplay = '';
                                      check = check + 1;
                                  }
                                  else {
                                      //   styleDisplay = 'none';

                                  }
                              }
                              else if (exp == "<") {
                                  if (num == NaN) {
                                      //  styleDisplay = 'none';
                                  }
                                  else if (num < num2) {
                                      //  styleDisplay = '';
                                      check = check + 1;
                                  }
                                  else {
                                      //  styleDisplay = 'none';

                                  }
                              }
                              else if (exp == "emp") {
                                  if (rowData.replace(/\s/g, "") == "") {
                                      //styleDisplay = '';
                                      check = check + 1;
                                  }

                                  else {
                                      //   styleDisplay = 'none';

                                  }
                              }
                              else if (exp == "not") {
                                  if (rowData.replace(/\s/g, "") != "") {
                                      //   styleDisplay = '';
                                      check = check + 1;
                                  }

                                  else {
                                      // styleDisplay = 'none';

                                  }
                              }
                              // }


                              // }
                              // }

                          }
                      })
                      if (parexp == "AND") {
                          //if (check == 1) {
                          if (check >= 1) {
                              styleDisplay = '';
                          }
                          else {
                              styleDisplay = 'none';
                          }
                      }
                      else {
                          if (check >= 1) {
                              styleDisplay = '';
                          }
                          else {
                              styleDisplay = 'none';
                          }
                      }
                      tblData.rows[i].style.display = styleDisplay;
                  }

              }

              else {
                  var tblData = document.getElementById("<%=GrdFixationMode.ClientID %>");

                  var rowData;
                  var columnIndex = '';
                  var columnIndex1 = '';
                  var parexp = '';
                  var Parameter = document.getElementById('hdnparameter').value;
                  for (var i = 3; i < tblData.rows.length; i++) {
                      var check = 0;
                      $('#tblfilter tr:gt(0)').each(function (event) {
                          if ($(this).find("td:first").length > 0) {


                              var par = $(this).find('select.prod>option:checked').val();

                              var exp = $(this).find('select.prod2>option:checked').val();

                              var parname = $(this).find('select.prod>option:checked').text();


                              var firstColumn = $(this).find("td:eq(2) input[type='text']").val();

                              parexp = $(this).find('select.prod3>option:checked').text();


                              for (var w = 0, col; col = tblData.rows[1].cells[w]; w++) {
                                  //var columnIndex = 0;
                                  if (tblData.rows[1].cells[w].innerText == parname.toUpperCase()) {

                                      //columnIndex++;
                                     // columnIndex = w + 7;
                                      //  alert(parname.toUpperCase());
                                      if (Parameter == 5) {
                                          columnIndex = w + 6;
                                      }
                                      else if (Parameter == 6) {
                                          columnIndex = w + 7;
                                      }
                                      else if (Parameter == 7) {
                                          columnIndex = w + 8;
                                      }
                                      else if (Parameter == 8) {
                                          columnIndex = w + 9;
                                      }
                                      else if (Parameter == 9) {
                                          columnIndex = w + 10;
                                      }
                                      else if (Parameter == 10) {
                                          columnIndex = w + 11;
                                      }
                                      else if (Parameter == 11) {
                                          columnIndex = w + 12;
                                      }
                                      else if (Parameter == 12) {
                                          columnIndex = w + 13;
                                      }
                                      break;
                                  }
                              }

                              //  if (typeof (columnIndex) != "undefined") {


                              rowData = tblData.rows[i].cells[columnIndex].innerText;

                              var styleDisplay = 'none';

                              var num = parseInt(rowData, 10);
                              var num2 = parseInt(firstColumn, 10);
                              //   for (var j = 0; j < strData.length; j++) {
                              if (exp == "=") {
                                  if (num == NaN) {
                                      //   styleDisplay = 'none';
                                      // check = 0;
                                  }
                                  else if (num == num2) {
                                      //  styleDisplay = '';
                                      //check = 1;
                                      check = check + 1;
                                  }
                                  else {
                                      // check = 0;
                                      //   styleDisplay = 'none';

                                  }
                              }
                              else if (exp == ">=") {


                                  if (num == NaN) {
                                      // styleDisplay = 'none';
                                  }
                                  else if (num >= num2) {
                                      // styleDisplay = '';
                                      check = check + 1;
                                  }
                                  else {
                                      //  styleDisplay = 'none';

                                  }
                              }
                              else if (exp == "<=") {
                                  //  if (rowData.replace(/\s/g, "") == "") {
                                  if (num == NaN) {
                                      // styleDisplay = 'none';
                                  }
                                  else if (num <= num2) {
                                      // styleDisplay = '';
                                      check = check + 1;
                                  }
                                  else {
                                      // styleDisplay = 'none';

                                  }
                              }
                              else if (exp == ">") {
                                  if (num == NaN) {
                                      //  styleDisplay = 'none';
                                  }
                                  else if (num > num2) {
                                      //   styleDisplay = '';
                                      check = check + 1;
                                  }
                                  else {
                                      //   styleDisplay = 'none';

                                  }
                              }
                              else if (exp == "<") {
                                  if (num == NaN) {
                                      //  styleDisplay = 'none';
                                  }
                                  else if (num < num2) {
                                      //  styleDisplay = '';
                                      check = check + 1;
                                  }
                                  else {
                                      //  styleDisplay = 'none';

                                  }
                              }
                              else if (exp == "emp") {
                                  if (rowData.replace(/\s/g, "") == "") {
                                      //styleDisplay = '';
                                      check = check + 1;
                                  }

                                  else {
                                      //   styleDisplay = 'none';

                                  }
                              }
                              else if (exp == "not") {
                                  if (rowData.replace(/\s/g, "") != "") {
                                      //   styleDisplay = '';
                                      check = check + 1;
                                  }

                                  else {
                                      // styleDisplay = 'none';

                                  }
                              }
                              // }


                              // }
                              // }

                          }
                      })
                      if (parexp == "AND") {
                          //if (check == 1) {
                          if (check > 1) {
                              styleDisplay = '';
                          }
                          else {
                              styleDisplay = 'none';
                          }
                      }
                      else {
                          if (check >= 1) {
                              styleDisplay = '';
                          }
                          else {
                              styleDisplay = 'none';
                          }
                      }
                      tblData.rows[i].style.display = styleDisplay;
                  }
         
         
              }
            $find("ModalPopupExtender2").hide();
        }
    </script>
    <script type="text/javascript">
        $(document).ready(function () {
            // MergeGridCells();
        });

        function MergeGridCells() {
            var dimension_cells = new Array();
            var dimension_col = null;

            var i = 1;
            var trclass = $(this).closest('td').attr('class');
            alert(trclass);
            // First, scan first row of headers for the "Dimensions" column.
            $("#GrdFixationMode").find('td.stickyFirstRow').each(function () {
                if ($(this).text() == '#') {
                    dimension_col = i;
                    alert(dimension_col);
                }
                i++;
            });

            // first_instance holds the first instance of identical td
            var first_instance = null;
            var rowspan = 1;
            // iterate through rows
            $("#GrdFixationMode").find('tr.parent-grid-row').each(function () {

                // find the td of the correct column (determined by the dimension_col set above)
                var dimension_td = $(this).find('td.parent-grid-column:nth-child(' + dimension_col + ')');

                if (first_instance == null) {
                    // must be the first row
                    first_instance = dimension_td;
                } else if (dimension_td.text() == first_instance.text()) {
                    // the current td is identical to the previous
                    // remove the current td
                    dimension_td.remove();
                    ++rowspan;
                    // increment the rowspan attribute of the first instance
                    first_instance.attr('rowspan', rowspan);
                } else {
                    // this cell is different from the last
                    first_instance = dimension_td;
                    rowspan = 1;
                }
            });
        }

    </script>
     <script type="text/javascript">
        function ModalHideFilter() {
            var tblData = document.getElementById("<%=GrdFixationMode.ClientID %>");
            for (var i = 3; i < tblData.rows.length; i++) {
                tblData.rows[i].style.display = '';
            }

            var tblfilter = document.getElementById("<%=tblfilter.ClientID %>");
            for (var i = 1; i < tblfilter.rows.length; i++) {
                //tblfilter.rows[i].style.display = '';
                tblfilter.rows[i].cells[0].children[0].value = "0"
                tblfilter.rows[i].cells[1].children[0].value = "0"
                tblfilter.rows[i].cells[2].children[0].value = ""
                
            }

            //document.getElementById("txtvalue").value = "0";
            //document.getElementById("ddlpara").value = "0";
            //document.getElementById("ddlexp").value = "0";
            $("#tblfilter").find("tr:gt(1)").remove();

            $find("ModalPopupExtender2").hide();

        }
    </script>
    <%--   <script type="text/javascript">
        function Search_Gridview(strKey) {
        
            var node = document.querySelector('[title="FW Days#1"]');
            alert(node);
            $("#<%=GrdFixationMode.ClientID%> tr:not(:nth-child(1)):not(:nth-child(2)):has(td)").hide();

        var iCounter = 0;
        //Get the search box value
        var sSearchTerm = $('#<%=txtvalue.ClientID%>').val();

        //if nothing is entered then show all the rows.
        if (sSearchTerm.length == 0) {
            $("#<%=GrdFixationMode.ClientID%> tr:has(td)").show();
            return false;
        }

        //Iterate through all the td.
            $("#<%=GrdFixationMode.ClientID%> tr:has(td:eq(2)").children().each(function () {
            var cellText = $(this).text().toLowerCase();
           // alert(cellText);
            //Check if data matches
            if (cellText.indexOf(sSearchTerm.toLowerCase()) >= 0) {
                $(this).parent().show();
                iCounter++;
                return true;
            }
        });
        if (iCounter == 0) {
           
        }
        e.preventDefault();
    
}
    </script>--%>

    <%--<script type="text/javascript">

        function Search_Gridview(strKey) {
        
            var txtKeyword = strKey.value.toLowerCase().split();
        var tblGrid = document.getElementById('<%= GrdFixationMode.ClientID %>');        
        var rows = tblGrid.rows;
        var i = 0, row, cell ;
        for (i = 2; i < rows.length; i++) {
            row = rows[i];
            var found = false;
            for (var j = 0; j < row.cells.length; j++) {
                cell = row.cells[j];
                if (cell.innerHTML.toUpperCase().indexOf(txtKeyword.value.toUpperCase()) >= 0) {
                    found = true;
                    break;
                }
            }
            if (!found) {
                row.style['display'] = 'none';

            }
            else {
                row.style.display = '';
            }
        }

        return false;
    }

</script>--%>
    
    <script type="text/javascript">
        //function tog(v) { return v ? 'addClass' : 'removeClass'; }
        //$(document).on('input', '.clearable', function () {
        //    $(this)[tog(this.value)]('x');
        //}).on('mousemove', '.x', function (e) {
        //    $(this)[tog(this.offsetWidth - 18 < e.clientX - this.getBoundingClientRect().left)]('onX');
        //}).on('touchstart click', '.onX', function (ev) {
        //    ev.preventDefault();
        //    $(this).removeClass('x onX').val('').change();
        //    Search_Gridview();
        //});
    </script>
</head>
<body style="overflow:auto;">
    <form id="form1" runat="server">
        <div>
            <asp:ToolkitScriptManager ID="ToolkitScriptManager1" runat="server">
            </asp:ToolkitScriptManager>
            <br />
              <asp:HiddenField ID="hdnparameter" runat="server" />
            <div class="row justify-content-center">
                <div class="col-lg-12">
                    <div class="row justify-content-center">
                        <div class="col-lg-2">
                            <br />
                            <br />
                            <div runat="server" id="divSettings" style="margin-left: 35px; cursor: pointer;">
                                <asp:ImageButton ID="settings" runat="server" ImageUrl="../../Images/cog.png" ToolTip="Show/Hide Grid Columns" Style="width: 30px; height: 30px; position: absolute;" />
                                <asp:Label ID="Label5" runat="server" Text="Show/Hide Columns" CssClass="label" Font-Size="14px" Style="margin-left: 32px; margin-top: 4px; height: 30px; display: inline-block; vertical-align: middle; font-weight: 401;"></asp:Label>
                            </div>
                        </div>
                        <div class="col-lg-2">
                            <br />
                            <br />
                            <div runat="server" id="divfilter" style="margin-left: 35px; cursor: pointer;">
                                <asp:ImageButton ID="Filter" runat="server" ImageUrl="~/Images/Filter.png" ToolTip="Filter" Style="width: 30px; height: 30px; position: absolute;" />
                                <asp:Label ID="Label6" runat="server" Text="Filter" CssClass="label" Font-Size="14px" Style="margin-left: 32px; margin-top: 4px; height: 30px; display: inline-block; vertical-align: middle; font-weight: 401;"></asp:Label>
                            </div>
                        </div>
                        <div class="col-lg-5">
                            <div align="center">
                                <br />
                                <asp:Label ID="lblHead" runat="server" Text="Visit Details for the month of " CssClass="reportheader"></asp:Label>
                                <br />
                                <asp:Label ID="LblForceName" runat="server" CssClass="label" Font-Size="18px"></asp:Label>
                            </div>
                        </div>
                        <div class="col-lg-3">
                            <br />
                            <table width="100%">
                                <tr>
                                    <td></td>
                                    <td align="right">
                                        <table>
                                            <tr>
                                                <td style="padding-right: 30px">
                                                    <asp:LinkButton ID="btnPrint" ToolTip="Print" runat="server" OnClientClick="return PrintPanel();">
                                                        <asp:Image ID="Image1" runat="server" ImageUrl="../../../assets/images/Printer.png" ToolTip="Print" Width="35px" Style="border-width: 0px;" />
                                                    </asp:LinkButton>
                                                    <asp:Label ID="Label2" runat="server" Text="Print" CssClass="label" Font-Size="14px"></asp:Label>
                                                </td>

                                                <td style="padding-right: 15px">
                                                    <asp:LinkButton ID="btnExcel" ToolTip="Excel" runat="server">
                                                        <asp:Image ID="Image2" runat="server" ImageUrl="../../../assets/images/Excel.png" ToolTip="Excel" Width="35px" Style="border-width: 0px;" />
                                                    </asp:LinkButton>
                                                    <asp:Label ID="Label3" runat="server" Text="Excel" CssClass="label" Font-Size="14px"></asp:Label>
                                                </td>

                                                <td>
                                                    <asp:LinkButton ID="btnPDF" ToolTip="Pdf" runat="server" Visible="false">
                                                        <asp:Image ID="Image3" runat="server" ImageUrl="../../../assets/images/pdf.png" ToolTip="Pdf" Width="35px" Style="border-width: 0px;" />
                                                    </asp:LinkButton>
                                                    <asp:Label ID="Label1" runat="server" Text="Pdf" CssClass="label" Font-Size="14px" Visible="false"></asp:Label>
                                                </td>

                                                <td style="padding-right: 40px">
                                                    <asp:LinkButton ID="btnClose" ToolTip="Close" runat="server" OnClientClick="RefreshParent()">
                                                        <asp:Image ID="Image4" runat="server" ImageUrl="../../../assets/images/Close.png" ToolTip="Close" Width="35px" Style="border-width: 0px;" />
                                                    </asp:LinkButton>
                                                    <asp:Label ID="Label4" runat="server" Text="Close" CssClass="label" Font-Size="14px"></asp:Label>
                                                </td>
                                            </tr>
                                        </table>
                                    </td>
                                </tr>
                            </table>
                        </div>
                    </div>
                </div>
                <br />
                <div class="container clearfix" style="max-width: 1350px;">
                    <div class="row justify-content-center">
                        <div class="col-lg-12">
                            <asp:Panel ID="pnlContents" runat="server">

                                <div class="display-table3rowspan clearfix">
                                    <asp:ModalPopupExtender ID="ModalPopupExtender1" runat="server" CancelControlID="btnCancel"
                                        PopupControlID="Panel2" TargetControlID="divSettings" BackgroundCssClass="modalBackgroundNew">
                                    </asp:ModalPopupExtender>
                                    <asp:Panel ID="Panel2" runat="server" CssClass="modalPopup" Width="350px" align="center" Style="display: none; height: auto;">
                                        <div class="header" id="Panel2header">
                                            Show/Hide Column
                                        </div>
                                        <div class="body">
                                            <asp:UpdatePanel ID="UpdatePanel1" runat="server">
                                                <ContentTemplate>
                                                    <div style="height: 250px; background-color: #f4f8fa; border: 1px solid Silver; overflow-y: scroll; color: #90a1ac; font-size: 14px; border-radius: 10px; border: 1px solid #d1e2ea; background-color: #f4f8fa; margin-top: 0px; text-align: left;">
                                                        <asp:TreeView ID="cblGridColumnList" ShowCheckBoxes="all" runat="server"></asp:TreeView>
                                                        <br />
                                                        <br />

                                                    </div>
                                                    <div class="w-100 designation-submit-button text-center clearfix">
                                                        <%--<asp:Button ID="btnSave" runat="server" Text="Save" CssClass="savebutton" />
                                                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="savebutton" />--%>
                                                        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="savebutton" OnClientClick="hideColumn()" />
                                                        <input type="button" id="btnCancel" onclick="ModalHide()" value="Cancel" class="savebutton" />
                                                    </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </asp:Panel>
                                    <br />


                                    <div class="table-responsive" style="scrollbar-width: thin; overflow-x: inherit">
                                        <asp:GridView ID="GrdFixationMode" runat="server" AlternatingRowStyle-CssClass="alt"
                                            AutoGenerateColumns="true" CssClass="table" EmptyDataText="No Records Found"
                                            GridLines="None" HorizontalAlign="Center" BorderWidth="0"
                                            OnRowCreated="GrdFixationMode_RowCreated" OnRowDataBound="GrdFixationMode_RowDataBound"
                                            ShowHeader="False" Width="100%">

                                            <Columns>
                                            </Columns>
                                            <EmptyDataRowStyle CssClass="no-result-area" />
                                        </asp:GridView>
                                    </div>
                                </div>

                            </asp:Panel>
                        </div>
                    </div>
                </div>
                <div class="container clearfix" style="max-width: 1350px;">
                    <div class="row justify-content-center">
                        <div class="col-lg-12">
                            <asp:Panel ID="Panel1" runat="server">

                                <div class="display-table3rowspan clearfix">
                                    <asp:ModalPopupExtender ID="ModalPopupExtender2" runat="server" CancelControlID="btnCancel"
                                        PopupControlID="Panel3" TargetControlID="divfilter" BackgroundCssClass="modalBackgroundNew">
                                    </asp:ModalPopupExtender>
                                    <asp:Panel ID="Panel3" runat="server" CssClass="modalPopup" Width="700px" align="center" Style="display: none; height: auto;">
                                        <div class="header" id="Panel3header">
                                            Filter
                                        </div>
                                        <div class="body">
                                            <asp:UpdatePanel ID="UpdatePanel2" runat="server">
                                                <ContentTemplate>
                                                    <div style="height: auto; background-color: #f4f8fa; border: 1px solid Silver; overflow: auto; color: #90a1ac; font-size: 14px; border-radius: 10px; border: 1px solid #d1e2ea; background-color: #f4f8fa; margin-top: 0px; text-align: left;">
                                                        <br />
                                                        <br />
                                                        <center>
                                                            <table cellpadding="5" style="border: 1px; border-collapse: collapse">
                                                                <tr>
                                                                    <td class="b" align="left" style="width: 100%; padding: 0;" id="td1">
                                                                        <table id="tblfilter" runat="server" style="border: 1px; border-collapse: collapse">
                                                                            <tr style="font-weight: bold; background-color: lightcyan; color: black">

                                                                                <td class="stylespc" align="center" width="300">
                                                                                    <b>Parameter</b>
                                                                                </td>
                                                                                <td class="stylespc" align="center" width="100">
                                                                                    <b>Expression</b>
                                                                                </td>
                                                                                <td class="stylespc" align="center" width="100">
                                                                                    <b>Value</b>
                                                                                </td>

                                                                                <td class="stylespc" align="center" width="100">
                                                                                    <b>Add</b>
                                                                                </td>
                                                                                <td class="stylespc" align="center" width="100">
                                                                                    <b>Remove</b>
                                                                                </td>
                                                                                <td class="stylespc" align="center" width="80">
                                                                                    <b>&</b>
                                                                                </td>
                                                                            </tr>

                                                                            <tr>


                                                                                <td class="stylespc">
                                                                                    <asp:DropDownList class="prod" ID="ddlpara" runat="server" Width="300" AutoPostBack="false" SkinID="ddlRequired" >
                                                                                        <%--     <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>--%>
                                                                                        <%--   <asp:ListItem Value="1" Text="FW Days"></asp:ListItem>
                                                                                        <asp:ListItem Value="2" Text="Listed Drs Met"></asp:ListItem>--%>
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                                <td class="stylespc">
                                                                                    <asp:DropDownList class="prod2" ID="ddlexp" runat="server" Width="100" AutoPostBack="false" SkinID="ddlRequired" onchange="onAllowTypeChange(this,'false','');">
                                                                                        <asp:ListItem Value="0" Text="--Select--"></asp:ListItem>
                                                                                        <asp:ListItem Value="=" Text="= Equal to"></asp:ListItem>
                                                                                        <asp:ListItem Value=">=" Text=">= Greater than or equal to"></asp:ListItem>
                                                                                        <asp:ListItem Value="<=" Text="<= Less than or equal to"></asp:ListItem>
                                                                                        <asp:ListItem Value=">" Text="> Greater than"></asp:ListItem>
                                                                                        <asp:ListItem Value="<" Text="< Less than"></asp:ListItem>
                                                                                        <asp:ListItem Value="emp" Text="Empty"></asp:ListItem>
                                                                                        <asp:ListItem Value="not" Text="Not Empty"></asp:ListItem>

                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                                <td class="stylespc">
                                                                                    <asp:TextBox ID="txtvalue" CssClass="txt" runat="server" SkinID="MandTxtBox" Width="80px"></asp:TextBox>

                                                                                </td>

                                                                                <td class="stylespc" align="center">
                                                                                    <input type="button" id="btnadd" value=" + " class='btnSave' onclick="AddRow(this)" />

                                                                                </td>
                                                                                <td class="stylespc" align="center">
                                                                                    <input type="button" value=" - " class='btnSave' onclick="RemoveRow(this, this.parentNode.parentNode, 1);" /></td>
                                                                                <td class="stylespc">
                                                                                    <asp:DropDownList class="prod3" ID="ddland" runat="server" Width="80" AutoPostBack="false" SkinID="ddlRequired">
                                                                                        <asp:ListItem Value="0" Text="AND"></asp:ListItem>
                                                                                        <asp:ListItem Value="1" Text="OR"></asp:ListItem>
                                                                                        <%-- <asp:ListItem Value="2" Text="Listed Drs Met"></asp:ListItem>--%>
                                                                                    </asp:DropDownList>
                                                                                </td>
                                                                            </tr>

                                                                        </table>
                                                        </center>
                                                        <br />
                                                        <br />
                                                        <div class="w-100 designation-submit-button text-center clearfix">
                                                            <%--<asp:Button ID="btnSave" runat="server" Text="Save" CssClass="savebutton" />
                                                            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="savebutton" />--%>
                                                            <input type="button" id="btnFilter" value="Save" class="savebutton" onclick="Search_Gridview_New()" />
                                                            <input type="button" id="btnFCancel" onclick="ModalHideFilter()" value="Close" class="savebutton" />
                                                        </div>
                                                    </div>
                                                </ContentTemplate>
                                            </asp:UpdatePanel>
                                        </div>
                                    </asp:Panel>
                                    <br />


                                    <div class="table-responsive" style="scrollbar-width: thin; overflow-x: inherit">
                                    </div>
                                </div>

                            </asp:Panel>
                        </div>
                    </div>
                </div>
                <br />
                <br />
            </div>
            <script type="text/javascript">
                if ('<%= Session["Div_color"]!= null%>' == 'False') {
                    document.body.style.backgroundColor = '#e8ebec';
                } else {
                    document.body.style.backgroundColor = '<%= Session["Div_color"] %>'
                }
            </script>
            <script type="text/javascript" src="//ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
            <script type="text/javascript" src="../../JScript/CustomizedReport/CustomziedReportMain_2.js"></script>
              <script src="../../JScript/CustomizedReport/table2excel.js" type="text/javascript"></script>
            <script type="text/javascript">
              
                function FrameDownload() {
                    $("[id*=GrdFixationMode]").table2excel({
                        filename: document.title+".xls"
                    });
                }
				$(function () {
                    $('#btnExcel').click(function () {
                        $("[id*=GrdFixationMode]").table2excel({
                            filename: document.title + ".xls"
                        });
                    })
                })
            </script>
    </form>
</body>
</html>
