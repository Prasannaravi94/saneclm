<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Listed_Dr_Ccl_Approval_Change.aspx.cs" Inherits="MasterFiles_Options_MR_ListedDoctor_Listed_Dr_Ccl_Approval_Change" %>
 

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script src="../../../JsFiles/common_form_1.js" type="text/javascript"></script>
    <!--<script src="../../JsFiles/Listed_Dr_Ccl.js" type="text/javascript"></script>-->
    <link type="text/css" rel="stylesheet" href="../../../css/common_form_1.css" />
    <title>Doctor Details</title>

    <!--add row-->

      <link rel="stylesheet"
    href="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/css/select2.min.css"
    integrity="sha512-nMNlpuaDPrqlEls3IX/Q56H36qvBASwb3ipuo3MxeWbsQB1881ox0cRv7UPTgBlriqoynt35KjEwgGUeUXIPnw=="
    crossorigin="anonymous" referrerpolicy="no-referrer" />
         <link rel="stylesheet"
    href="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.2/css/bootstrap-grid.min.css"
    integrity="sha512-ZuRTqfQ3jNAKvJskDAU/hxbX1w25g41bANOVd1Co6GahIe2XjM6uVZ9dh0Nt3KFCOA061amfF2VeL60aJXdwwQ=="
    crossorigin="anonymous" referrerpolicy="no-referrer" />

    <script src="https://cdnjs.cloudflare.com/ajax/libs/jquery/3.7.1/jquery.min.js"
            integrity="sha512-v2CJ7UaYy4JwqLDIrZUI/4hqeoQieOmAZNXBeQyjo21dadnwR+8ZaIJVT8EE2iyI61OV8e6M8PP2/4hpQINQ/g=="
            crossorigin="anonymous" referrerpolicy="no-referrer"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.13/js/select2.min.js"
            integrity="sha512-2ImtlRlf2VVmiGZsjm9bEyhjGW4dU7B6TNwh/hx/iSByxNENtj3WVE6o/9Lj4TJeVXPi4bnOIMXFIJJAeufa0A=="
            crossorigin="anonymous" referrerpolicy="no-referrer"></script>
    <script src="https://cdnjs.cloudflare.com/ajax/libs/bootstrap/5.3.2/js/bootstrap.min.js"
            integrity="sha512-WW8/jxkELe2CAiE4LvQfwm1rajOS8PHasCCx+knHG0gBHt8EXxS6T6tJRTGuDQVnluuAvMxWF4j8SNFDKceLFg=="
            crossorigin="anonymous" referrerpolicy="no-referrer"></script>
        
    <!--add row-->
    <style>
        .Grid th
        {
            color: #fff;
            background-color: #3AC0F2;
        }
        /* CSS to change the GridLines color */
        .Grid, .Grid th, .Grid td
        {
            border:1px solid #808080;
        }
        .buttonblack {
            width: 100px;
            height: 32px;
            border-radius: 8px;
            /*background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);*/
            background-color:black;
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
       .buttongreen {
        width: 100px;
        height: 32px;
        border-radius: 8px;
        /*background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);*/
        background-color: green;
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
    .buttonorange {
        width: 100px;
        height: 32px;
        border-radius: 8px;
        /*background-image: linear-gradient(to top, #0077ff 0%, #28b5e0 100%);*/
        background-color: orangered;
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
   
    <script type="text/javascript" src="../../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../../JsFiles/jquery-1.10.1.js"></script>
    <script type="text/javascript">
        var tempScrollLeft;
        window.addEventListener('scroll', function () {
            tempScrollLeft = $(window).scrollLeft();
        });
        $(document).ready(function () {
            //   $('input:text:first').focus();
            $('input:checkbox').click(function (e) {
                $(window).scrollLeft(tempScrollLeft);
            });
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
    <script type="text/javascript">
        function SelectAllCheckboxes(chk, selector) {
            $('#<%=grdprodpromo2.ClientID%>').find(selector + " input:checkbox").each(function () {
                $(this).prop("checked", $(chk).prop("checked"));
            });
        }
    </script>
 
    <script type="text/javascript">
        $(document).on("click", ".textSelector", function () {

            $(this).removeClass("textSelector");
            $(this).addClass("check");

            var row = $(this).closest("tr");
            var inputList = row.find("input[type=checkbox]");


            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                inputList[i].checked = true;
            }
        });

        $(document).on("click", ".check", function () {

            $(this).removeClass("check");
            $(this).addClass("textSelector");

            var row = $(this).closest("tr");
            var inputList = row.find("input[type=checkbox]");



            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                inputList[i].checked = false;
            }
        });

    </script>
    <script type="text/javascript">
        $(document).on("click", ".textHQ", function () {
            $(this).removeClass("textHQ");
            $(this).addClass("check");

            var row = $(this).closest("tr");
            var inputList = row.find("input[type=checkbox]");


            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                inputList[i].checked = true;
            }
        });

        $(document).on("click", ".check", function () {

            $(this).removeClass("check");
            $(this).addClass("textHQ");

            var row = $(this).closest("tr");
            var inputList = row.find("input[type=checkbox]");



            for (var i = 0; i < inputList.length; i++) {
                //Get the Cell To find out ColumnIndex
                var row = inputList[i].parentNode.parentNode;
                inputList[i].checked = false;
            }
        });

    </script>
     
    <link href="../../../assets/css/select2.min.css" rel="stylesheet" />
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <script type="text/javascript">
        $(document).ready(function () {
            $(".custom-select2").select2();
        });
    </script>
  <script type="text/javascript">
        $(document).ready(function () {

            $("table input, label, span").keyup(function (index) {
                var id = this.id;
                //alert(id)
                var spl1 = id.split('_')
                spl1_no = spl1[1].replace('ctl', '')

                
                pric = 'grdprodpromo2_ctl' + spl1_no + '_lblprice';
                pricval = $("[id*='" + pric + "']").text();
                if (pricval == null || pricval == '') { pricval = '0'; }
                
                //grdprodpromo2_ctl04_lblprice

                str1 = 'grdprodpromo2_ctl' + spl1_no + '_opnsal';
                str1 = $("[id*='" + str1 + "']").val();
                str2 = 'grdprodpromo2_ctl' + spl1_no + '_recsal';
                str2 = $("[id*='" + str2 + "']").val();
                if (str1 == null || str1 == '') { str1 = '0'; }
                if (str2 == null || str2 == '') { str2 = '0'; }
                var tot1 = parseFloat(str1) + parseFloat(str2);
                str3 = 'grdprodpromo2_ctl' + spl1_no + '_stocksal';
                $("[id*='" + str3 + "']").text(tot1);
                var tot_stock_sal = tot1;

                str4 = 'grdprodpromo2_ctl' + spl1_no + '_opnfree';
                str4 = $("[id*='" + str4 + "']").val();
                str5 = 'grdprodpromo2_ctl' + spl1_no + '_recfree';
                str5 = $("[id*='" + str5 + "']").val();
                if (str4 == null || str4 == '') { str4 = '0'; }
                if (str5 == null || str5 == '') { str5 = '0'; }
                var tot2 = parseFloat(str4) + parseFloat(str5);
                str6 = 'grdprodpromo2_ctl' + spl1_no + '_stockfree';
                $("[id*='" + str6 + "']").text(tot2);
                var tot_stock_free = tot2;


                str7 = 'grdprodpromo2_ctl' + spl1_no + '_salqty';
                str7 = $("[id*='" + str7 + "']").val();
                str8 = 'grdprodpromo2_ctl' + spl1_no + '_freeqty';
                str8 = $("[id*='" + str8 + "']").val();
                if (str7 == null || str7 == '') { str7 = '0'; }
                if (str8 == null || str8 == '') { str8 = '0'; }

                var sal_mon = str7;
                var sal_free = str8;


                sal_monval = (parseFloat(pricval) * parseFloat(sal_mon)).toFixed(2);
                sal_freeval = (parseFloat(pricval) * parseFloat(sal_free)).toFixed(2);

                sal_monvalstr = 'grdprodpromo2_ctl' + spl1_no + '_salvalue';
                $("[id*='" + sal_monvalstr + "']").text(sal_monval);

                sal_freevalstr = 'grdprodpromo2_ctl' + spl1_no + '_freevalue';
                $("[id*='" + sal_freevalstr + "']").text(sal_freeval);



                var tot_bal_stock = parseFloat(tot_stock_sal) - parseFloat(sal_mon);
                strbalstock = 'grdprodpromo2_ctl' + spl1_no + '_balstocksal';
                $("[id*='" + strbalstock + "']").text(tot_bal_stock);
                var strbalstockval = tot_bal_stock

                var tot_bal_free = parseFloat(tot_stock_free) - parseFloat(sal_free);
                strbalfree = 'grdprodpromo2_ctl' + spl1_no + '_balstockfree';
                $("[id*='" + strbalfree + "']").text(tot_bal_free);
                var strbalfreeval = tot_bal_free


                str9 = 'grdprodpromo2_ctl' + spl1_no + '_stocktransitsal';
                str9 = $("[id*='" + str9 + "']").val();
                str10 = 'grdprodpromo2_ctl' + spl1_no + '_stocktransitfree';
                str10 = $("[id*='" + str10 + "']").val();
                if (str9 == null || str9 == '') { str9 = '0'; }
                if (str10 == null || str10 == '') { str10 = '0'; }


                var clostk = parseFloat(strbalstockval) + parseFloat(str9);
                var clofree = parseFloat(strbalfreeval) + parseFloat(str10);
                clostkstr = 'grdprodpromo2_ctl' + spl1_no + '_clostocksal';
                $("[id*='" + clostkstr + "']").text(clostk);
                clofreestr = 'grdprodpromo2_ctl' + spl1_no + '_clostockfree';
                $("[id*='" + clofreestr + "']").text(clofree);

                clostkval = (parseFloat(pricval) * parseFloat(clostk)).toFixed(2);
                clofreeval = (parseFloat(pricval) * parseFloat(clofree)).toFixed(2);

                closalvalstr = 'grdprodpromo2_ctl' + spl1_no + '_clostocksalval';
                $("[id*='" + closalvalstr + "']").text(clostkval);

                clofreevalstr = 'grdprodpromo2_ctl' + spl1_no + '_clostockfreeval';
                $("[id*='" + clofreevalstr + "']").text(clofreeval);
                setbottomvalue(spl1[0]);
                 
            });
        });
       
        function setbottomvalue($x)
        {
            var v1 = 0, v2 = 0, v3 = 0, v4 = 0, v5 = 0, v6 = 0, v7 = 0, v8 = 0, v9 = 0, v10 = 0, v11 = 0, v12 = 0, v13 = 0, v14 = 0, v15 = 0, v16 = 0, v17 = 0, v18 = 0;
            var cnt = 1;
            var prolen = '<%=prolen%>'
            var rval = $('#hprolen').val();
            rval = parseFloat(rval) + 1;
            ///alert(rval);
            //$('#' + $x).find('input:text').each(function () {
            $('#' + $x).find('input, label, span').each(function () {
                var id1 = this.id;
                //alert(id1)
                var splstr2 = id1.split('_');
                if (parseInt(rval) != parseInt(cnt))
                {
                    if (splstr2[2] == 'opnsal')
                    {
                        if ($(this).val() != '' && $(this).val() != null)
                        {
                            v1 = parseFloat(v1) + parseFloat($(this).val())
                        }
                        //if (cnt > 1) { return false }
                    }
                    if (splstr2[2] == 'opnfree') {
                        if ($(this).val() != '' && $(this).val() != null) {
                            v2 = parseFloat(v2) + parseFloat($(this).val())
                        }
                    }
                    if (splstr2[2] == 'recsal') {
                        if ($(this).val() != '' && $(this).val() != null) {
                            v3 = parseFloat(v3) + parseFloat($(this).val())
                        }
                    }
                    if (splstr2[2] == 'recfree') {
                        if ($(this).val() != '' && $(this).val() != null) {
                            v4 = parseFloat(v4) + parseFloat($(this).val())
                        }
                    }
                    if (splstr2[2] == 'stocksal') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v5 = parseFloat(v5) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'stockfree') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v6 = parseFloat(v6) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'salqty') {
                        if ($(this).val() != '' && $(this).val() != null) {
                            v7 = parseFloat(v7) + parseFloat($(this).val())
                        }
                    }
                    if (splstr2[2] == 'freeqty') {
                        if ($(this).val() != '' && $(this).val() != null) {
                            v8 = parseFloat(v8) + parseFloat($(this).val())
                        }
                    }
                    if (splstr2[2] == 'salvalue') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v9 = parseFloat(v9) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'freevalue') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v10 = parseFloat(v10) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'balstocksal') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v11 = parseFloat(v11) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'balstockfree') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v12 = parseFloat(v12) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'stocktransitsal') {
                        if ($(this).val() != '' && $(this).val() != null) {
                            v13 = parseFloat(v13) + parseFloat($(this).val())
                        }
                    }
                    if (splstr2[2] == 'stocktransitfree') {
                        if ($(this).val() != '' && $(this).val() != null) {
                            v14 = parseFloat(v14) + parseFloat($(this).val())
                        }
                    }
                    if (splstr2[2] == 'clostocksal') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v15 = parseFloat(v15) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'clostockfree') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v16 = parseFloat(v16) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'clostocksalval') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v17 = parseFloat(v17) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'clostockfreeval') {
                        if ($(this).text() != '' && $(this).text() != null) {
                            v18 = parseFloat(v18) + parseFloat($(this).text())
                        }
                    }
                    if (splstr2[2] == 'detshortdtstock') {
                        cnt = parseInt(cnt) + 1;
                    }
                }
                else
                {
                    if (splstr2[2] == 'opnsal') {
                        $(this).val(v1);
                    }
                    if (splstr2[2] == 'opnfree') {
                        $(this).val(v2);
                    }
                    if (splstr2[2] == 'recsal') {
                        $(this).val(v3);
                    }
                    if (splstr2[2] == 'recfree') {
                        $(this).val(v4);
                    }
                    if (splstr2[2] == 'stocksal') {
                        $(this).text(v5)
                    }
                    if (splstr2[2] == 'stockfree') {
                        $(this).text(v6)
                    }
                    if (splstr2[2] == 'salqty') {
                        $(this).val(v7);
                    }
                    if (splstr2[2] == 'freeqty') {
                        $(this).val(v8);
                    }
                    if (splstr2[2] == 'salvalue') {
                        $(this).text(v9);
                    }
                    if (splstr2[2] == 'freevalue') {
                        $(this).text(v10);
                    }
                    if (splstr2[2] == 'balstocksal') {
                        $(this).text(v11);
                    }
                    if (splstr2[2] == 'balstockfree') {
                        $(this).text(v12);
                    }
                    if (splstr2[2] == 'stocktransitsal') {
                        $(this).val(v13);
                    }
                    if (splstr2[2] == 'stocktransitfree') {
                        $(this).val(v14);
                    }
                    if (splstr2[2] == 'clostocksal') {
                        $(this).text(v15);
                    }
                    if (splstr2[2] == 'clostockfree') {
                        $(this).text(v16);
                    }
                    if (splstr2[2] == 'clostocksalval') {
                        $(this).text(v17);
                    }
                    if (splstr2[2] == 'clostockfreeval') {
                        $(this).text(v18);
                    }
                }
            });
        }
    </script>
</head>
<body style="overflow-x:scroll">
    <form id="form1" runat="server">
        <div>
             <div id="Divid" runat="server"></div>
            <div class="home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-10">
                         
                <div  align=center  >
                    
                    <table style="width:90%;border-collapse:collapse;" border="1"> 
                        <tr style="background-color: #005800;" height="30"><td colspan="4" align="center" class="Spn2"><font color="white">Existing Doctor Details</font></td></tr>
                    <tr height="25">
                        <td class="Spn2" style="width:20%">Doctor Name</td>
                        <td  style="width:25%"><span class="Spn2"><%=pdocnm%></span>

                            <asp:HiddenField ID="hdiv" runat="server" />
                                    <asp:HiddenField ID="hfledid" runat="server" />
                                    <asp:HiddenField ID="hsf" runat="server" />
                                    <asp:HiddenField ID="hsf_name" runat="server" />
                                    <asp:HiddenField ID="hprolen" runat="server" />
                                    <asp:HiddenField ID="hpstate" runat="server" />
                                    <asp:HiddenField ID="hRowSln" runat="server" />
                                    <asp:HiddenField ID="hexists" runat="server" />
                                    <asp:HiddenField ID="hdoc" runat="server" />
                        </td>

                        <td class="Spn2" style="width:20%">Address</td>
                        <td style="width:25%"><span class="Spn2"><%=pdocaddr%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Phone No</td>
                        <td><span class="Spn2"><%=pphno%></span></td>

                        <td class="Spn2">Email</td>
                        <td><span class="Spn2"><%=pemail%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">DOB</td>
                        <td><span class="Spn2"><%=pdob%></span></td>

                        <td class="Spn2">DOW</td>
                        <td><span class="Spn2"><%=pdow%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Degree / Qualificaton</td>
                        <td><span class="Spn2"><%=pqua%></span></td>

                        <td class="Spn2">Speciality</td>
                        <td><span class="Spn2"><%=pspec%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Category</td>
                        <td><span class="Spn2"><%=pcat%></span></td>

                        <td class="Spn2">Territory</td>
                        <td><span class="Spn2"><%=pter%></span></td>
                    </tr>
                     <tr height="25">
                        <td class="Spn2">Class</td>
                        <td><span class="Spn2"><%=pclass%></span></td>
                         <td class="Spn2">Gender</td>
                        <td><span class="Spn2"><%=pgender%></span></td>
                     </tr>
                         <tr height="25">
                        <td class="Spn2">Age Group</td>
                        <td><span class="Spn2"><%=pagegroup%></span></td>
                     </tr>
                        <tr><td colspan="4">&nbsp;</td></tr>
                        <tr>
                            <td colspan="2" valign="top">
                                <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr>
                                            <td style="background-color:#3AC0F2" class="Spn2">Products Promoted</td>
                                        </tr>
                                        <tr>
                                            <td>

                                        <asp:GridView ID="grdprodpromo1" runat="server" Width="70%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowDataBound="grdprodpromo1_RowDataBound"
                                        GridLines="None" CssClass="Grid"  EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="true">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" Height="50px" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt Spn2"></AlternatingRowStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Products Promoted">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblprodprom" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Priority">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpriority" runat="server" CssClass="Spn2" Text='<%# Bind("No_Of_Priority") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        </asp:GridView>
                                                </td>
                                        </tr>
                                        </table>
                            </td>
                            <td colspan="2" valign="top">
                                
                                         <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr>
                                                <td style="background-color:#3AC0F2" class="Spn2">Product Prescribed Count</td>
                                            </tr>
                                            <tr>
                                                <td class="Spn2"><%=prescnt %></td>
                                            </tr>
                                        </table><br />
                                        <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr >
                                                <td style="background-color:#3AC0F2" class="Spn2">Product Prescribed</td>
                                            </tr>
                                             <tr>
                                            <td>

                                        <asp:GridView ID="grdprodprescribe" runat="server" Width="70%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowDataBound="grdprodprescribe_RowDataBound"
                                        GridLines="None" CssClass="Grid"  EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="true">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" Height="50px" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Products">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblprodprescribe" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                        </Columns>
                                        </asp:GridView>
                                                </td>
                                        </tr>
                                        </table><br />
                                    
                            </td>
                        </tr>
                        <tr height="50px">
                            <td class="Spn2" colspan="4">Remarks : - <%=prem %></td>
                        </tr>
                </table>
                </div>
                  


                        <div  align=center  >
                    
                    <table style="width:90%;border-collapse:collapse;" border="1"> 
                        <tr style="background-color: #005800;" height="30"><td colspan="4" align="center" class="Spn2"><font color="white">Proposed Doctor Details</font></td></tr>
                    <tr height="25">
                        <td class="Spn2" style="width:20%">Doctor Name</td>
                        <td  style="width:25%"><span class="Spn2"><%=pdocnm_pro%></span>
                        </td>

                        <td class="Spn2" style="width:20%">Address</td>
                        <td style="width:25%"><span class="Spn2"><%=pdocaddr_pro%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Phone No</td>
                        <td><span class="Spn2"><%=pphno_pro%></span></td>

                        <td class="Spn2">Email</td>
                        <td><span class="Spn2"><%=pemail_pro%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">DOB</td>
                        <td><span class="Spn2"><%=pdob_pro%></span></td>

                        <td class="Spn2">DOW</td>
                        <td><span class="Spn2"><%=pdow_pro%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Degree / Qualificaton</td>
                        <td><span class="Spn2"><%=pqua_pro%></span></td>

                        <td class="Spn2">Speciality</td>
                        <td><span class="Spn2"><%=pspec_pro%></span></td>
                    </tr>
                    <tr height="25">
                        <td class="Spn2">Category</td>
                        <td><span class="Spn2"><%=pcat_pro%></span></td>

                        <td class="Spn2">Territory</td>
                        <td><span class="Spn2"><%=pter_pro%></span></td>
                    </tr>
                     <tr height="25">
                        <td class="Spn2">Class</td>
                        <td><span class="Spn2"><%=pclass_pro%></span></td>
                      <td class="Spn2">Gender</td>
                        <td><span class="Spn2"><%=pgender_pro%></span></td>
                     </tr>
                         <tr height="25">
                        <td class="Spn2">Age Group</td>
                        <td><span class="Spn2"><%=pagegroup_pro%></span></td>
                     </tr>
                        <tr><td colspan="4">&nbsp;</td></tr>
                        <tr>
                            <td colspan="2" valign="top">
                                <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr>
                                            <td style="background-color:#3AC0F2" class="Spn2">Products Promoted</td>
                                        </tr>
                                        <tr>
                                            <td>

                                        <asp:GridView ID="grdprodpromo1_pro" runat="server" Width="70%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowDataBound="grdprodpromo1_pro_RowDataBound"
                                        GridLines="None" CssClass="Grid"  EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="true">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" Height="50px" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt Spn2"></AlternatingRowStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Products Promoted">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblprodprom_pro" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Priority">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpriority_pro" runat="server" CssClass="Spn2" Text='<%# Bind("No_Of_Priority") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                        </Columns>
                                        </asp:GridView>
                                                </td>
                                        </tr>
                                        </table>
                            </td>
                            <td colspan="2" valign="top">
                                
                                         <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr>
                                                <td style="background-color:#3AC0F2" class="Spn2">Product Prescribed Count</td>
                                            </tr>
                                            <tr>
                                                <td class="Spn2"><%=prescnt_pro %></td>
                                            </tr>
                                        </table><br />
                                        <table border="1" align="center" style="text-align:center;width:90%;border-collapse:collapse">
                                        <tr >
                                                <td style="background-color:#3AC0F2" class="Spn2">Product Prescribed</td>
                                            </tr>
                                             <tr>
                                            <td>

                                        <asp:GridView ID="grdprodprescribe_pro" runat="server" Width="70%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowDataBound="grdprodprescribe_pro_RowDataBound"
                                        GridLines="None" CssClass="Grid"  EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="true">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" Height="50px" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField  ItemStyle-HorizontalAlign="Left" HeaderStyle-CssClass="Spn2" HeaderText="Products">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblprodprescribe_pro" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name") %>' ></asp:Label>
                                                             </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                        </Columns>
                                        </asp:GridView>
                                                </td>
                                        </tr>
                                        </table><br />
                                    
                            </td>
                        </tr>
                        <tr height="50px">
                            <td class="Spn2" colspan="4">Remarks : - <%=prem_pro %></td>
                        </tr>
                </table>
                </div>

                <br /> 
                <center>
                <div id="iddocdet" runat="server" class="table-responsive" style="overflow:inherit; scrollbar-width: thin;border: 1px solid black;width:90%"  visible="true"><br />
                    <div class="col-lg-10"><br />
                        <table>
                            <tr height="30px">
                                <td><asp:Button ID="btnhistory" runat="server"   Text="History" CssClass="buttonblack" OnClientClick="return validhistory()" /></td>
                                <td colspan="5" align="center"><font size="4" class="Spn2"><b>Proposed Doctor Details</b></font></td>
                            </tr>
                            <tr>
                                <td>&nbsp;</td>
                            </tr>
                            <tr height="50px"><td>
                                <asp:Label ID="lbldocname" runat="server" CssClass="Spn2" Text="Doctor Name *"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtdocname" runat="server" Width="300px" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,60,this)" onpaste="onlyAlphabets(event,60,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" ></asp:TextBox>
                                </td>
                                <td style="width:3%">&nbsp;</td>
                                <td><asp:Label ID="lbladdress" runat="server" CssClass="Spn2" Text="Address *"></asp:Label></td>
                                <td><asp:TextBox ID="txtaddr" runat="server" Width="300px"  onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,320,this)" onpaste="onlyAlphabets(event,320,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" ></asp:TextBox></td>
                            </tr>
                            <tr height="50px"><td>
                                <asp:Label ID="lblPhone" runat="server" CssClass="Spn2" Text="Phone No"></asp:Label>
                            </td>
                            <td>
                                <asp:TextBox ID="txtphone" runat="server" Width="300px" MaxLength="15" onkeypress="return isNumberKey(event,this,'ndec');" onkeydown="onlyNumbers(event,15);" onpaste="onlyNumbers(event,15);"  ondrag="return false;" ondrop="return false;"  autocomplete="off;" onfocus="setonfocus_1(this);" onblur="setofffocus_1(this);" ></asp:TextBox></td>

                                <td style="width:3%">&nbsp;</td>
                            
                                <td><asp:Label ID="lblEmail" runat="server" CssClass="Spn2" Text="Email"></asp:Label></td>
                                <td><asp:TextBox ID="txtemail" runat="server" Width="300px"  onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,60,this)" onpaste="onlyAlphabets(event,60,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" ></asp:TextBox></td>
                            </tr>

                            <tr height="50px"><td><asp:Label ID="lbldob" CssClass="Spn2" runat="server" Text="DOB"></asp:Label></td>
                            <td>
                                <asp:TextBox type="date" id="txtdob" runat="server" onkeyup="fnonkeyup(1)" MaxLength="10" /><span>&nbsp;</span>
                            </td>
                            <td style="width:3%">&nbsp;</td>
                                <td><asp:Label ID="lbldow" runat="server" CssClass="Spn2" Text="DOW"></asp:Label></td>
                                <td><asp:TextBox type="date" id="txtdow" runat="server" onkeyup="fnonkeyup(2)" MaxLength="10" /><span>&nbsp;</span></td>
                            </tr>

                            <tr height="50px">
                                <td><asp:Label ID="lblqua" runat="server" CssClass="Spn2" Text="Degree / Qualification *" ></asp:Label></td>
                                <td><asp:DropDownList ID="ddlqua" runat="server" Width="250px" class="ignore-nice-select"></asp:DropDownList></td>
                                <td style="width:3%">&nbsp;</td>
                                <td><asp:Label ID="lblspec" runat="server" CssClass="Spn2" Text="Speciality *" ></asp:Label></td>
                                <td><asp:DropDownList ID="ddlspec" runat="server" Width="250px" class="ignore-nice-select"></asp:DropDownList></td>
                            </tr>

                            <tr height="50px">
                                <td><asp:Label ID="lblcategory" runat="server" CssClass="Spn2" Text="Category *" ></asp:Label></td>
                                <td><asp:DropDownList ID="ddlcategory" runat="server" Width="250px" class="ignore-nice-select"></asp:DropDownList></td>
                                <td style="width:3%">&nbsp;</td>
                                <td><asp:Label ID="lblterr" runat="server" CssClass="Spn2" Text="Territory *" ></asp:Label></td>
                                <td><asp:DropDownList ID="ddlterr" runat="server" Width="250px" class="ignore-nice-select"></asp:DropDownList></td>
                            </tr>
                             <tr height="50px">
                                 <td><asp:Label ID="lblclass" runat="server" CssClass="Spn2" Text="Class *" ></asp:Label></td>
                                <td><asp:DropDownList ID="ddlclass" runat="server" Width="250px" class="ignore-nice-select"></asp:DropDownList></td>
                                  <td style="width:3%">&nbsp;</td>
                                 <td><asp:Label ID="lblgender" runat="server" CssClass="Spn2" Text="Gender *" ></asp:Label></td>
                                <td><asp:DropDownList ID="ddlgender" runat="server" Width="250px" class="ignore-nice-select">
                                    <asp:ListItem Text="---Select---" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Male" Value="Male"></asp:ListItem>
                                    <asp:ListItem Text="Female" Value="Female"></asp:ListItem>
                                    </asp:DropDownList></td>
                                 </tr>
                                 <tr height="50px">
                                 <td><asp:Label ID="lblagegroup" runat="server" CssClass="Spn2" Text="Age Group *" ></asp:Label></td>
                                <td><asp:DropDownList ID="ddlagegroup" runat="server" Width="250px" class="ignore-nice-select">
                                    <asp:ListItem Text="---Select---" Value=""></asp:ListItem>
                                    <asp:ListItem Text="Young Age (Below 45 Years)" Value="Young_Age"></asp:ListItem>
                                    <asp:ListItem Text="Middle Age (45 – 60 Years)" Value="Middle_Age"></asp:ListItem>
                                    <asp:ListItem Text="Aged (above 60 Years)" Value="Aged"></asp:ListItem>
                                    </asp:DropDownList></td>
                                </tr>
                        </table><br />
                        </div>
                </div>
                    </center>
                <br />
                <div class="row justify-content-center">
                   
                                <div class="table-responsive" style="overflow:inherit; scrollbar-width: thin;border: 1px solid black;width:90%"><br />
                                    <center><font size="4" class="Spn2"><b>Product Promoted</b></font></center><br />
                                    <asp:GridView ID="grdprodpromo2" runat="server" Width="70%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowCreated="grdprodpromo2_RowCreated" OnRowDataBound="grdprodpromo2_RowDataBound"
                                        GridLines="None" CssClass="table11" PagerStyle-CssClass="gridview1" EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="False">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" Height="50px" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                        <Columns>
                                            
                                            <asp:TemplateField Visible="false" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="hUpcode1" runat="server" CssClass="Spn2" Text='<%# Bind("Upcode1") %>' ></asp:Label>
                                                    <asp:Label ID="lblpcde1" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Code1") %>'></asp:Label>
                                                    <asp:Label runat="server" ID="lblchkpname1" CssClass="Spn2" Text='<%# Bind("Product_Checked1") %>'></asp:Label>
                                                    <asp:HiddenField ID="hddlpri1" runat="server"  Value='<%# Eval("Noofpriority1") %>' />                            </ItemTemplate>
                                            </asp:TemplateField>
                                            
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left" ControlStyle-Width="250px">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblprdnm1" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name1") %>'></asp:Label>
                                                    <asp:CheckBox runat="server" ID="chkpname1" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name1") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                             <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlpri1" runat="server" Width="150" DataSource="<%# FillPriority() %>"
                                                            DataTextField="name" DataValueField="id"  class="priorty-select_1 ignore-nice-select">
                                                        </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                             <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblspace" Text="" runat="server" Width="50px"></asp:Label>
                                                    </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField Visible="false" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="hUpcode2" runat="server" CssClass="Spn2" Text='<%# Bind("Upcode2") %>' ></asp:Label>
                                                    <asp:Label ID="lblpcde2" runat="server" CssClass="Spn2" Text='<%# Bind("Product_Detail_Code2") %>'></asp:Label>
                                                    <asp:Label runat="server" ID="lblchkpname2" CssClass="Spn2" Text='<%# Bind("Product_Checked2") %>'></asp:Label>
                                                    <asp:HiddenField ID="hddlpri2" runat="server" Value='<%# Eval("Noofpriority2") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>

                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left"  ControlStyle-Width="250px">
                                                <ItemTemplate>
                                                    <asp:Label runat="server" ID="lblprdnm2" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name2") %>'></asp:Label>
                                                    <asp:CheckBox runat="server" ID="chkpname2" CssClass="Spn2" Text='<%# Bind("Product_Detail_Name2") %>' />
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField ItemStyle-HorizontalAlign="Left" >
                                                <ItemTemplate>
                                                    <asp:DropDownList ID="ddlpri2" runat="server" Width="150" DataSource="<%# FillPriority() %>"
                                                            DataTextField="name" DataValueField="id" class="priorty-select_1 ignore-nice-select">
                                                        </asp:DropDownList>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             
                                        </Columns>
                                        <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    </asp:GridView><br />
                                     <asp:Button ID="btnproprmote" runat="server" Visible="true" Text="Update Promote" CssClass="buttonblack" Width="150px" OnClick="btnproprmote_Click"  OnClientClick="return validprmote()" />
                                </div>
                   
                            </div><br />
                            
            </div><center>
            <div id="prdpres" runat="server" class="table-responsive" style="overflow:inherit; scrollbar-width: thin;border: 1px solid black;width:55%"  visible="true"><br />
            <div>
                <b><font class="Spn2" >Product Prescribed</font></b><br /><br />
                    <table class="table1" id="productTable" style="width:45%" runat="server">
                     <tbody>
                     <tr>
                         <td><input type="text" readonly="" style="border:none" name="sno" class="sno" size="12" value="Product 1 :" /></td>
                         <td>
                             <asp:DropDownList id="ddlproducts" runat="server" class="product-select ignore-nice-select" Width="350px">
                             </asp:DropDownList>
                         </td>
                         <td>
                             <input type="button" id="btnadd_1" class="btn btn-secondary add-row" value="Add" style="background-color:orchid" onclick="_AdRowByCurrElem(this,'')" />
                              <input type="button" id="btndel_1" class="btn btn-secondary del-row" style="display:none;background-color:orangered" onclick="del(this.parentNode.parentNode)" value="Del"   />
                         </td>
                     </tr>
                 </tbody>
                </table><br /> <asp:Button ID="btnprescribe" runat="server" Visible="true" Text="Update Prescribe" CssClass="buttonblack" Width="150px" OnClick="btnprescribe_Click" OnClientClick="return validprescribe()" />
            </div><br />
                <asp:HiddenField ID="gethprdpres" runat="server" /></div> </center><br /><br />
            <div id="idrem" runat="server" visible="true">
            <center><font class="Spn2" >Remarks: </font><asp:TextBox runat="server" ID="txtrem" Columns="70" Rows="3" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,360,this)" onpaste="onlyAlphabets(event,360,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)"></asp:TextBox></center></div><br /><br />


             <div id="idrej" runat="server" visible="true">
            <center><font class="Spn2" >Reject Reason: </font> <asp:TextBox runat="server" ID="txtrej" Columns="70" Rows="3" onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,360,this)" onpaste="onlyAlphabets(event,360,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)"></asp:TextBox></center></div><br /><br />

                        <div align="center">
                                <asp:Button ID="btnEdit" runat="server" Visible="true" Text="Edit" CssClass="buttonblack" OnClick="btnEdit_Click" OnClientClick="return validsave()" />
                            <asp:Button ID="Button1" runat="server" Visible="true" Text="Approve" CssClass="buttongreen" OnClick="btnApprove_Click" OnClientClick="return validapprove()" />
                            <asp:Button ID="btnrej" runat="server" Visible="true" Text="Reject" CssClass="buttonorange" OnClick="btnReject_Click" OnClientClick="return validreject()" />
                            <asp:HiddenField ID="hprdprescibe" runat="server" />
                            <asp:HiddenField ID="happrej" runat="server" />
                            </div>
        </div>

        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>

 
        <script>
            $(document).ready(function () {
                // Initialize select2
                $('.product-select').select2();
                $('.add-row').click(function () {
                });
            });
            function del($r) {
                var tb = $r.parentNode;
                var Ttb = tb.parentNode;
                if (Ttb.rows.length - 1 > 0) {
                    tb.removeChild($r);
                    settingslno();
                }
            }

            function settingslno()
            {
                $('select.product-select').each(function () {
                    $(this).closest('tr').find('.sno').val('Product ' + slno + ' :')
                    //var snoval = $(this).closest('tr').find('.sno').val();
                    //alert(snoval);
                    slno = parseInt(slno) + 1;
                });
            }
            function validapprove()
            {
                if (confirm('Do you want to Approve?') == false) {
                    return false;
                }
                if (confirm('Are you sure want to Approve?') == false) {
                    return false;
                }
                document.getElementById('<%=happrej.ClientID%>').value = 'Approve';
            }
            function validreject()
            {
                var txtrej = document.getElementById('<%=txtrej.ClientID%>')
                if (txtrej.value.trim() == '') {
                    alert('Enter Reject Reason')
                    txtrej.focus();
                    return false;
                }
                if (confirm('Do you want to Reject?') == false)
                {
                    return false;
                }
                if (confirm('Are you sure want to Reject?') == false) {
                    return false;
                }
                document.getElementById('<%=happrej.ClientID%>').value = 'Reject';
            }
            function validprmote() {
                var vflag = 0;
                var slnpri = 1;
                var getdatapri = '';
                $('select.priorty-select_1').each(function () {
                    //$(this).closest('tr').find('.sno').val('Product ' + slno + ' :')
                    //var gcode = $(this).closest('tr').find('select.priorty-select_1');
                    if ($(this).val() != '' && $(this).val() != '-1') {
                        pcode = $(this).val();
                        pname = $(this).find('option[value="' + $(this).val() + '"]').html();
                        if (getdatapri.indexOf(pcode + '#') != -1) {
                            alert('Priority Repeated');
                            vflag = parseInt(vflag) + 1;
                            return false;
                        }
                        //getdatapri = getdatapri + slnpri + '#' + pcode + '#' + pname + '$'
                        getdatapri = getdatapri + pcode + '#' + pname + '$'
                    }
                    //slnpri = slnpri + 1;
                });


                if (parseInt(vflag) > 0) {
                    return false;
                }
                document.getElementById('<%=happrej.ClientID%>').value = 'Promote';
                return true;
            }
            function validsave()
            {
                var txtdocnm = document.getElementById('<%=txtdocname.ClientID%>')
                if (txtdocnm.value == '') {
                    alert('Enter Doctor Name')
                    txtdocnm.focus();
                    return false;
                }
                var txtaddr = document.getElementById('<%=txtaddr.ClientID%>')
                if (txtaddr.value == '') {
                    alert('Enter Address')
                    txtaddr.focus();
                    return false;
                }
                var ddlqua = document.getElementById('<%=ddlqua.ClientID%>')
                if (ddlqua.value == '') {
                    alert('Select Qualification')
                    ddlqua.focus();
                    return false;
                }
                var ddlspec = document.getElementById('<%=ddlspec.ClientID%>')
                if (ddlspec.value == '') {
                    alert('Select Speciality')
                    ddlspec.focus();
                    return false;
                }
                var ddlcategory = document.getElementById('<%=ddlcategory.ClientID%>')
                if (ddlcategory.value == '') {
                    alert('Select Category')
                    ddlcategory.focus();
                    return false;
                }
                var ddlterr = document.getElementById('<%=ddlterr.ClientID%>')
                if (ddlterr.value == '') {
                    alert('Select Territory')
                    ddlterr.focus();
                    return false;
                }

                var ddlclass = document.getElementById('<%=ddlclass.ClientID%>')
                if (ddlclass.value == '') {
                    alert('Select Class')
                    ddlclass.focus();
                    return false;
                }
                var ddlgender = document.getElementById('<%=ddlgender.ClientID%>')
                if (ddlgender.value == '') {
                    alert('Select Gender')
                    ddlgender.focus();
                    return false;
                }
                var ddlagegroup = document.getElementById('<%=ddlagegroup.ClientID%>')
                if (ddlagegroup.value == '') {
                    alert('Select Age Group')
                    ddlagegroup.focus();
                    return false;
                }

                var gval = document.getElementById('<%=txtemail.ClientID%>').value.trim()
                if (gval == '') {
                    //alert('Enter Mailling Address')
                    //return false;
                }
                //if (validateEmail(gval) == false)
                //{ return false }
                if (gval.trim() != '')
                {
                    var data = gval;
                    var atSign = data.indexOf("@");
                    var dotSign = data.indexOf(".");
                    if (atSign < 1 || dotSign < atSign + 2 || dotSign + 2 >= data.length) {
                        alert("Invalid Email format. Please add @ and .");
                        return false;
                    }
                }


                var vflag = 0;
                var slnpri = 1;
                var getdatapri = '';
                $('select.priorty-select_1').each(function () {
                    //$(this).closest('tr').find('.sno').val('Product ' + slno + ' :')
                    //var gcode = $(this).closest('tr').find('select.priorty-select_1');
                    if ($(this).val() != '' && $(this).val() != '-1') {
                        pcode = $(this).val();
                        pname = $(this).find('option[value="' + $(this).val() + '"]').html();
                        if (getdatapri.indexOf(pcode + '#') != -1) {
                            alert('Priority Repeated');
                            vflag = parseInt(vflag) + 1;
                            return false;
                        }
                        //getdatapri = getdatapri + slnpri + '#' + pcode + '#' + pname + '$'
                        getdatapri = getdatapri + pcode + '#' + pname + '$'
                    }
                    //slnpri = slnpri + 1;
                });


                if (parseInt(vflag) > 0) {
                    return false;
                }

                var slnr = 1;
                var getdata = '';
                $("#hprdprescibe")["val"]();
                $('select.product-select').each(function () {
                    //$(this).closest('tr').find('.sno').val('Product ' + slno + ' :')
                    //var gcode = $(this).closest('tr').find('select.product-select');
                    if ($(this).val() != '') {
                        pcode = $(this).val();
                        pname = $(this).find('option[value="' + $(this).val() + '"]').html();
                        getdata = getdata + slnr + '#' + pcode + '#' + pname + '$'
                    }
                    slnr = slnr + 1;
                });
                $("#hprdprescibe")["val"](getdata)
                //alert($("#hprdprescibe")["val"]())
                if (confirm('Do you want to save?') == false) { return false; }
                document.getElementById('<%=happrej.ClientID%>').value = 'Edit';
                return true;
            }
            function validprescribe()
            {
                /*var slnr = 1;
                var getdata = '';
                $("#hprdprescibe")["val"]();
                $('select.product-select').each(function () {
                    //$(this).closest('tr').find('.sno').val('Product ' + slno + ' :')
                    var gcode = $(this).closest('tr').find('select.product-select');
                    if (gcode.val() != '') {
                        pcode = gcode.val();
                        pname = $(this).find('option[value="' + $(this).val() + '"]').html();
                        if (getdata.indexOf(pcode + '#') != -1)
                        {
                            alert('Repeated Product');
                            return false;
                        }
                        getdata = getdata + slnr + '#' + pcode + '#' + pname + '$'
                    }
                    slnr = slnr + 1;
                });
                $("#hprdprescibe")["val"](getdata)
                */
                var getdata = '';
                var slnr = 1;
                var getdata = '';
                var selsln = 0;
                $("#hprdprescibe")["val"]();
                $('select.product-select').each(function () {
                     //$(this).closest('tr').find('.sno').val('Product ' + slno + ' :')
                    var gcode = $(this).closest('tr').find('select.product-select');
                    if (gcode.val() != '') {
                        pcode = gcode.val();
                        pname = $(this).find('option[value="' + $(this).val() + '"]').html();
                        if (getdata.indexOf(pcode + '#') != -1) {
                            alert('Product Repeated');
                            selsln = parseInt(selsln) + 1;
                            return false;
                        }
                        getdata = getdata + slnr + '#' + pcode + '#' + pname + '$'
                    }
                    slnr = slnr + 1;
                });
                $("#hprdprescibe")["val"](getdata)
                if (parseInt(selsln) > 0) { return false; } else { return true; }
            }
            function gethprdpres()
            {

                var vl = document.getElementById('<%=gethprdpres.ClientID%>').value;
                //var $r = document.getElementById('btnadd_1').parentNode.parentNode;
                $R1 = document.getElementById('btnadd_1').parentNode.parentNode.parentNode
                $rlcnt = 0;
                $elm = $R1.children[$rlcnt].cells[2].children[0];
                $pelm = $elm.parentNode.parentNode;
                
                var cnt=1
                if (vl != '')
                {
                    var splvl = vl.split('@');
                    for (jk= 0; jk < (splvl.length)-1;jk++)
                    {
                        if (cnt == 1) {
                            //alert('test')
                            //alert(splvl[jk])
                            //$("#ddlproducts").val(splvl[jk]);
                            //alert(splvl[jk])
                            $("#ddlproducts").val(splvl[jk]).trigger('change');
                            //_AdRowByCurrElem($elm, '');
                        }
                        else
                        {
                            _AdRowByCurrElem($elm, splvl[jk])
                        }
                        cnt = cnt + 1;
                    }
                }
                 
            }
            function _AdRowByCurrElem($x,$val)
            {
                var slno = 1;
                $('#productTable tbody select').select2('destroy');
                var newRow = $('#productTable tbody tr:last').clone();
                newRow.find('.add-row').remove();
                //newRow.find('.del-row').remove();
                newRow.find('.del-row').show();
                if (typeof $val != 'undefined') {
                    newRow.find('select.product-select').val($val);
                }
                $('#productTable tbody').append(newRow);

                $('.product-select').each(function () {
                    $(this).select2();
                });
                
                $('select.product-select').each(function () {
                    $(this).closest('tr').find('.sno').val('Product ' + slno + ' :')
                    //var snoval = $(this).closest('tr').find('.sno').val();
                    //alert(snoval);
                    slno = parseInt(slno) + 1;
                });
                    //addSerialNumber();
            }
            function fnonkeyup($x) {
                if ($x == '1') {
                    txtdob.value = 'dd / mm / yyyy'
                }
                if ($x == '2') {
                    txtdow.value = 'dd / mm / yyyy'
                }
            }
</script>
        <script language="javascript">
            $(document).ready(function () {
                gethprdpres()
            });
        </script>
         <script language="javascript">
             function validhistory()
             {
                 var docsln = '<%=pDoc_Sln_Ccl_No%>'
                 var appsf = '<%=pappsf%>'
                 var sf = '<%=psf%>'
                 window.open('Listed_Dr_Ccl_Approval_History.aspx?Doc_Sln_Ccl_No=' + docsln + '&appsf=' + appsf + '&sf=' + sf, '', 'width=300,height=250,left=0,top=0');
                return false;
             }
         </script>
    </form>
</body>
</html>