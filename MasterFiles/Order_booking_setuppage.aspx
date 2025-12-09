<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Order_booking_setuppage.aspx.cs" Inherits="MasterFiles_Order_booking_setuppage" %>

<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Order booking Setup</title>
    <style>
        table {
            text-align: left;
        }

        #ordmin td {
            padding: 10px;
        }

        #ordneedtbl td {
            padding: 10px;
        }

        #ordtyptbl td {
            padding: 10px;
        }

        .loader-wrapper {
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            z-index: 1000;
            background-color: rgba(0, 0, 0, 0.3);
            position: absolute;
        }

        .loaders {
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            z-index: 1000; /* Ensure it's above other elements */
            background-color: rgba(255, 255, 255); /* Optional semi-transparent background */
            padding: 20px;
            border-radius: 10px;
            text-align: center;
        }
    </style>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
<%--    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script src="https://cdn.jsdelivr.net/npm/select2/dist/js/select2.min.js"></script>
     <link href="https://cdn.jsdelivr.net/npm/select2/dist/css/select2.min.css" rel="stylesheet" />--%>


    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
        <script type="text/javascript">
            $(document).ready(function () {
                $(".custom-select2").select2();
            });
        </script>
        <link href="../../../assets/css/select2.min.css" rel="stylesheet" />



    <script type="text/javascript">
        $(document).ready(function () {
            $('#loaderwrapper').show();
            loadfflist();
            $('#modeSelect').change(function () {
                if (this.value == 0 || this.value == 4) { $('#fieldrow').hide(); } else { $('#fieldrow').show(); }
            });
            $('#loaderwrapper').hide();
        });

        document.addEventListener("DOMContentLoaded", () => {
            // Get the radio buttons and the div
            const needRadio = document.getElementById("need");
            const notNeedRadio = document.getElementById("notneed");
            const Discneed = document.getElementById("discneed");
            const discnoneed = document.getElementById("discnoneed");
            //const percent = document.getElementById("percent");
            //const valwise = document.getElementById("valwise");
            const manlevDiv = document.getElementById("manlev");
            const manlev1Div = document.getElementById("manlev1");
            //const disctypes = document.getElementById("disctys");
            //const dic = document.getElementById("dic");
            //const fixdisc = document.getElementById("fixdisc");
            //const dicpfic = document.getElementById("dicpfic");
            //const cusdisc = document.getElementById("cusdisc");

            //fixdisc.addEventListener("change", () => {
            //    if (fixdisc.checked) {
            //        dicpfic.removeAttribute("readonly");
            //    }
            //});
            //cusdisc.addEventListener("change", () => {
            //    if (cusdisc.checked) {
            //        dicpfic.value = '';
            //        dicpfic.setAttribute("readonly", "readonly");
            //    }
            //});
            //dicpfic.addEventListener("input", () => {
            //    const min = parseInt(dicpfic.min, 10);
            //    const max = parseInt(dicpfic.max, 10);

            //    // Clamp the value to be within the min and max range
            //    if (dicpfic.value !== "") {
            //        const value = parseInt(dicpfic.value, 10);
            //        if (value < min) {
            //            dicpfic.value = min; // Reset to min
            //        } else if (value > max) {
            //            dicpfic.value = max; // Reset to max
            //        }
            //    }
            //});
            //percent.addEventListener("change", () => {
            //    if (percent.checked) {
            //        dic.style.display = "block";
            //    } else {
            //        dic.style.display = "none";
            //    }
            //});
            //valwise.addEventListener("change", () => {
            //    if (valwise.checked) {
            //        dic.style.display = "none";
            //    } else {
            //        dic.style.display = "block";
            //    }
            //});

            //Discneed.addEventListener("change", () => {
            //    if (Discneed.checked) {
            //        disctypes.style.display = "block";
            //    } else {
            //        disctypes.style.display = "none";
            //    }
            //});
            //discnoneed.addEventListener("change", () => {
            //    if (discnoneed.checked) {
            //        disctypes.style.display = "none";
            //    } else {
            //        disctypes.style.display = "block";
            //    }
            //});


            // Add event listeners to the radio buttons
            needRadio.addEventListener("change", () => {
                if (needRadio.checked) {
                    manlevDiv.style.display = "block";
                    manlev1Div.style.display = "none";
                }
            });

            notNeedRadio.addEventListener("change", () => {
                if (notNeedRadio.checked) {
                    manlev1Div.style.display = "block";
                    manlevDiv.style.display = "none";
                }
            });

            // Initialize the div based on the selected radio button
            if (needRadio.checked) {
                manlevDiv.style.display = "block";
                manlev1Div.style.display = "none";
            } else {
                manlevDiv.style.display = "none";
                manlev1Div.style.display = "block";
            }
        });
        

        function validatelen(input) {
            const value = input.value;

            if (value < 0) {
                input.value = 0;
            }

            if (value.length > 7) {
                input.value = value.slice(0, 7);
            }
        }
        function allowOnlyNumbers(event) {
            const keyCode = event.keyCode || event.which;

            // Allow only numeric keys (48-57) and control keys like Backspace (8) and Delete (46)
            if (
                (keyCode >= 48 && keyCode <= 57) || // Numbers 0-9
                keyCode === 8 || // Backspace
                keyCode === 37 || // Left arrow
                keyCode === 39 || // Right arrow
                keyCode === 9 // Tab 
            ) {
                return true;
            } else {
                event.preventDefault(); // Prevent default action for other keys
                return false;
            }

            
        }
        function preventNonNumericPaste(event) {
            const clipboardData = event.clipboardData || window.clipboardData;
            const pastedData = clipboardData.getData('Text');

            // Check if pasted data contains non-numeric characters or a decimal point
            if (isNaN(pastedData) || pastedData.includes('.')) {
                event.preventDefault();
                alert("Only whole numbers are allowed. Decimals or non-numeric values are not permitted.");
            }
        }
        function loadfflist() {
            $.ajax({
                type: "POST",
                url: "Order_booking_setuppage.aspx/loadffdetail",
                async: false,
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var stkdetail = JSON.parse(data.d) || [];
                    var Stks = $("#fflist");
                    Stks.empty();
                    if (stkdetail.length > 0) {
                        Stks.append('<option value="">--- Select FieldForce---</option>');
                        stkdetail.forEach(function (item) {
                            Stks.append('<option value="' + item.Sf_Code + '">' + item.Sf_Name + '</option>');
                        });
                    }
                    Stks.select2({
                        placeholder: "--- Select FieldForce---",
                        allowClear: true
                    });
                },
                error: function (response) { }
            });
        }
         function openwin() {
           
            var mode = $('#modeSelect').val();
            if (mode == 4) {
                $('#commonfield').show();
                $('#minordval').hide();
                $('#divordneed').hide();
                $('#divordtype').hide();
                getdivdetalist();
            } else if (mode == 3) {
                var sfcode = $("#fflist").val();
            if (sfcode == '') {
                alert('select Field Force...'); return false;
            }
            $('#loaderwrapper').show();
                $('#minordval').show();
                $('#commonfield').hide();
                $('#divordneed').hide();
                $('#divordtype').hide();
                loadsflist(sfcode);
            }
            else if (mode == 1) {
                 var sfcode = $("#fflist").val();
            if (sfcode == '') {
                alert('select Field Force...'); return false;
            }
            $('#loaderwrapper').show();
                $('#minordval').hide();
                $('#commonfield').hide();
                $('#divordtype').hide();
                $('#divordneed').show();
                loadnednot(sfcode);
            }
            else if (mode == 2) {
                 var sfcode = $("#fflist").val();
            if (sfcode == '') {
                alert('select Field Force...'); return false;
            }
            $('#loaderwrapper').show();
                $('#minordval').hide();
                $('#commonfield').hide();
                $('#divordneed').hide();
                $('#divordtype').show();
                loadordtyp(sfcode);
            }
            $('#loaderwrapper').hide();
        }
        function loadsflist(sfcode) {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Order_booking_setuppage.aspx/loadsflist",
                async: false,
                data: "{'sfcode':'" + sfcode + "','divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var sflist = JSON.parse(data.d) || [];
                    if (sflist.length > 0) {
                        $('#ordmin tbody').html('');
                        var str = ''; let slno = 0;
                        for (var i = 0; i < sflist.length; i++) {
                            slno = i + 1;
                            str += '<tr><td>' + slno + '</td><td sfcode=' + sflist[i].Sf_Code + '>' + sflist[i].Sf_Name + '</td><td><input type="number" style="width:100px" id="pri' + slno + '" min="0" max="9999999" onkeyup="validatelen(this)" onkeypress="allowOnlyNumbers(event)"  onpaste="preventNonNumericPaste(event)" / ></td>' +
                                '<td><input type="number" style="width:100px" id="sec' + slno + '" onkeypress="allowOnlyNumbers(event)" min="0" max="9999999" onkeyup="validatelen(this)" onpaste="preventNonNumericPaste(event)" /></td><td><span style="color: red; font-weight: bold">' +
                                '<input id = "focnd' + slno + '" type = "radio" class="focond" name = "ordmin' + slno + '" value = "1" /> <label for="focnd' + slno + '">Yes</label></span ></td>' +
                                '<td><span style="color: red; font-weight: bold"><input id="foceend' + slno + '" class="foconnd" type="radio" name="ordmin' + slno + '" value="1" /><label for="foceend' + slno + '">No</label></span></td></tr>';
                        }
                        $('#ordmin tbody').append(str);
                    } else {
                        $('#ordmin tbody').html('');
                    }
                },
                error: function (response) { }
            });
            getfocminlist(sfcode);
        }
        function loadnednot(sfcode) {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Order_booking_setuppage.aspx/loadsflist",
                async: false,
                data: "{'sfcode':'" + sfcode + "','divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var sflist = JSON.parse(data.d) || [];
                    if (sflist.length > 0) {
                        $('#ordneedtbl tbody').html('');
                        var str = ''; let slno = 0;
                        for (var i = 0; i < sflist.length; i++) {
                            slno = i + 1;
                            str += '<tr><td>' + slno + '</td><td sfcode=' + sflist[i].Sf_Code + '>' + sflist[i].Sf_Name + '</td>' +
                                '<td><span style = "color: red; font - weight: bold" ><input id="ordneed' + slno + '" name="ordneedtbl' + slno + '" type="radio"  value="1" /><label for="ordneed' + slno + '">Needed</label></span ></td >' +
                                '<td><span style="color: red; font-weight: bold"><input id="ordnotneed' + slno + '" name="ordneedtbl' + slno + '" type="radio" value="1" /><label for="ordnotneed' + slno + '">Not Needed </label></span></td></tr>';
                        }
                        $('#ordneedtbl tbody').append(str);
                        bindCheckboxEvents();
                    } else {
                        $('#ordneedtbl tbody').html('');
                    }
                },
                error: function (response) { }
            });
            getneedlist(sfcode)

        }
        var sqlData = [];
        function getfulldata(sfcode) {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Order_booking_setuppage.aspx/getffsetlist",
                async: false,
                data: "{'sfcode':'" + sfcode + "','divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    sqlData = JSON.parse(data.d) || [];
                },
                error: function (response) { }
            });
        }
        function getneedlist(sfcode) {
            getfulldata(sfcode);
            var Divcode = '<%=Session["div_code"]%>';
            $('#ordneedtbl tbody tr').each(function () {
                const sfCode = $(this).find('td[sfcode]').attr('sfcode');
                const record = sqlData.find(item => item.Sf_Code === sfCode);

                if (record) {
                    if (record.Order_Needed === 0) {
                        $(this).find('input[id^="ordneed"]').prop('checked', true);
                    } else if (record.Order_Needed === 1) {
                        $(this).find('input[id^="ordnotneed"]').prop('checked', true);
                    }
                }
            });
        }
        function getordtyplist(sfcode) {
            getfulldata(sfcode);
            var Divcode = '<%=Session["div_code"]%>';
            $('#ordtyptbl tbody tr').each(function () {
                const sfCode = $(this).find('td[sfcode]').attr('sfcode');
                const record = sqlData.find(item => item.Sf_Code === sfCode);

                if (record) {
                    if (record.Pri_Sec_Needed === 0) {
                        $(this).find('input[id^="priord"]').prop('checked', true);
                    } else if (record.Pri_Sec_Needed === 1) {
                        $(this).find('input[id^="secord"]').prop('checked', true);
                    } else if (record.Pri_Sec_Needed === 2) {
                        $(this).find('input[id^="bothord"]').prop('checked', true);
                    } else {
                        $(this).find('input[id^="noord"]').prop('checked', true);
                    }
                }
            });
            updateOrderTypeMasterCheckboxes();
        }
        function getfocminlist(sfcode) {
            getfulldata(sfcode);
            var Divcode = '<%=Session["div_code"]%>';
            $('#ordmin tbody tr').each(function () {
                const sfCode = $(this).find('td[sfcode]').attr('sfcode');
                const record = sqlData.find(item => item.Sf_Code === sfCode);

                if (record) {
                    $(this).find("input[id^='pri']").val(record.Min_order_Value_pri);
                    $(this).find("input[id^='sec']").val(record.Min_Order_value_sec);
                    if (record.FOC_Needed === 0) {
                        $(this).find('input[id^="focnd"]').prop('checked', true);
                    } else if (record.FOC_Needed === 1) {
                        $(this).find('input[id^="foceend"]').prop('checked', true);
                    }
                }
            });
            updateOrderTypeMasterCheckboxes();
        }
        function getdivdetalist() {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Order_booking_setuppage.aspx/getdivsetlist",
                async: false,
                data: "{'divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var divdata = JSON.parse(data.d) || [];
                    if (divdata.length > 0) {
                        const prirateMapping = { 0: "priDistprice", 1: "priRetprice", 2: "priprice" };
                        const secrateMapping = { 0: "secDistprice", 1: "secRetprice", 2: "secprice" };
                        const approv = { 0: "need", 1: "notneed" }
                        const approveman = { "A": "adminonly", "F": "Linemanonly", "FA": "linemanadm", AU: "autoappr" };
                        const attach = { 0: "achneed", 1: "achnoneed" }
                        const discned = { 0: "discneed", 1: "discnoneed" }
                        //const disctypes = { "V": "valwise", "P": "percent" }
                        //const discpertyp = { "F": "fixdisc", "C": "cusdisc" }
                        const priradioId = prirateMapping[divdata[0].Rate_based_pri]; if (priradioId) { document.getElementById(priradioId).checked = true; }
                        const secradioId = secrateMapping[divdata[0].Rate_based_Sec]; if (secradioId) { document.getElementById(secradioId).checked = true; }
                        const approvId = approv[divdata[0].Approval_sys_Needed]; if (approvId) { document.getElementById(approvId).checked = true; }
                        if (divdata[0].Approval_sys_Needed == '0') { $('#manlev').show(); $('#manlev1').hide(); } else { $('#manlev').hide(); $('#manlev1').show(); }
                        const approvtypId = approveman[divdata[0].Type_of_Approval]; if (approvtypId) { document.getElementById(approvtypId).checked = true; }
                        const attachId = attach[divdata[0].Attachment_Needed]; if (attachId) { document.getElementById(attachId).checked = true; }
                        const discnedId = discned[divdata[0].Discount_Needed]; if (discnedId) { document.getElementById(discnedId).checked = true; }
                        //if (divdata[0].Discount_Needed == '0') {
                        //    $('#disctys').show();
                        //    const disctypesId = disctypes[divdata[0].type_of_discount]; if (disctypesId) { document.getElementById(disctypesId).checked = true; }
                        //    if (divdata[0].type_of_discount == 'P') {
                        //        $('#dic').show();
                        //        const discpertypsId = discpertyp[divdata[0].Percentage_type]; if (discpertypsId) { document.getElementById(discpertypsId).checked = true; }
                        //        $('#dicpfic').val(divdata[0].Percentage_value); const dicpfic = document.getElementById("dicpfic");
                        //        if (divdata[0].Percentage_type == "F") { const dicpfic = document.getElementById("dicpfic"); dicpfic.removeAttribute("readonly"); }
                        //        else {dicpfic.value = '';dicpfic.setAttribute("readonly", "readonly"); }

                        //    } else { $('#dic').hide(); }
                        //} else {
                        //    $('#disctys').hide();
                        //}

                    }
                    else {
                        $('#tagvis').show();
                    }
                },
                error: function (response) { }
            });
        }
        document.addEventListener("DOMContentLoaded", () => {
            const primtotInput = document.getElementById("primtot");
            const sectotInput = document.getElementById("sectot");
            const rows = $("#ordmin tbody tr").length;     
            primtotInput.addEventListener("input", () => {
                const rows = $("#ordmin tbody tr").length;
                const value = primtotInput.value;
                if (value < 0) { value = 0; }
                if (value.length > 7) { value = value.slice(0, 7); }
                for (let i = 1; i <= rows; i++) {
                    const priInput = document.getElementById(`pri${i}`);
                    if (priInput) {
                        priInput.value = value;
                    }
                }
            });

            sectotInput.addEventListener("input", () => {
                const value = sectotInput.value;
                if (value < 0) { value = 0; }
                if (value.length > 7) { value = value.slice(0, 7); }
                const rows = $("#ordmin tbody tr").length;
                for (let i = 1; i <= rows; i++) {
                    const secInput = document.getElementById(`sec${i}`);
                    if (secInput) {
                        secInput.value = value;
                    }
                }
            });
        });
        function bindCheckboxEvents() {
            const ordneedAll = $("#ordneed");
            const ordnotneedAll = $("#ordnotneed");
            const rows = $("#ordneedtbl tbody tr");

            rows.each(function () {
                const ordneed = $(this).find("input[id^='ordneed']");
                const ordnotneed = $(this).find("input[id^='ordnotneed']");

                ordneed.on("change", function () {
                    if ($(this).is(":checked")) {
                        ordnotneed.prop("checked", false);
                    }
                    updateMasterCheckboxes();
                });

                ordnotneed.on("change", function () {
                    if ($(this).is(":checked")) {
                        ordneed.prop("checked", false);
                    }
                    updateMasterCheckboxes();
                });
            });

            ordneedAll.on("change", function () {
                if ($(this).is(":checked")) {
                    rows.each(function () {
                        const ordneed = $(this).find("input[id^='ordneed']");
                        const ordnotneed = $(this).find("input[id^='ordnotneed']");
                        ordneed.prop("checked", true);
                        ordnotneed.prop("checked", false);
                        updateMasterCheckboxes();
                    });
                }
            });

            ordnotneedAll.on("change", function () {
                if ($(this).is(":checked")) {
                    rows.each(function () {
                        const ordneed = $(this).find("input[id^='ordneed']");
                        const ordnotneed = $(this).find("input[id^='ordnotneed']");
                        ordnotneed.prop("checked", true);
                        ordneed.prop("checked", false);
                        updateMasterCheckboxes();
                    });
                }
            });

            function updateMasterCheckboxes() {
                const allNeeded = rows.find("input[id^='ordneed']").length === rows.find("input[id^='ordneed']:checked").length;
                const allNotNeeded = rows.find("input[id^='ordnotneed']").length === rows.find("input[id^='ordnotneed']:checked").length;

                ordneedAll.prop("checked", allNeeded);
                ordnotneedAll.prop("checked", allNotNeeded);
            }
        }
        function loadordtyp(sfcode) {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Order_booking_setuppage.aspx/loadsflist",
                async: false,
                data: "{'sfcode':'" + sfcode + "','divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var sflist = JSON.parse(data.d) || [];
                    if (sflist.length > 0) {
                        $('#ordtyptbl tbody').html('');
                        var str = '';
                        let slno = 0;
                        for (var i = 0; i < sflist.length; i++) {
                            slno = i + 1;
                            str += '<tr><td>' + slno + '</td><td sfcode=' + sflist[i].Sf_Code + '>' + sflist[i].Sf_Name + '</td>' +
                                '<td><span style="color: red; font-weight: bold">' +
                                '<input id="noord' + slno + '" class="noordonly" name="ordtyp' + slno + '" type="radio" value="-1" />' +
                                '<label for="noord' + slno + '">No Need</label></span></td>' +
                                '<td><span style="color: red; font-weight: bold">' +
                                '<input id="priord' + slno + '" class="prionly" name="ordtyp' + slno + '" type="radio" value="0" />' +
                                '<label for="priord' + slno + '">Primary</label></span></td>' +
                                '<td><span style="color: red; font-weight: bold">' +
                                '<input id="secord' + slno + '" class="seconly" name="ordtyp' + slno + '" type="radio" value="1" />' +
                                '<label for="secord' + slno + '">Secondary</label></span></td>' +
                                '<td><span style="color: red; font-weight: bold">' +
                                '<input id="bothord' + slno + '" class="bothof" name="ordtyp' + slno + '" type="radio" value="2" />' +
                                '<label for="bothord' + slno + '">Both</label></span></td></tr>';
                        }
                        $('#ordtyptbl tbody').append(str);
                    } else {
                        $('#ordtyptbl tbody').html('');
                    }
                },
                error: function (response) { }
            });
            getordtyplist(sfcode);
        }

        document.addEventListener("DOMContentLoaded", function () {
            const NoForAll = document.getElementById("noordtot");
            const primaryForAll = document.getElementById("priordtot");
            const secondaryForAll = document.getElementById("secordtot");
            const bothForAll = document.getElementById("bothordtot");
            const focndall = document.getElementById("focndall");
            const focnndall = document.getElementById("focnndall");

            NoForAll.addEventListener("change", function () {
                if (this.checked) {
                    primaryForAll.checked = false;
                    secondaryForAll.checked = false;
                    bothForAll.checked = false;
                    toggleColumnRadios("noordonly", true);
                }
                //else {
                //    toggleColumnRadios("prionly", false);
                //}
            });
            primaryForAll.addEventListener("change", function () {
                if (this.checked) {
                    NoForAll.checked = false;
                    secondaryForAll.checked = false;
                    bothForAll.checked = false;
                    toggleColumnRadios("prionly", true);
                }
                //else {
                //    toggleColumnRadios("prionly", false);
                //}
            });

            secondaryForAll.addEventListener("change", function () {
                if (this.checked) {
                    NoForAll.checked = false;
                    primaryForAll.checked = false;
                    bothForAll.checked = false;
                    toggleColumnRadios("seconly", true);
                }
                //else {
                //    toggleColumnRadios("seconly", false);
                //}
            });

            bothForAll.addEventListener("change", function () {
                if (this.checked) {
                    NoForAll.checked = false;
                    primaryForAll.checked = false;
                    secondaryForAll.checked = false;
                    toggleColumnRadios("bothof", true);
                }
                //else {
                //    toggleColumnRadios("bothof", false);
                //}
            });
            focndall.addEventListener("change", function () {
                if (this.checked) {
                    focnndall.checked = false;
                    toggleColumnRadiosfoc("focond", true);
                }
                //else {
                //    toggleColumnRadios("bothof", false);
                //}
            });
            focnndall.addEventListener("change", function () {
                if (this.checked) {
                    focndall.checked = false;
                    toggleColumnRadiosfoc("foconnd", true);
                }
                //else {
                //    toggleColumnRadios("bothof", false);
                //}
            });
            // Function to toggle radio buttons in the column
            function toggleColumnRadios(className, isChecked) {
                const rows = document.querySelectorAll('#ordtyptbl tbody tr');
                rows.forEach(row => {
                    const radio = row.querySelector(`.${className}`);
                    if (radio) {
                        radio.checked = isChecked;
                    }
                });
            }
            function toggleColumnRadiosfoc(className, isChecked) {
                const rows = document.querySelectorAll('#ordmin tbody tr');
                rows.forEach(row => {
                    const radio = row.querySelector(`.${className}`);
                    if (radio) {
                        radio.checked = isChecked;
                    }
                });
            }

        });
        function updateOrderTypeMasterCheckboxes() {
            const allNoord = $("input[class='noordonly']").length === $("input[class='noordonly']:checked").length;
            const allPrimary = $("input[class='prionly']").length === $("input[class='prionly']:checked").length;
            const allSecondary = $("input[class='seconly']").length === $("input[class='seconly']:checked").length;
            const allBoth = $("input[class='bothof']").length === $("input[class='bothof']:checked").length;

            $("#noordtot").prop("checked", allNoord);
            $("#priordtot").prop("checked", allPrimary);
            $("#secordtot").prop("checked", allSecondary);
            $("#bothordtot").prop("checked", allBoth);
        }
        function updatefocMasterCheckboxes() {
            const focndall = $("input[class='focond']").length === $("input[class='focond']:checked").length;
            const focnndall = $("input[class='foconnd']").length === $("input[class='foconnd']:checked").length;
            $("#focndall").prop("checked", focndall);
            $("#focnndall").prop("checked", focnndall);
        }

        $(document).on("change", "input[class='noordonly'],input[class='prionly'], input[class='seconly'], input[class='bothof']", function () {
            updateOrderTypeMasterCheckboxes();
        });
        $(document).on("change", "input[class='focond'], input[class='foconnd']", function () {
            updatefocMasterCheckboxes();
        });

        //$("#priordtot").on("change", function () {
        //    const isChecked = $(this).is(":checked");
        //    $("input[class='prionly']"  ).prop("checked", isChecked);
        //});

        //$("#secordtot").on("change", function () {
        //    const isChecked = $(this).is(":checked");
        //    $("input[class='seconly']").prop("checked", isChecked);
        //});

        //$("#bothordtot").on("change", function () {
        //    const isChecked = $(this).is(":checked");
        //    $("input[class='bothof']").prop("checked", isChecked);
        //});

        function Saveordneed() {
            const rows = document.querySelectorAll('#ordneedtbl tbody tr');
            const data = [];
            let allRowsValid = true;

            for (let i = 0; i < rows.length; i++) {
                const row = rows[i];
                const sfCode = row.querySelector('td[sfcode]').getAttribute('sfcode');
                const name = row.querySelector('td[sfcode]').textContent.trim();
                const neededChecked = row.querySelector('input[id^="ordneed"]').checked;
                const notNeededChecked = row.querySelector('input[id^="ordnotneed"]').checked;


                if (!neededChecked && !notNeededChecked) {
                    alert("Row with Fieldforce " + name + " is fully unchecked. Please make a selection for each row.");
                    allRowsValid = false;
                    break;
                }

                let needStatus = null;
                if (neededChecked) {
                    needStatus = 0;
                } else if (notNeededChecked) {
                    needStatus = 1;
                }

                data.push({ sfCode, name, needStatus });
            }

            if (allRowsValid) {
                console.log("All rows are valid:", data);
                var Divcode = '<%=Session["div_code"]%>';
                if (Divcode == '') {
                    window.location.href = '../index.aspx';
                }
                $.ajax({
                    type: "POST",
                    url: "Order_booking_setuppage.aspx/Saveordneed",
                    async: false,
                    data: "{'data':'" + JSON.stringify(data) + "','div_code':'" + Divcode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        var messaege = data.d;
                        if (messaege == 'Success') {
                            alert('Updated Successfully..');
                            return false;
                            // window.location.reload();
                        }
                    },
                    error: function (response) { }
                });
            }

        }
        function Saveordtypes() {
            const rows = document.querySelectorAll('#ordtyptbl tbody tr');
            const data = [];
            let allRowsValid = true;

            for (let i = 0; i < rows.length; i++) {
                const row = rows[i];
                const sfCode = row.querySelector('td[sfcode]').getAttribute('sfcode');
                const name = row.querySelector('td[sfcode]').textContent.trim();
                const primonly = row.querySelector('input[id^="priord"]').checked;
                const secoonly = row.querySelector('input[id^="secord"]').checked;
                const bothneeds = row.querySelector('input[id^="bothord"]').checked;


                //if (!primonly && !secoonly && !bothneeds) {
                //    alert("Row with Fieldforce " + name + " is fully unchecked. Please make a selection for each row.");
                //    allRowsValid = false;
                //    break;
                //}

                let needStatus = null;
                if (primonly) {
                    needStatus = 0;
                } else if (secoonly) {
                    needStatus = 1;
                } else if (bothneeds) {
                    needStatus = 2;
                } else {
                    needStatus = -1;
                }

                data.push({ sfCode, name, needStatus });
            }

            if (allRowsValid) {
                console.log("All rows are valid:", data);
                var Divcode = '<%=Session["div_code"]%>';
                if (Divcode == '') {
                    window.location.href = '../index.aspx';
                }
                $.ajax({
                    type: "POST",
                    url: "Order_booking_setuppage.aspx/Saveordtyp",
                    async: false,
                    data: "{'data':'" + JSON.stringify(data) + "','div_code':'" + Divcode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        var messaege = data.d;
                        if (messaege == 'Success') {
                            alert('Updated Successfully..');
                            return false;
                           // window.location.reload();
                        }
                    },
                    error: function (response) { }
                });
            }
        }
        function Saveminfoc() {
            const rows = document.querySelectorAll('#ordmin tbody tr');
            const data = [];
            let allRowsValid = true;

            for (let i = 0; i < rows.length; i++) {
                const row = rows[i];
                const sfCode = row.querySelector('td[sfcode]').getAttribute('sfcode');
                const name = row.querySelector('td[sfcode]').textContent.trim();
                const primin = row.querySelector('input[id^="pri"]').value === '' ? 0 : parseFloat(row.querySelector('input[id^="pri"]').value);
                const secmin = row.querySelector('input[id^="sec"]').value === '' ? 0 : parseFloat(row.querySelector('input[id^="sec"]').value);
                const focneeds = row.querySelector('input[id^="focnd"]').checked;
                const focnneeds = row.querySelector('input[id^="foceend"]').checked;


                if (!focneeds && !focnneeds) {
                    alert("Fieldforce " + name + " is fully unchecked. Please make a selection for this row.");
                    allRowsValid = false;
                    break;
                }

                let needStatus = null;
                if (focneeds) {
                    needStatus = 0;
                } else if (focnneeds) {
                    needStatus = 1;
                }

                data.push({ sfCode, name, primin, secmin, needStatus });
            }
            if (allRowsValid) {
                console.log("All rows are valid:", data);
                var Divcode = '<%=Session["div_code"]%>';
                if (Divcode == '') {
                    window.location.href = '../index.aspx';
                }
                $.ajax({
                    type: "POST",
                    url: "Order_booking_setuppage.aspx/Saveminfoc",
                    async: false,
                    data: "{'data':'" + JSON.stringify(data) + "','div_code':'" + Divcode + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        var messaege = data.d;
                        if (messaege == 'Success') {
                            alert('Updated Successfully..');
                            return false;
                            // window.location.reload();
                        }
                    },
                    error: function (response) { }
                });
            }
        }

        function Savecommon() {
            var arrau = [];
            var prirateval = document.querySelector('input[name="rdotarfix"]:checked').value;
            var secrateval = document.querySelector('input[name="secondrate"]:checked').value;
            var attachment = document.querySelector('input[name="attach"]:checked').value;
            var approval = document.querySelector('input[name="approvman"]:checked').value;
            var approvtype = '';
            if (approval == '1') { approvtype = 'AU' }
            else { approvtype = document.querySelector('input[name="Approv"]:checked').value; }
            var discned = document.querySelector('input[name="disc"]:checked').value;
            var disctype = '';
            //if (discned == '0') { disctype = document.querySelector('input[name="disctyp"]:checked').value; }
            //else { disctype = null; }

            var perctyps = '';
            //if (disctype == 'P') { perctyps = document.querySelector('input[name="perctyps"]:checked').value; }
            //else { perctyps = null; }
            var percval = 0;
            //var percval = $('#dicpfic').val() === '' ? null : $('#dicpfic').val();

            arrau.push({ prirateval, secrateval, attachment, approval, approvtype, discned, disctype, perctyps, percval });

            console.log(arrau);
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Order_booking_setuppage.aspx/Savecommon",
                async: false,
                data: "{'data':'" + JSON.stringify(arrau) + "','div_code':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var messaege = data.d;
                    if (messaege == 'Success') {
                        alert('Updated Successfully..');
                        return false;
                        // window.location.reload();
                    }
                },
                error: function (response) { }
            });
        }

    </script>


</head>
<body>
    

    <form id="form1" runat="server">
        <div>
            <ucl:Menu ID="menu1" runat="server" />
            <div id="loaderwrapper" class="loader-wrapper" styl="display:none;">
                <div class="loaders" style="width: 250px;">
                    <img src="../images/orderbook/spinner-2.gif" alt="Loading..." style="width: 100px; height: 100px;" /><br />
                    <label style="font-weight: bolder;">Loading.....</label>
                </div>
            </div>
            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-11">
                        <h3 style="text-align: center">Order Booking Setup</h3>
                        <div class="row">
                            <div class="col-lg-3"></div>
                            <div class="col-lg-6">
                                <label>Mode</label>
                                <select id="modeSelect" style="margin-left: 39px;">
                                    <option value="0">--- Select ---</option>
                                    <option value="1">Order Booking</option>
                                    <option value="2">Order Type Needed</option>
                                    <option value="3">Min Order Value</option>
                                    <option value="4">Common</option>
                                </select>
                            </div>
                            <div class="col-lg-3"></div>
                        </div>
                        <div class="row" style="display: none" id="fieldrow">
                            <div class="col-lg-3"></div>
                            <div class="col-lg-6">
                                <label>FieldForce</label>
                               <select id="fflist"class="custom-select2" style="margin-left: 39px;width:490px;" data-live-search="true"></select>

                            </div>
                            <div class="col-lg-3"></div>
                        </div>
                        <div class="row" style="margin-top: 25px; text-align: center;">
                            <div class="col-lg-3"></div>
                            <div class="col-lg-6">
                                <button type="button" class="btn btn-primary" onclick="openwin()">Go</button>
                            </div>
                            <div class="col-lg-3"></div>
                        </div>

                    </div>
                </div>
            </div>
            <br />
            <div class="container home-section-main-body position-relative clearfix" id="commonfield" style="display: none">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <div class="row" style="margin-top: 25px; text-align: center;">
                            <div class="col-lg-6">
                                <div class="card border-primary">
                                    <div class="card-header">
                                        <h6 class="card-title" style="float: inline-start">Rate Based</h6>
                                    </div>
                                    <div class="card-body">
                                        <div class="designation-area clearfix">
                                            <div class="single-des clearfix">
                                                <span id="Label2" class="label" style="float: inline-start">Primary Rate Based On</span>
                                                <br />
                                                <table id="rdotarfix" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td><span style="color: red; font-weight: bold">
                                                                <input id="priDistprice" type="radio" name="rdotarfix" value="0" checked="checked" /><label for="priDistprice">Distributor Price</label></span></td>
                                                        </tr>
                                                        <tr>
                                                            <td><span style="color: red; font-weight: bold">
                                                                <input id="priRetprice" type="radio" name="rdotarfix" value="1" /><label for="priRetprice">Retailer Price</label></span></td>
                                                        </tr>
                                                        <tr>
                                                            <td><span style="color: red; font-weight: bold">
                                                                <input id="priprice" type="radio" name="rdotarfix" value="2" /><label for="priprice">NSR Price</label></span></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>
                                            <div class="single-des clearfix">
                                                <span id="Label3" class="label" style="float: inline-start">Secondry Rate Based On</span>
                                                <br />
                                                <table id="secondrate" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td><span style="color: red; font-weight: bold">
                                                                <input id="secDistprice" type="radio" name="secondrate" value="0" /><label for="secDistprice">Distributor Price</label></span></td>
                                                        </tr>
                                                        <tr>
                                                            <td><span style="color: red; font-weight: bold">
                                                                <input id="secRetprice" type="radio" name="secondrate" value="1" checked="checked" /><label for="secRetprice">Retailer Price</label></span></td>
                                                        </tr>
                                                        <tr>
                                                            <td><span style="color: red; font-weight: bold">
                                                                <input id="secprice" type="radio" name="secondrate" value="2" /><label for="secprice">NSR Price</label></span></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <%--<div class="card border-primary">
                                    <div class="card-header">
                                        <h6 class="card-title" style="float: inline-start">Product Dispaly</h6>
                                    </div>
                                    <div class="card-body">
                                        <div class="designation-area clearfix">
                                            <div class="single-des clearfix">
                                                <span id="Label4" class="label" style="float: inline-start">Product Dispaly Based On</span>
                                                <br />
                                                <table id="prodalign" border="0">
                                                    <tbody>
                                                        <tr>
                                                            <td><span style="color: red; font-weight: bold">
                                                                <input id="proalig" type="radio" name="prodalign" value="1" /><label for="proalig">Product Wise</label></span></td>
                                                        </tr>
                                                        <tr>
                                                            <td><span style="color: red; font-weight: bold">
                                                                <input id="brdalig" type="radio" name="prodalign" value="2" /><label for="brdalig">Brand wise</label></span></td>
                                                        </tr>
                                                        <tr>
                                                            <td><span style="color: red; font-weight: bold">
                                                                <input id="grpalig" type="radio" name="prodalign" value="3" /><label for="grpalig">Group wise</label></span></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>--%>
                                <div class="card border-primary">
                                    <div class="card-header">
                                        <h6 class="card-title">Approval System</h6>
                                    </div>
                                    <div class="card-body">
                                        <div class="designation-area clearfix">
                                            <div class="single-des clearfix">
                                                <table id="approvman" border="0" style="width: 100%">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <label>Approval System</label></td>
                                                            <td style="width: 100px;"><span style="color: red; font-weight: bold; float: left;">
                                                                <input id="need" type="radio" name="approvman" value="0" /><label for="need">Needed</label></span></td>
                                                            <td style="width: 120px;"><span style="color: red; font-weight: bold; float: left;">
                                                                <input id="notneed" type="radio" name="approvman" value="1" checked="checked" /><label for="notneed">Not Needed</label></span></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                                <div  id="manlev">

                                                    <div class="single-des clearfix" >
                                                        <span id="Label5" class="label" style="float: inline-start">Approval System Based On</span>
                                                        <br />
                                                        <table id="Approv" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td><span style="color: red; font-weight: bold">
                                                                        <input id="adminonly" type="radio" name="Approv" value="A" checked="checked" /><label for="adminonly">Admin Only</label></span></td>
                                                                </tr>
                                                                <tr>
                                                                    <td><span style="color: red; font-weight: bold">
                                                                        <input id="Linemanonly" type="radio" name="Approv" value="F" /><label for="Linemanonly">Reporting Manager Only</label></span></td>
                                                                </tr>
                                                                <tr>
                                                                    <td><span style="color: red; font-weight: bold">
                                                                        <input id="linemanadm" type="radio" name="Approv" value="FA" /><label for="linemanadm">Reporting Manager + Admin</label></span></td>
                                                                </tr>

                                                            </tbody>
                                                        </table>
                                                    </div>
                                                </div>
                                                <div id="manlev1">
                                                    <div class="single-des clearfix" >
                                                        <span id="Label6" class="label" style="float: inline-start">Approval System Based On</span>
                                                        <br />
                                                        <table id="autApprov" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td><span style="color: red; font-weight: bold">
                                                                        <input id="autoappr" type="radio" name="autApprov" value="AU" checked="checked" /><label for="autoappr">Auto Approval</label></span></td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                    </div>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                            <div class="col-lg-6">
                                <div class="card border-primary">
                                    <div class="card-header">
                                        <h6 class="card-title">Attachment Need</h6>
                                    </div>
                                    <div class="card-body">
                                        <div class="designation-area clearfix">
                                            <div class="single-des clearfix">
                                                <table id="attach" border="0" style="width: 100%">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <label>Attachment before Submit</label></td>
                                                            <td style="width: 100px;"><span style="color: red; font-weight: bold; float: left;">
                                                                <input id="achneed" type="radio" name="attach" value="0" /><label for="achneed">Needed</label></span></td>
                                                            <td style="width: 120px;"><span style="color: red; font-weight: bold; float: left;">
                                                                <input id="achnoneed" type="radio" name="attach" value="1" checked="checked" /><label for="achnoneed">Not Needed</label></span></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                                <br />
                                <div class="card border-primary">
                                    <div class="card-header">
                                        <h6 class="card-title">Discount Need</h6>
                                    </div>
                                    <div class="card-body">
                                        <div class="designation-area clearfix">
                                            <div class="single-des clearfix">
                                                <table id="disc" border="0" style="width: 100%">
                                                    <tbody>
                                                        <tr>
                                                            <td>
                                                                <label>Discount For Order (Percentage)</label></td>
                                                            <td style="width: 100px;"><span style="color: red; font-weight: bold; float: left;">
                                                                <input id="discneed" type="radio" name="disc" value="0" /><label for="discneed">Needed</label></span></td>
                                                            <td style="width: 120px;"><span style="color: red; font-weight: bold; float: left;">
                                                                <input id="discnoneed" type="radio" name="disc" value="1" checked="checked" /><label for="discnoneed">Not Needed</label></span></td>
                                                        </tr>
                                                    </tbody>
                                                </table>
                                                <%--<div style="background-color: lightgrey; display: none;" id="disctys">

                                                    <div class="single-des clearfix" style="background-color: white">
                                                        <span id="Label7" class="label" style="float: inline-start">Discount Based On</span>
                                                        <br />
                                                        <table id="disctyp" border="0">
                                                            <tbody>
                                                                <tr>
                                                                    <td><span style="color: red; font-weight: bold">
                                                                        <input id="valwise" type="radio" name="disctyp" value="V" checked="checked" /><label for="valwise">Value wise</label></span></td>
                                                                </tr>
                                                                <tr>
                                                                    <td><span style="color: red; font-weight: bold">
                                                                        <input id="percent" type="radio" name="disctyp" value="P" /><label for="percent">Persentage wise</label></span></td>
                                                                </tr>
                                                            </tbody>
                                                        </table>
                                                        <div style="margin-left: 75px; display: none;" id="dic">
                                                            <table id="perctyps" border="0">
                                                                <tbody>
                                                                    <tr>
                                                                        <td><span style="color: red; font-weight: bold">
                                                                            <input id="fixdisc" type="radio" name="perctyps" value="F" checked="checked" /><label for="fixdisc">Fixed</label></span></td>
                                                                        <td>
                                                                            <input style="width: 50px; height: 25px;" type="number" min="0" max="99" id="dicpfic" /></td>
                                                                    </tr>
                                                                    <tr>
                                                                        <td colsapn="2"><span style="color: red; font-weight: bold">
                                                                            <input id="cusdisc" type="radio" name="perctyps" value="C" /><label for="cusdisc">Custom</label></span></td>
                                                                    </tr>
                                                                </tbody>
                                                            </table>
                                                        </div>
                                                    </div>
                                                </div>--%>
                                            </div>
                                        </div>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row">
                            
                            <div class="col-lg-4"></div>
                            <div class="col-lg-4" style="margin: 10px; text-align: center; /* padding: 0px; */">
                                <label style="text-align: center;color: red;font-size: 17px;display:none;" id="tagvis" >If you want to Enable Order Booking Setup Kindly Save before leaving the Page...</label><br />
                                <button type="button" onclick="Savecommon()" style="margin: 10px; background: cornflowerblue; border-radius: 6px; width: 78px; color: white; border: 0.5px solid grey;">Save</button>
                            </div>
                            <div class="col-lg-4"></div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container home-section-main-body position-relative clearfix" id="minordval" style="display: none">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <table style="width: 100%" id="ordmin">
                            <thead style="background: #f4f8fa;">
                                <tr style="height: 61px;">
                                    <td rowspan="2">S.No</td>
                                    <td rowspan="2">Field Force Name</td>
                                    <td>Min Pri-Order Value</td>
                                    <td>Min Sec-Order Value</td>
                                    <td colspan="2">FOC</td>
                                </tr>
                                <tr>
                                    <td>
                                        <input type="number" style="width: 100px" id="primtot" min="0" max="9999999" onkeyup="validatelen(this)" onkeypress="allowOnlyNumbers(event)" onpaste="preventNonNumericPaste(event)" /></td>
                                    <td>
                                        <input type="number" style="width: 100px" id="sectot" min="0" max="9999999" onkeyup="validatelen(this)"  onkeypress="allowOnlyNumbers(event)" onpaste="preventNonNumericPaste(event)" /></td>
                                    <td><span style="color: red; font-weight: bold">
                                        <input id="focndall" type="checkbox" name="ordmin" value="0" /><label for="focndall">Yes</label></span></td>
                                    <td><span style="color: red; font-weight: bold">
                                        <input id="focnndall" type="checkbox" name="ordmin" value="1" /><label for="focnndall">No</label></span></td>
                                </tr>
                            </thead>
                            <tbody></tbody>
                        </table>
                        <div class="row">
                            <div class="col-lg-4"></div>
                            <div class="col-lg-4" style="margin: 10px; text-align: center; /* padding: 0px; */">
                                <button type="button" onclick="Saveminfoc()" style="margin: 10px; background: cornflowerblue; border-radius: 6px; width: 78px; color: white; border: 0.5px solid grey;">Save</button>
                            </div>
                            <div class="col-lg-4"></div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container home-section-main-body position-relative clearfix" id="divordneed" style="display: none">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <table style="width: 100%" id="ordneedtbl">
                            <thead style="background: #f4f8fa;">
                                <tr style="height: 61px;">
                                    <td rowspan="2">S.No</td>
                                    <td rowspan="2">Field Force Name</td>
                                    <td>Needed</td>
                                    <td>Not Needed</td>
                                </tr>
                                <tr>
                                    <td>
                                        <span style="color: red; font-weight: bold">
                                            <input id="ordneed" name="ordneedtbltot" type="radio" value="1" /><label for="ordneed">Needed for all</label></span></td>
                                    <td>
                                        <span style="color: red; font-weight: bold">
                                            <input id="ordnotneed" name="ordneedtbltot" type="radio" value="1" /><label for="ordnotneed">Not Needed for all</label></span></td>
                                </tr>
                            </thead>
                            <tbody></tbody>
                        </table>
                        <div class="row">
                            <div class="col-lg-4"></div>
                            <div class="col-lg-4" style="margin: 10px; text-align: center; /* padding: 0px; */">
                                <button type="button" onclick="Saveordneed()" style="margin: 10px; background: cornflowerblue; border-radius: 6px; width: 78px; color: white; border: 0.5px solid grey;">Save</button>
                            </div>
                            <div class="col-lg-4"></div>
                        </div>
                    </div>
                </div>
            </div>
            <div class="container home-section-main-body position-relative clearfix" id="divordtype" style="display: none">
                <div class="row justify-content-center">
                    <div class="col-lg-12">
                        <table style="width: 100%" id="ordtyptbl">
                            <thead style="background: #f4f8fa;">
                                <tr style="height: 61px;">
                                    <td rowspan="2">S.No</td>
                                    <td rowspan="2">Field Force Name</td>
                                    <td>Not Need</td>
                                    <td>Primary</td>
                                    <td>Secondary</td>
                                    <td>Both</td>
                                </tr>
                                <tr>
                                    <td>
                                        <span style="color: red; font-weight: bold">
                                            <input id="noordtot" name="ordtyptbl" type="checkbox" value="1" /><label for="noordtot">No Need for all</label></span></td>
                                    <td>
                                        <span style="color: red; font-weight: bold">
                                            <input id="priordtot" name="ordtyptbl" type="checkbox" value="1" /><label for="priordtot">Primary for all</label></span></td>
                                    <td>
                                        <span style="color: red; font-weight: bold">
                                            <input id="secordtot" name="ordtyptbl" type="checkbox" value="1" /><label for="secordtot">Secondary for all</label></span></td>
                                    <td>
                                        <span style="color: red; font-weight: bold">
                                            <input id="bothordtot" name="ordtyptbl" type="checkbox" value="1" /><label for="bothordtot">Both for all</label></span></td>
                                </tr>
                            </thead>
                            <tbody></tbody>
                        </table>
                        <div class="row">
                            <div class="col-lg-4"></div>
                            <div class="col-lg-4" style="margin: 10px; text-align: center; /* padding: 0px; */">
                                <button type="button" onclick="Saveordtypes()" style="margin: 10px; background: cornflowerblue; border-radius: 6px; width: 78px; color: white; border: 0.5px solid grey;">Save</button>
                            </div>
                            <div class="col-lg-4"></div>
                        </div>
                    </div>
                </div>
            </div>
            <br />
            <%--<div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center">
                    <div class="col-lg-11">
                       
                    </div>
                </div>
            </div>--%>
        </div>
        
<script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js"></script>
    </form>
</body>
</html>

