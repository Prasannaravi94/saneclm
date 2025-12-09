<%@ Page Language="C#" AutoEventWireup="true" CodeFile="SS_Entry_Stockistwise.aspx.cs" Inherits="MasterFiles_Options_SS_Entry_Stockistwise" %>

<%@ Register Src="~/UserControl/pnlMenu.ascx" TagName="Menu3" TagPrefix="ucl" %>
<%@ Register Src ="~/UserControl/MenuUserControl.ascx" TagName ="Menu" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MGR_Menu.ascx" TagName="Menu1" TagPrefix="ucl" %>
<%@ Register Src="~/UserControl/MR_Menu.ascx" TagName="Menu2" TagPrefix="ucl2" %>

<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <script src="../../JsFiles/common_form_1.js" type="text/javascript"></script>
    <link type="text/css" rel="stylesheet" href="../../css/common_form_1.css" />
    <title>SS Entry - Stockistwise</title>
    <%--<style type="text/css">
        #tblDocRpt
        {
            margin-left: 300px;
        }
         .textSelector
        {
             cursor:pointer 
        }
         .textHQ
        {
             cursor:pointer 
        }
       
    </style>
    
 
    <link type="text/css" rel="stylesheet" href="../../css/style.css" />--%>
    <script type="text/javascript" src="../../JsFiles/CommonValidation.js"></script>
    <script type="text/javascript" src="../../JsFiles/jquery-1.10.1.js"></script>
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
            $('#btnGo').click(function () {

                var Force = $('#<%=ddlFieldForce.ClientID%> :selected').text();
                if (Force == "---Select Clear---") { alert("Select Field Force Name."); $('#ddlFieldForce').focus(); return false; }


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
            $('#<%=grdSSEntry.ClientID%>').find(selector + " input:checkbox").each(function () {
                $(this).prop("checked", $(chk).prop("checked"));
            });
        }
    </script>
    <%--<style type="text/css">
        input[type="checkbox"]:checked {
            box-shadow: 0 0 0 1px hotpink;
            height: 18px;
            width: 18px;
            cursor: pointer;
            color: red;
        }

        input[type="checkbox"] {
            cursor: pointer;
        }
    </style>--%>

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
    <style>
        td:first-child {
            color: #636d73 !important;
        }

        .display-table .table tr td:first-child {
            padding: 2px 2px !important;
        }
        .display-table .table td {
            padding: 10px 5px !important;
        }
        #grdSSEntry > tbody > tr:nth-child(1) > td:nth-child(1) {
            background-color: Lavender;
            position: sticky;
            left: 0px;
            z-index: 1;
            min-width: 153px;
        }

        #grdSSEntry > tbody > tr:nth-child(1) > td:nth-child(2) {
            background-color: Lavender;
            position: sticky;
            left: 152px;
            z-index: 1;
        }

        #grdSSEntry > tbody > tr:nth-child(1) > td:nth-child(3) {
            background-color: Lavender;
            position: sticky;
            left: 200px;
            z-index: 1;
        }

        #grdSSEntry > tbody > tr:nth-child(n+3) > td:nth-child(1) {
            position: sticky;
            left: 0px;
            z-index: 1;
        }

        #grdSSEntry > tbody > tr:nth-child(n+3) > td:nth-child(2) {
            background-color: white;
            position: sticky;
            left: 152px;
            z-index: 1;
        }

        #grdSSEntry > tbody > tr:nth-child(n+3) > td:nth-child(3) {
            background-color: white;
            position: sticky;
            left: 200px;
            z-index: 1;
        }
        .div_fixed_ss {
 /*   position: relative;
    left: 440px;
    top: 40px;
    right: 5px;*/
}
    </style>
    <link href="../../assets/css/select2.min.css" rel="stylesheet" />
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
                repeatsetval(id)
            });
        });

        function repeatsetval(id)
        {
            //var id = this.id;
            var id = id;
            //alert(id)
            var spl1 = id.split('_')
            spl1_no = spl1[1].replace('ctl', '')


            pric = 'grdSSEntry_ctl' + spl1_no + '_lblprice';
            pricval = $("[id*='" + pric + "']").text();
            if (pricval == null || pricval == '') { pricval = '0'; }

            //grdSSEntry_ctl04_lblprice

            str1 = 'grdSSEntry_ctl' + spl1_no + '_opnsal';
            str1 = $("[id*='" + str1 + "']").val();
            str2 = 'grdSSEntry_ctl' + spl1_no + '_recsal';
            str2 = $("[id*='" + str2 + "']").val();
            if (str1 == null || isNaN(str1) == true || str1 == 'undefined' || str1 == '') { str1 = '0'; }
            if (str2 == null || isNaN(str2) == true || str2 == 'undefined' || str2 == '') { str2 = '0'; }
            var tot1 = parseFloat(str1) + parseFloat(str2);
            str3 = 'grdSSEntry_ctl' + spl1_no + '_stocksal';
            $("[id*='" + str3 + "']").text(tot1);
            var tot_stock_sal = tot1;

            str4 = 'grdSSEntry_ctl' + spl1_no + '_opnfree';
            str4 = $("[id*='" + str4 + "']").val();
            str5 = 'grdSSEntry_ctl' + spl1_no + '_recfree';
            str5 = $("[id*='" + str5 + "']").val();
            if (str4 == null || isNaN(str4) == true || str4 == 'undefined' || str4 == '') { str4 = '0'; }
            if (str5 == null || isNaN(str5) == true || str5 == 'undefined' || str5 == '') { str5 = '0'; }
            var tot2 = parseFloat(str4) + parseFloat(str5);
            str6 = 'grdSSEntry_ctl' + spl1_no + '_stockfree';
            $("[id*='" + str6 + "']").text(tot2);
            var tot_stock_free = tot2;


            str7 = 'grdSSEntry_ctl' + spl1_no + '_salqty';
            str7 = $("[id*='" + str7 + "']").val();


            if (tot_stock_sal == '' || isNaN(tot_stock_sal) == true || tot_stock_sal == 'undefined') { tot_stock_sal = 0; }
            if (str7 == '' || isNaN(str7) == true || str7 == 'undefined') { str7 = 0; }

            var strcmn1 = 'grdSSEntry_ctl' + spl1_no + '_salqty';
            if (parseFloat(tot_stock_sal) < parseFloat(str7)) {
                alert('Sale Qty Exceed from Total Stock Sale');
                $("[id*='" + strcmn1 + "']").val(0);
                str7 = 0;
                repeatsetval(id);
            }


            str8 = 'grdSSEntry_ctl' + spl1_no + '_freeqty';
            str8 = $("[id*='" + str8 + "']").val();


            if (tot_stock_free == '' || isNaN(tot_stock_free) == true || tot_stock_free == 'undefined') { tot_stock_free = 0; }
            if (str8 == '' || isNaN(str8) == true || str8 == 'undefined') { str8 = 0; }

            var strcmn1 = 'grdSSEntry_ctl' + spl1_no + '_freeqty';
            if (parseFloat(tot_stock_free) < parseFloat(str8)) {
                alert('Free Qty Exceed from Total Stock Free');
                $("[id*='" + strcmn1 + "']").val(0);
                str8 = 0;
                repeatsetval(id);
            }


            var sal_mon = str7;
            var sal_free = str8;


            sal_monval = (parseFloat(pricval) * parseFloat(sal_mon)).toFixed(2);
            sal_freeval = (parseFloat(pricval) * parseFloat(sal_free)).toFixed(2);

            sal_monvalstr = 'grdSSEntry_ctl' + spl1_no + '_salvalue';
            $("[id*='" + sal_monvalstr + "']").text(sal_monval);

            sal_freevalstr = 'grdSSEntry_ctl' + spl1_no + '_freevalue';
            $("[id*='" + sal_freevalstr + "']").text(sal_freeval);



            var tot_bal_stock = parseFloat(tot_stock_sal) - parseFloat(sal_mon);
            strbalstock = 'grdSSEntry_ctl' + spl1_no + '_balstocksal';
            $("[id*='" + strbalstock + "']").text(tot_bal_stock);
            var strbalstockval = tot_bal_stock

            var tot_bal_free = parseFloat(tot_stock_free) - parseFloat(sal_free);
            strbalfree = 'grdSSEntry_ctl' + spl1_no + '_balstockfree';
            $("[id*='" + strbalfree + "']").text(tot_bal_free);
            var strbalfreeval = tot_bal_free

            
            str9 = 'grdSSEntry_ctl' + spl1_no + '_stocktransitsal';
            str9 = $("[id*='" + str9 + "']").val();
            str10 = 'grdSSEntry_ctl' + spl1_no + '_stocktransitfree';
            str10 = $("[id*='" + str10 + "']").val();
            
            /*str9 = 0;
            str10 = 0;
            */
            if (str9 == null || isNaN(str9) == true || str9 == 'undefined' || str9 == '') { str9 = '0'; }
            if (str10 == null || isNaN(str10) == true || str10 == 'undefined' || str10 == '') { str10 = '0'; }


            var clostk = parseFloat(strbalstockval) + parseFloat(str9);
            var clofree = parseFloat(strbalfreeval) + parseFloat(str10);
            clostkstr = 'grdSSEntry_ctl' + spl1_no + '_clostocksal';
            $("[id*='" + clostkstr + "']").text(clostk);
            clofreestr = 'grdSSEntry_ctl' + spl1_no + '_clostockfree';
            $("[id*='" + clofreestr + "']").text(clofree);

            clostkval = (parseFloat(pricval) * parseFloat(clostk)).toFixed(2);
            clofreeval = (parseFloat(pricval) * parseFloat(clofree)).toFixed(2);

            closalvalstr = 'grdSSEntry_ctl' + spl1_no + '_clostocksalval';
            $("[id*='" + closalvalstr + "']").text(clostkval);

            clofreevalstr = 'grdSSEntry_ctl' + spl1_no + '_clostockfreeval';
            $("[id*='" + clofreevalstr + "']").text(clofreeval);
            setbottomvalue(spl1[0]);
        }
       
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
        function vsave()
        {
            if (confirm('Do you want to Save?') == false)
            {
                return false;
            }
            return true;
        }
        function vclear() {
            if (confirm('Do you want to Clear?') == false) {
                return false;
            }
            return true;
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
                        <br />
                        <h2 class="text-center" id="hHeading" runat="server"></h2>

                        <div class="designation-area clearfix">
                          
                           
                            <div class="single-des clearfix">
                                <div style="float: left; width: 31%">
                                    <asp:Label ID="lblFF" runat="server" CssClass="label">FieldForce Name</asp:Label>
                                    <asp:DropDownList ID="ddlFieldForce" runat="server" CssClass="custom-select2 nice-select" AutoPostBack="True"
                                                      OnSelectedIndexChanged="ddlFieldForce_SelectedIndexChanged">
                                    </asp:DropDownList>
                                    <asp:DropDownList ID="ddlSF" runat="server" CssClass="custom-select2 nice-select" Visible="false"></asp:DropDownList>
                                    <asp:HiddenField ID="hdiv" runat="server" />
                                    <asp:HiddenField ID="hsf" runat="server" />
                                    <asp:HiddenField ID="hsf_name" runat="server" />
                                    <asp:HiddenField ID="hprolen" runat="server" />
                                    <asp:HiddenField ID="hpstate" runat="server" />
                                </div>
                                    <div style="float: left; width: 32%">
                                        <asp:Label ID="lblstk" runat="server" CssClass="label">Stockist Name</asp:Label>
                                        <asp:DropDownList ID="ddlstk" runat="server" CssClass="custom-select2 nice-select">
                                        </asp:DropDownList>
                                    </div>
                                    <div style="float: left; width: 18%">
                                        <asp:Label ID="lblFMonth" runat="server" CssClass="label" Text="From Month"></asp:Label>
                                        <asp:DropDownList ID="ddlFMonth" runat="server" CssClass="nice-select">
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
                                    <div style="float: right; width: 18%">
                                        <asp:Label ID="lblFYear" runat="server" CssClass="label" Text="From Year"></asp:Label>
                                        <asp:DropDownList ID="ddlFYear" runat="server" CssClass="nice-select">
                                        </asp:DropDownList>
                                    </div>
                                <div>&nbsp;</div>
                                </div>
                            <div class="w-100 designation-submit-button text-center clearfix">
                                <asp:label id="lblsel" runat="server" forecolor="red"></asp:label><br />
                                <asp:label id="lbldsp" runat="server" forecolor="red"></asp:label><br />
                                <asp:Button ID="btnGo" runat="server" Text="Go" CssClass="savebutton" OnClick="btnGo_Click" />
                            </div>
                        </div>
                    </div>
                </div>
                <br />
                <div class="row justify-content-center">
                    <div class="col-lg-11">
                        <div class="designation-reactivation-table-area clearfix">
                                   <div class="display-table clearfix">
                                <div class="table-responsive">

                                   
                                    <asp:GridView ID="grdSSEntry" runat="server" Width="100%" HorizontalAlign="Center" style="background-color:white"
                                        AutoGenerateColumns="false" OnRowCreated="grdSSEntry_RowCreated" OnRowDataBound="grdSSEntry_RowDataBound"
                                        GridLines="None" CssClass="table" PagerStyle-CssClass="gridview1" EmptyDataText="No Records Found"
                                        AlternatingRowStyle-CssClass="alt" ShowHeader="False">
                                        <PagerStyle CssClass="gridview1"></PagerStyle>
                                        <RowStyle HorizontalAlign="Center" />
                                        <SelectedRowStyle BackColor="BurlyWood" />
                                        <AlternatingRowStyle CssClass="alt"></AlternatingRowStyle>
                                        <Columns>
                                            <asp:TemplateField HeaderText="#">
                                                    <ItemTemplate>
                                                        <asp:Label ID="lblSNo" runat="server" width="30px" Text='<%#  (grdSSEntry.PageIndex * grdSSEntry.PageSize) +((GridViewRow)Container).RowIndex + 1 %>'></asp:Label>
                                                    </ItemTemplate>
                                                </asp:TemplateField>
                                            <asp:TemplateField Visible="false" ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpcde" runat="server" Text='<%# Bind("Product_Detail_Code") %>'></asp:Label>
                                                    <asp:Label ID="hUpcode" runat="server" Text='<%# Bind("Upcode") %>' visible="false"></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpname" runat="server"  width="250px"  CssClass="textSelector" Text='<%# Bind("Product_Detail_Name") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblpunit" runat="server" width="150px" CssClass="textSelector" Text='<%# Bind("Product_Sale_Unit") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Left">
                                                <ItemTemplate>
                                                    <asp:Label ID="lblprice" runat="server" Text='<%# Bind("Distributor_Price") %>' visible="true"></asp:Label>
                                                    </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="opnsal" runat="server" Width="90px" Text='<%# Bind("Opn_Sal") %>' MaxLength="10" onkeypress="return isNumberKey(event,this,'ndec');" onkeydown="onlyNumbers(event,10);" onpaste="onlyNumbers(event,10);"  ondrag="return false;" ondrop="return false;"  autocomplete="off;" onfocus="setonfocus_1(this);" onblur="setofffocus_1(this);" CssClass="setrow"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="opnfree" runat="server" Width="90px" Text='<%# Bind("Opn_Free") %>' MaxLength="10" onkeypress="return isNumberKey(event,this,'ndec');" onkeydown="onlyNumbers(event,10);" onpaste="onlyNumbers(event,10);"  ondrag="return false;" ondrop="return false;"  autocomplete="off;" onfocus="setonfocus_1(this);" onblur="setofffocus_1(this);" CssClass="setrow"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="recsal" runat="server" Width="90px" Text='<%# Bind("Rec_Sal") %>' MaxLength="10" onkeypress="return isNumberKey(event,this,'ndec');" onkeydown="onlyNumbers(event,10);" onpaste="onlyNumbers(event,10);"  ondrag="return false;" ondrop="return false;"  autocomplete="off;" onfocus="setonfocus_1(this);" onblur="setofffocus_1(this);" CssClass="setrow"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="recfree" runat="server" Width="90px" Text='<%# Bind("Rec_Free") %>' MaxLength="10" onkeypress="return isNumberKey(event,this,'ndec');" onkeydown="onlyNumbers(event,10);" onpaste="onlyNumbers(event,10);"  ondrag="return false;" ondrop="return false;"  autocomplete="off;" onfocus="setonfocus_1(this);" onblur="setofffocus_1(this);" CssClass="setrow"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="stocksal" runat="server" Width="90px" Text='<%# Bind("Stock_Sal") %>'  ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="stockfree" runat="server" Width="90px" Text='<%# Bind("Stock_Free") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="salqty" runat="server" Width="90px" Text='<%# Bind("Sal_Qty") %>' MaxLength="10" onkeypress="return isNumberKey(event,this,'ndec');" onkeydown="onlyNumbers(event,10);" onpaste="onlyNumbers(event,10);"  ondrag="return false;" ondrop="return false;"  autocomplete="off;" onfocus="setonfocus_1(this);" onblur="setofffocus_1(this);" CssClass="setrow"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="freeqty" runat="server" Width="90px" Text='<%# Bind("Free_Qty") %>' MaxLength="10" onkeypress="return isNumberKey(event,this,'ndec');" onkeydown="onlyNumbers(event,10);" onpaste="onlyNumbers(event,10);"  ondrag="return false;" ondrop="return false;"  autocomplete="off;" onfocus="setonfocus_1(this);" onblur="setofffocus_1(this);" CssClass="setrow"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="salvalue" runat="server" Width="90px" Text='<%# Bind("Sal_Value") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="freevalue" runat="server" Width="90px" Text='<%# Bind("Free_Value") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="balstocksal" runat="server" Width="90px" Text='<%# Bind("Bal_Stock_Sal") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="balstockfree" runat="server" Width="90px" Text='<%# Bind("Bal_Stock_Free") %>'></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="stocktransitsal" runat="server" Width="90px" MaxLength="10" Text='<%# Bind("Stock_Transit_Sal") %>' onkeypress="return isNumberKey(event,this,'ndec');" onkeydown="onlyNumbers(event,10);" onpaste="onlyNumbers(event,10);"  ondrag="return false;" ondrop="return false;"  autocomplete="off;" onfocus="setonfocus_1(this);" onblur="setofffocus_1(this);" CssClass="setrow"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="stocktransitfree" runat="server" Width="90px" MaxLength="10" Text='<%# Bind("Stock_Transit_Free") %>' onkeypress="return isNumberKey(event,this,'ndec');" onkeydown="onlyNumbers(event,10);" onpaste="onlyNumbers(event,10);"  ondrag="return false;" ondrop="return false;"  autocomplete="off;" onfocus="setonfocus_1(this);" onblur="setofffocus_1(this);" CssClass="setrow"></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="clostocksal" runat="server" Width="90px" Text='<%# Bind("Clo_Stock_Sal") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="clostockfree" runat="server" Width="90px" Text='<%# Bind("Clo_Stock_Free") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="clostocksalval" runat="server" Width="90px" Text='<%# Bind("Clo_Stock_Sal_Val") %>' ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:Label ID="clostockfreeval" runat="server" Width="90px" Text='<%# Bind("Clo_Stock_Free_Val") %>'  ></asp:Label>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                            <asp:TemplateField ItemStyle-HorizontalAlign="Center">
                                                <ItemTemplate>
                                                    <asp:TextBox ID="detshortdtstock" runat="server" Width="190px" Text='<%# Bind("Det_Short_Dt_Stock") %>' onkeypress="AlphaNumeric_NoSpecialChars_New(event);" onkeydown="onlyAlphabets(event,120,this)" onpaste="onlyAlphabets(event,120,this)" onDrag="return false" onDrop="return false" autocomplete=off  onfocus="setonfocus_1(this)" onblur="setofffocus_1(this)" ></asp:TextBox>
                                                </ItemTemplate>
                                            </asp:TemplateField>
                                             

                                        </Columns>
                                        <EmptyDataRowStyle HorizontalAlign="Center" VerticalAlign="Middle" />
                                    </asp:GridView>
                                         </div>
                                       </div>
                            <br /><br />
                            <div id="divsav" style="margin-left:400px" runat="server">
                                <asp:Button ID="btnSubmit" runat="server" Visible="false" Text="Save" CssClass="savebutton" OnClick="btnSubmit_Click" OnClientClick="return vsave()" />
                                <asp:Button ID="btnClear" runat="server" CssClass="savebutton" Visible="false" Text="Clear" OnClick="btnClear_Click"  OnClientClick="return vclear()" />
                            </div>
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
        <script src="https://cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js" type="text/javascript"></script>
    </form>
</body>
</html>
