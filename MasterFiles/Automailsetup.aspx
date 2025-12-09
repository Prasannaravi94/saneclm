<%@ Page Title="" Language="C#" AutoEventWireup="true" CodeFile="Automailsetup.aspx.cs" Inherits="MasterFiles_Automailsetup" %>

<%--<%@ Register Src="~/UserControl/MenuUserControl.ascx" TagName="Menu" TagPrefix="ucl" %>--%>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">

<html xmlns="http://www.w3.org/1999/xhtml">
<head id="Head1" runat="server">
    <title>Auto Mail Setup</title>
    <script type="text/javascript" src="https://ajax.googleapis.com/ajax/libs/jquery/1.8.3/jquery.min.js"></script>
    <link rel="stylesheet" href="https://maxcdn.bootstrapcdn.com/bootstrap/3.4.1/css/bootstrap.min.css">
    <link href="../css/automailsetup.css" rel="stylesheet" type="text/css" />
    <script src="/JsFiles/jquery.multiselect.js" type="text/javascript"></script>

    <script src="https://cdnjs.cloudflare.com/ajax/libs/multi-select/0.9.12/js/jquery.multi-select.min.js"></script>
    <link href="../../css/jquery.multiselect.css" rel="stylesheet" />

    <script type="text/javascript">
        var mailrpt = [], rptnames = '', selectedManagers = [], mgrsf = [], mgrrepos = [], designationsArray = [], managerDetails = [], rulesetup=[], selstates=[], subfdi = [], states = [], datesfo = '';
        let setuprule = 0;

        const repodata = [
            { sl_no: 1, report_name: 'Coverage Analysis', date: '', mode: '', checked: false },
            { sl_no: 2, report_name: 'Missed Call Report', date: '', mode: '', checked: false },
            { sl_no: 3, report_name: 'Visit - Drs', date: '', mode: '', checked: false },
            { sl_no: 4, report_name: 'Daywise DCR - Dump', date: '', mode: '', checked: false },
            { sl_no: 5, report_name: 'Call wise DCR - Dump', date: '', mode: '', checked: false },
            { sl_no: 6, report_name: 'Call Average', date: '', mode: '', checked: false },
            { sl_no: 7, report_name: 'Sample Issued - Fieldforce wise', date: '', mode: '', checked: false },
            { sl_no: 8, report_name: 'Input Issued - Fieldforce wise', date: '', mode: '', checked: false },
            { sl_no: 9, report_name: 'Visit at a glance', date: '', mode: '', checked: false },
            { sl_no: 10, report_name: 'Campaign Dr Visit-Dump', date: '', mode: '', checked: false },
            { sl_no: 11, report_name: 'TP Dump', date: '', mode: '', checked: false },
            { sl_no: 12, report_name: 'DCR _ Analysis Dump', date: '', mode: '', checked: false },
        ];

        function createRow(item) {

            return `
           
                <tr>
                    <td idno="${item.sl_no + 12}">${item.sl_no}</td>
                    <td>${item.report_name}</td>
                    <td><input type="date" class="sdate mgrdate" value="${item.date}" readonly ></td>
                    <td>
                        <select style="height:35px;" class="mode formselect" disabled>
                            <option value="">--Select--</option>
                            <option value="D" ${item.mode === 'D' ? 'selected' : ''}>Daily</option>
                            <option value="W" ${item.mode === 'W' ? 'selected' : ''}>Weekly</option>
                            <option value="B" ${item.mode === 'B' ? 'selected' : ''}>Bimonthly</option>
                            <option value="M" ${item.mode === 'M' ? 'selected' : ''}>Monthly</option>
                            /*<option value="Q" ${item.mode === 'Q' ? 'selected' : ''}>Quarterly</option>*/
                        </select>
                    </td>
                    <td>
                        <div class="toggle-switch">
                            <input type="checkbox" id='toggle${item.sl_no}' class="toggle-checkbox" ${item.checked ? 'checked' : ''}>
                            <label for ='toggle${item.sl_no}' class="toggle-label">
                                <span class="toggle-inner"></span>
                                <span class="toggle-knob"></span>
                            </label>
                        </div>
                    </td>
                </tr>
            `;
        }


        $(document).ready(function () {

            $('.loading').show();
            loaddata(); loadmgrrepo();
            loadrptnmes();
            loadsubdiv(); loadstates(); loaddatesdro(); loaddatemnro(); loadrulesetup();

            //var dateInputs = document.querySelectorAll('.sdate');
            //var today = new Date().toISOString().split("T")[0];

            //dateInputs.forEach(function (input) {
            //    input.min = today;
            //});

            //dateInputs.forEach(function (input) {
            //    input.addEventListener('keydown', function (e) {
            //        e.preventDefault(); // Prevents any keyboard input
            //    });
            //});

            var dateInput = document.querySelectorAll('.mgrdate');
            var today = new Date().toISOString().split("T")[0];

            dateInput.forEach(function (input) {
                input.min = today;
            });

            dateInput.forEach(function (input) {
                input.addEventListener('keydown', function (e) {
                    e.preventDefault(); // Prevents any keyboard input
                });
            });

            $('#datatab tbody').on('change', '.toggle-checkbox', function () {
                var sdate = $(this).closest('tr').find('.sdate').val();
                var mode = $(this).closest('tr').find('.mode').val();
                var tom = $(this).closest('tr').find('.ddl-Box').attr('tomail');
                var ccm = $(this).closest('tr').find('.ddl-Box').attr('ccmail');
                var admcheckedCount = $('#datatab tbody .toggle-checkbox:checked').length;
                var checkedCount = $('#mgrdatatab tbody .toggle-checkbox:checked').length;
                const button = document.getElementById('start');
                if (button.style.display === 'none' || window.getComputedStyle(button).display === 'none') {
                    console.log('Button is hidden');
                } else {
                    alert('First You Must Start the AutoMail system...');
                    $(this).prop('checked', false);
                    return false;
                }
                if (this.checked) {
                    if (sdate !== "" && mode !== "" && (tom != "" || ccm != "")) {
                       
                        checkedCount = checkedCount + admcheckedCount;
                        if (checkedCount <= setuprule)
                        {
                            //activechange(idno, stat);
                            $('#admnot').html(admcheckedCount);
                        }
                        else {
                            $(this).prop('checked', false); $('#admnot').html(admcheckedCount-1);
                            alert('You Cannot activate more then '+setuprule+' Rule...Contact Admin....');
                            return false;
                        }
                        console.log("Toggle is ON for row: ", $(this).closest('tr').index(), sdate, mode);
                    } else {
                        alert("Select a start date and mode and Sending mail id both.");
                        $(this).prop('checked', false);
                        $('#admnot').html(admcheckedCount - 1);
                    }
                } else {
                    console.log("Toggle is OFF for row: ", $(this).closest('tr').index());
                    $('#admnot').html(admcheckedCount);
                }
            });
            $(document).on('change', '.mode', function () {
                var selectedMode = $(this).val();
                var rowIndex = $(this).closest('tr').index();
                console.log('Mode changed in row ' + rowIndex + ': ' + selectedMode);

            });
            $(document).on('change', '.sdate', function () {
                var selectedDate = $(this).val();
                var rowIndex = $(this).closest('tr').index();
                console.log('Start date changed in row ' + rowIndex + ': ' + selectedDate);

            });
            $('#mgrdatatab tbody').on('change', '.toggle-checkbox', function () {
                var stat = '';
                var idno = $(this).closest('tr').find('td[rulno]').attr('rulno');
                var isChecked = $(this).closest('tr').find('td:last-child .toggle-checkbox').is(':checked');
                if (isChecked == true) { stat = 0 } else { stat = 1 }
                var mgrcheckedCount = $('#mgrdatatab tbody .toggle-checkbox:checked').length;
                var admcheckedCount = $('#datatab tbody .toggle-checkbox:checked').length;
                var checkedCount = mgrcheckedCount + admcheckedCount;
                if (checkedCount <= setuprule) {
                    //activechange(idno, stat);
                    $('#mgrnot').html(mgrcheckedCount);
                }
                else {
                    $(this).prop('checked', false); $('#mgrnot').html(mgrcheckedCount - 1);
                    alert('You Cannot activate more then ' + setuprule +' Rule...Contact Admin....');
                    return false;
                   
                }
            });
            var admcheckedCount = $('#datatab tbody .toggle-checkbox:checked').length; $('#admnot').html(admcheckedCount);
            var checkedCount = $('#mgrdatatab tbody .toggle-checkbox:checked').length; $('#mgrnot').html(checkedCount);
            $('.loading').hide()
        });
        function validdate() {
            var startDate = new Date($("#startdate").val());
            var endDate = new Date($("#enddate").val()); 
            startDate.setHours(0, 0, 0, 0);
            endDate.setHours(0, 0, 0, 0);
            if (!isNaN(startDate) && !isNaN(endDate)) {               
                if (endDate < startDate) {
                    alert("End date cannot be earlier than start date!"); $("#enddate").val('');
                }
                else if (endDate.getTime() === startDate.getTime()) {  // Compare dates only
                    alert("End Date cannot be the same as Start Date!");
                    $("#enddate").val('');
                }
                else {
                    console.log("Dates are valid");
                }
            } 
        }
       <%-- function activechange(idno, stat) {
            var Divcode = '<%=Session["div_code"]%>';
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/activechange",
                async: false,
                data: "{'divcode':'" + Divcode + "','idno':'" + idno + "','stat':'" + stat + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var messaege = data.d;
                    if (messaege == 'Success') {
                        if (stat == 0) {
                            alert('Rule Activated Successfully');
                            return false;
                        } else {
                            alert('Rule Deactivated Successfully');
                            return false;
                        }
                    }
                },
                error: function (response) { }
            });
        }--%>

        function loaddata() {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/loaddata",
                async: false,
                data: "{'divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    mailrpt = JSON.parse(data.d) || [];
                    if (mailrpt.length > 0) {
                        Loadtable();
                    } else {
                        const tableBody = document.getElementById('table-body');
                        repodata.forEach(item => {
                            tableBody.innerHTML += createRow(item);
                        });
                    }
                },
                error: function (response) {
                    var errorMessage = JSON.parse(response.responseText).Message;
                    if (errorMessage === "Invalid object name 'Mas_AutoMail'.") {
                        const tableBody = document.getElementById('table-body');
                        repodata.forEach(item => {
                            tableBody.innerHTML += createRow(item);
                        });
                        console.log(errorMessage);
                    } else {
                        alert(errorMessage);
                        console.log(errorMessage);
                    }

                }
            });
        }
        function loadrulesetup() {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/loadrulesetup",
                async: false,
                data: "{'divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    rulesetup = JSON.parse(data.d) || [];     
                    if (rulesetup.length > 0) {
                        setuprule = rulesetup[0].No_Of_Rules;
                    }
                },
                error: function (response) {                   

                }
            });
        }
        function Loadtable() {
            $('#datatab').show();
            $('#save').show();
            $('#start').hide();
            $('#datatab thead').html('');
            hstr = '<th style="text-align: center">Sl No</th><th style="text-align: center">Report Name</th><th style="text-align: center">Starting Date</th><th style="text-align: center">Mode</th><th style="text-align: center;width: 135px;">Mail Ids</th><th style="text-align: center">Status</th>';
            $('#datatab thead').append(hstr);
            $('#datatab tbody').html('');
            var str = '';
            var slnum = 1;
            for (var i = 0; i < mailrpt.length; i++) {
                slnum = i + 1;
                var uniqueId = 'toggle' + i;
                var sdateValue = '';
                if (mailrpt[i].Starting_Date != '1900-01-01T00:00:00') {
                    sdateValue = mailrpt[i].Starting_Date ? mailrpt[i].Starting_Date.split('T')[0] : '';
                } else {
                    sdateValue = '';
                }
                var modeValue = mailrpt[i].Mode || '';
                var statusChecked = mailrpt[i].Status === '0' ? 'checked' : '';
                var mode = '<select style="height:35px;" class="mode formselect">' +
                    '<option value="">--Select--</option>' +
                    '<option value="D"' + (modeValue === 'D' ? ' selected' : '') + '>Daily</option>' +
                    '<option value="W"' + (modeValue === 'W' ? ' selected' : '') + '>Weekly</option>' +
                    '<option value="B"' + (modeValue === 'B' ? ' selected' : '') + '>Bimonthly</option>' +
                    '<option value="M"' + (modeValue === 'M' ? ' selected' : '') + '>Monthly</option>' +
                    /*'<option value="Q"' + (modeValue === 'Q' ? ' selected' : '') + '>Quarterly</option>' +*/
                    '</select>';
                var toggle = '<div class="toggle-switch">' +
                    '<input type="checkbox" id="' + uniqueId + '" class="toggle-checkbox" ' + statusChecked + '>' +
                    '<label for="' + uniqueId + '" class="toggle-label">' +
                    '<span class="toggle-inner"></span>' +
                    '<span class="toggle-knob"></span>' +
                    '</label></div>';


                var spantext = ((mailrpt[i].toaddr !== "") ? mailrpt[i].toaddr : '- To Mail ids -');


                var mails = '<div id="ddl_Dprd" class="ddl-Box wind" ccMail="' + mailrpt[i].ccaddr + '"  toMail="' + mailrpt[i].toaddr + '" data-dft="- To Mail ids -" style="width: 130px;margin-left: 2px;" onclick="toggleDiv(this)"><a href = "#" class="disp-selopt" ><span>' + spantext + '</span></a ></div >';
                str += '<tr><td idno=' + mailrpt[i].Sl_no + '>' + slnum + '</td>' +
                    '<td>' + mailrpt[i].Report_Name + '</td>' +
                    '<td><input type="date" class="sdate mgrdate" value="' + sdateValue + '" ></td>' +
                    '<td>' + mode + '</td><td>' + mails + '</td>' +
                    '<td>' + toggle + '</td></tr>';
            }

            $('#datatab tbody').append(str);
        }

        function backtourl() {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            } else {
                window.location.href = '../BasicMaster.aspx';
            }
        }
        function toggleDiv(element) {
            var rect = element.getBoundingClientRect();
            var wProdDiv = document.getElementById('wProd');
            $('.disp-selopt').removeClass('wactive');
            $("#wProd").addClass('active');
            var dispSelOpt = element.querySelector('.disp-selopt');
            if (dispSelOpt) {
                dispSelOpt.classList.add('wactive');
            }
            //$("#ddl_Dprd").find('.disp-selopt').addClass('wactive');
            wProdDiv.style.display = (wProdDiv.style.display === 'block' && wProdDiv === element.wProdDiv) ? 'none' : 'block';
            wProdDiv.style.top = (rect.top + window.scrollY + 40) + 'px';
            wProdDiv.style.left = (rect.left + window.scrollX - 275) + 'px';
            element.wProdDiv = wProdDiv;
            event.stopPropagation();
            setwindow(element);

        }
        function setwindow(element) {
            var tomailValue = element.getAttribute('tomail');
            var ccmailValue = element.getAttribute('ccmail');

            if (tomailValue) {
                var toMailsTable = document.getElementById('toMailsTable');
                toMailsTable.innerHTML = '<tr><th>Mail IDs</th><th>Delete</th></tr>';

                var tomailArray = tomailValue.split(',');
                tomailArray.forEach(function (mail) {
                    var newRow = toMailsTable.insertRow();
                    var cell1 = newRow.insertCell(0);
                    var cell2 = newRow.insertCell(1);
                    cell1.innerHTML = '<input type="text" value="' + mail + '"  style="padding: 3px;width: 286px;"/>';
                    cell2.innerHTML = '<button class="deleteRow" type="button">Delete</button>';
                });
            }
            else {
                resettomDiv()
            }
            if (ccmailValue) {
                var ccMailsTable = document.getElementById('ccMailsTable');
                ccMailsTable.innerHTML = '<tr><th>Mail Ids</th><th>delete</th></tr>';
                var ccmailArray = ccmailValue.split(',');
                ccmailArray.forEach(function (mail) {
                    var newRow = ccMailsTable.insertRow();
                    var cell1 = newRow.insertCell(0);
                    var cell2 = newRow.insertCell(1);
                    cell1.innerHTML = '<input type="text" value="' + mail + '"  style="padding: 3px;width: 286px;"/>';
                    cell2.innerHTML = '<button class="deleteRow" type="button">Delete</button>';
                });
            }
            else {
                resetccDiv()
            }
        }
        function resetccDiv() {
            var ccMailsTable = document.getElementById('ccMailsTable');
            while (ccMailsTable.rows.length > 1) {
                ccMailsTable.deleteRow(1);
            }
            addCCRows();
        }
        function resettomDiv() {
            var toMailsTable = document.getElementById('toMailsTable');
            while (toMailsTable.rows.length > 1) {
                toMailsTable.deleteRow(1);
            }
            addMaRow();
        }
        document.addEventListener('click', function (event) {

            if ($("#wProd").css("display") === "block") {
                var wProdDiv = document.getElementById('wProd');
                if (!event.target.closest('.ddl-Box') && !event.target.closest('#wProd')) {
                    closewin();
                }
            }
            //if ($("#mgrprod").css("display") === "block") {
            //    var wProdmgrDiv = document.getElementById('mgrprod');
            //    if (!event.target.closest('.ddl-Box') && !event.target.closest('#mgrprod')) {
            //        closewinmgr();
            //    }
            //}
        });

        function addMaRow() {
            var toTable = document.getElementById('toMailsTable');
            var newRow = toTable.insertRow();
            var cell1 = newRow.insertCell(0);
            var cell2 = newRow.insertCell(1);
            cell1.innerHTML = '<input type="text" style="padding: 3px;width: 286px;" />';
            cell2.innerHTML = '<button class="deleteRow" type="button">Delete</button>';
        }
        function addCCRows() {
            var ccTable = document.getElementById('ccMailsTable');
            var newRow = ccTable.insertRow();
            var cell1 = newRow.insertCell(0);
            var cell2 = newRow.insertCell(1);
            cell1.innerHTML = '<input type="text" style="padding: 3px;width: 286px;" />';
            cell2.innerHTML = '<button class="deleteRow" type="button">Delete</button>';
        }
        document.addEventListener('DOMContentLoaded', function () {
            document.addEventListener('click', function (event) {
                if (event.target && event.target.classList.contains('deleteRow')) {
                    var row = event.target.closest('tr');
                    var tableBody = row.parentNode;

                    // Check if the table has more than one row
                    if (tableBody.rows.length > 2) {
                        tableBody.removeChild(row);
                    } else {
                        alert("Cannot delete the last row");
                        return false;
                    }
                }
            });
        });

        function Savejobs() {
            $('.loading').show();
            var dataArray = [];
            $('#datatab tbody tr').each(function () {
                var $row = $(this);
                var slNo = $row.find('td:eq(0)').attr('idno');
                var reportName = $row.find('td:eq(1)').text();
                var startingDate = $row.find('td:eq(2) .sdate').val();
                var mode = $row.find('td:eq(3) .mode').val();
                var $ddlBox = $row.find('td:eq(4) .ddl-Box');
                var tomlid = $ddlBox.attr('tomail');
                var ccmlid = $ddlBox.attr('ccmail');
                var status = $row.find('td:eq(5) .toggle-checkbox').is(':checked');

                dataArray.push({
                    SlNo: slNo,
                    ReportName: reportName,
                    StartingDate: startingDate,
                    Mode: mode,
                    tomlid: tomlid,
                    ccmlid: ccmlid,
                    Status: status ? '0' : '1'
                });
            });
            var mgrdataArray = [];
            $('#mgrdatatab tbody tr').each(function () {
                var $row = $(this);
                var slNo = $row.find('td:eq(0)').attr('rulno');                
                var status = $row.find('td:eq(7) .toggle-checkbox').is(':checked');

                mgrdataArray.push({
                    SlNo: slNo,                    
                    Status: status ? '0' : '1'
                });
            });
            console.log(dataArray);
            var Divcode = '<%=Session["div_code"]%>';
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/savedata",
                async: false,
                data: "{'divcode':'" + Divcode + "','data':'" + JSON.stringify(dataArray) + "','mgrdata':'" + JSON.stringify(mgrdataArray) + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var messaege = data.d;
                    if (messaege == 'Success') {
                        alert('Auto Mail Created Successfully');
                        return false;
                    }

                },
                error: function (response) { }
            });
            $('.loading').hide();
        }
        function startjobs() {
            $('.loading').show();
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            document.getElementById("start").disabled = true;
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/createdata",
                async: false,
                data: "{'divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var messaege = data.d;
                    if (messaege == 'Success') {
                        window.location.reload();
                    }
                },
                error: function (response) { }
            });
            $('.loading').hide();
        }
        function savemails(e) {
            if (!e) e = event; var $se = (e.target ? e.target : e.srcElement);
            vld = true;
            lv = ''; tx = '';
            win = $($se).closest(".wind-o");


            var toMails = [];
            var toTable = document.getElementById('toMailsTable');
            var toInputs = toTable.querySelectorAll('input[type="text"]');
            for (var i = 0; i < toInputs.length; i++) {
                var input = toInputs[i];
                if (input.value != '') {
                    if (validateEmail(input.value)) {
                        if (input.value) {
                            toMails.push(input.value.trim());
                        }
                    } else {
                        alert('This is not a valid mail ID: "' + input.value + '"');
                        return false;
                    }
                }

            }
            var ccMails = [];
            var ccTable = document.getElementById('ccMailsTable');
            var ccInputs = ccTable.querySelectorAll('input[type="text"]');
            for (var j = 0; j < ccInputs.length; j++) {
                var input = ccInputs[j];
                if (input.value != '') {
                    if (validateEmail(input.value)) {
                        if (input.value) {
                            ccMails.push(input.value.trim());
                        }
                    } else {
                        alert('This is not a valid mail ID: "' + input.value + '"');
                        return false;
                    }
                }

            }
            var toMail = toMails.join(',');
            var ccMail = ccMails.join(',');

            dl = $('.disp-selopt.wactive').closest('.ddl-Box');
            $('.disp-selopt.wactive').find('span').text((toMail != '') ? toMail : $(dl).attr('data-dft'));
            $(dl).attr('toMail', toMail);
            $(dl).attr('ccMail', ccMail);
            var toggleCheckbox = $(dl).closest('tr').find('.toggle-checkbox');
            if (toMail == '') {
                toggleCheckbox.prop('checked', false);
                var admcheckedCount = $('#datatab tbody .toggle-checkbox:checked').length;
                $('#admnot').html(admcheckedCount);
                alert('Input atleast one mail Id....');
                return false;
            }
            closewin();
        }
        function validateEmail(email) {
            var regex = /^[a-zA-Z0-9._-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,6}$/;
            if (regex.test(email)) {
                return true;
            } else {
                return false;
            }
        }

        function closewin() {
            var wProdDiv = document.getElementById('wProd');
            $('.wind-o').removeClass('active');
            wProdDiv.style.display = 'none';
            $('.disp-selopt').removeClass('wactive');
        }
        function closewinmgr() {
            var wProdDiv = document.getElementById('mgrprod');
            $('.wind-o').removeClass('active');
            wProdDiv.style.display = 'none';
            $('#rulecreat').prop("disabled", false);
            $("#rulename").prop("readonly", false);
            $("#rptnme").prop("disabled", false);
            $('.disp-selopt').removeClass('wactive');
            clearfields();
            $('#edinw').html("");
        }
        function changeadmtab() {
            closewinmgr();
            $("#admusr").show(); //$("#save").show();
            $("#mgrusr").hide();
            $("#mgrtab").css("background-color", "");
            $("#admtab").css("background-color", "#b5b5b5");
        }
        function changemgrtab() {
            $("#mgrusr").show(); //$("#save").hide();
            $("#admusr").hide();
            $("#admtab").css("background-color", "");
            $("#mgrtab").css("background-color", "#b5b5b5");
        }
        function loadrptnmes() {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/loadrpts",
                async: false,
                data: "{'divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var rpts = JSON.parse(data.d) || [];
                    if (rpts.length > 0) {
                        var Sf_name = $("#rptnme");
                        Sf_name.empty();
                        Sf_name.append($('<option value="">--- Select Report Name---</option>'));
                        for (var i = 0; i < rpts.length; i++) {
                            rptnames += '<option value="' + rpts[i].Sl_no + '">' + rpts[i].Report_Name + '</option>';
                            Sf_name.append($('<option value="' + rpts[i].Sl_no + '">' + rpts[i].Report_Name + '</option>'));
                        }
                    }
                },
                error: function (response) { }
            });
        }
        function loadsubdiv() {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/loadsubdiv",
                async: false,
                data: "{'divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    subfdi = JSON.parse(data.d) || [];
                    if (subfdi.length > 0) {
                        var Sf_name = $("#subdiv");
                        Sf_name.empty();
                        for (var i = 0; i < subfdi.length; i++) {
                            Sf_name.append($('<option value="' + subfdi[i].subdivision_code + '">' + subfdi[i].subdivision_name + '</option>'));
                        }
                        $("#subdiv").multiselect({
                            columns: 2,
                            placeholder: 'Select Subdivisions',
                            search: true,
                            searchOptions: {
                                'default': 'Search Subdivisions'
                            },
                            selectAll: true
                        }).multiselect('reload');
                        $('.ms-optionsa').css('column-count', '2');
                    }
                },
                error: function (response) { }
            });
        }
        function loadstates() {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/loadstates",
                async: false,
                data: "{'divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    states = JSON.parse(data.d) || [];
                    if (states.length > 0) {
                        var Sf_name = $("#states");
                        Sf_name.empty();
                        for (var i = 0; i < states.length; i++) {
                            Sf_name.append($('<option value="' + states[i].State_Code + '">' + states[i].StateName + '</option>'));
                        }
                        $("#states").multiselect({
                            columns: 2,
                            placeholder: 'Select States',
                            search: true,
                            searchOptions: {
                                'default': 'Search States'
                            },
                            selectAll: true
                        }).multiselect('reload');
                        $('.ms-optionsa').css('column-count', '2');
                    }
                },
                error: function (response) { }
            });
        }
        function loadmgsfa() {
            if (mgrsf.length > 0) {
                var selstate = $('#states').val();
                if (selstate != null) {
                    selstates = mgrsf.filter(function (stcode) {
                        return selstate.includes(stcode.state_code.toString());
                    });
                    setdesign(selstates); loadmgrlist();
                }
                else {
                    setdesign(mgrsf); loadmgrlist();
                }
               
            }
        }

        function loadmgrsfa() {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            var subdiv = $('#subdiv').val();
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/loadmgrs",
                async: false,
                data: "{'divcode':'" + Divcode + "','subdiv':'" + subdiv +"'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    mgrsf = JSON.parse(data.d) || [];
                    if (mgrsf.length > 0) {
                        setdesign(mgrsf);
                    }
                    else {
                        $('#design').empty(); designationsArray = []; $("#design").multiselect('reload'); loadmgrlist(); loadstates();
                       
                    }
                },
                error: function (response) { }
            });
        }
        function setdesign(desarr) {
            var uniqueDesignations = getUniqueDesignations(desarr);
            designationsArray = Object.entries(uniqueDesignations).map(([code, name]) => {
                return { code: parseInt(code), name: name };
            });
            var Sf_name = $("#design");
            Sf_name.empty();
            for (var i = 0; i < designationsArray.length; i++) {
                Sf_name.append($('<option value="' + designationsArray[i].code + '">' + designationsArray[i].name + '</option>'));
            }
            $("#design").multiselect({
                columns: 2,
                placeholder: 'Select Designations',
                search: true,
                searchOptions: {
                    'default': 'Search Designations'
                },
                selectAll: true
            }).multiselect('reload');
            $('.ms-optionsa').css('column-count', '2');
        }
        function getUniqueDesignations(data) {
            let designations = {};

            data.forEach(function (item) {
                if (!designations[item.Designation_Code]) {
                    designations[item.Designation_Code] = item.sf_Designation_Short_Name;
                }
            });

            return designations;
        }


        function toggleDivmgr(element) {
            ////var rect = element.getBoundingClientRect();
            //clearfields();
            //$('#edinw').html("New ");
            //var recta = { bottom: 143, height: 30, left: 1155.796875, right: 1244.5, top: 113, width: 88.703125, x: 1155.796875, y: 113 };
            //var wProdDiv = document.getElementById('mgrprod');
            //var wProdDivs = document.getElementById('mgrprodsas');
            //$('.disp-selopt').removeClass('wactive');
            //$("#mgrprod").addClass('active');
            //var dispSelOpt = element.querySelector('.disp-selopt');
            //if (dispSelOpt) {
            //    dispSelOpt.classList.add('wactive');
            //}
            //$("#ddl_Dprd").find('.disp-selopt').addClass('wactive');
            //wProdDiv.style.display = (wProdDiv.style.display === 'block' && wProdDiv === element.wProdDiv) ? 'none' : 'block';
            //if (wProdDiv.style.display == 'block') { $('#rulecreat').prop("disabled", true); }
            //wProdDivs.style.top = (recta.top + window.scrollY + 20) + 'px';
            //wProdDivs.style.left = (recta.left + window.scrollX - 820) + 'px';
            //element.wProdDivs = wProdDiv;
            //element.wProdDiv = wProdDiv;
            //event.stopPropagation();
            ////setwindow(element);

            clearfields();
            $('#edinw').html("New ");

            var wProdDiv = document.getElementById('mgrprod');
            var wProdDivs = document.getElementById('mgrprodsas');

            $('.disp-selopt').removeClass('wactive');
            $("#mgrprod").addClass('active');

            var dispSelOpt = element.querySelector('.disp-selopt');
            if (dispSelOpt) {
                dispSelOpt.classList.add('wactive');
            }

            // Toggle display of the div
            wProdDiv.style.display = (wProdDiv.style.display === 'block' && wProdDiv === element.wProdDiv) ? 'none' : 'block';

            if (wProdDiv.style.display === 'block') {
                $('#rulecreat').prop("disabled", true);
            }

            element.wProdDivs = wProdDiv;
            element.wProdDiv = wProdDiv;
            event.stopPropagation();
        }
        function loadmgrlist() {
            var seldesg = $('#design').val();
            if (seldesg != null) {
                managerDetails = mgrsf.filter(function (manager) {
                    return seldesg.includes(manager.Designation_Code.toString());
                });
                var sfname = $('#ddlff').empty();
                managerDetails.forEach(function (manager) {
                    sfname.append($('<option value="' + manager.Sf_Code + '">' + manager.Sf_name + '</option>'));
                });
                $("#ddlff").multiselect({
                    columns: 1,
                    placeholder: 'Select Fieldforce',
                    search: true,
                    searchOptions: {
                        'default': 'Search Fieldforce'
                    },
                    selectAll: true
                }).multiselect('reload');
                $('.ms-optionsa').css('column-count', '1');


            } else {
                managerDetail = [];
                $('#ddlff').empty(); managerDetails = []; $("#ddlff").multiselect('reload');
            }
            //console.log(managerDetails);
            //alert(seldesg);
            //return false;
        }

        function validateInput(input) {
            if (input.value.length > 2) {input.value = input.value.slice(0, 2);}
            let value = parseInt(input.value);
            if (value < 1) {input.value = 1;}
            if (value > 31) {input.value = 31;}
        }
        function showWeeklyOptions() {
            var repeats = document.getElementById("repeats").value;
            $('#weeklyOptions').hide();
            $('#periodize').hide();
            $('#monthlyopt').hide();
            $('#dateperiod tbody').html(''); x = 1;
            $('#monthlyday').val('01');
            $('#daysofweek').val('Mon');
            if (repeats === "WE") {
                $('#weeklyOptions').show();
            }
            if (repeats === "PE") {
                $('#periodize').show();
                $('#dateperiod tbody').html('');
                var stri = '';
                stri += "<tr><td><select class='datewi datewis' id='datewis1' disabled></select></td ><td><select class='datewi datewit' id='datewit1' onchange='validateDateOrder()'></select></td><td><button onclick='newperi()' type='button'><img style='width: 25px;' src='../css/greenbutton.svg' /></button></td></tr> ";
                $('#dateperiod tbody').append(stri);
                x = 1;
                loaddatesdro();
            }
            if (repeats === "MO") {
                $('#monthlyopt').show();
            }

        }
        function validateDateOrder() {
            let rows = document.querySelectorAll("#dateperiod tbody tr");
            let previousValue = 0; // Initialize with the smallest possible date value.

            rows.forEach((row, index) => {
                let datewitSelect = row.querySelector(".datewit");
                let selectedValue = datewitSelect.value === "end" ? 31 : parseInt(datewitSelect.value);
                if (selectedValue != 0) {
                    if (selectedValue <= previousValue) {
                       // alert(`Row ${index + 1} has a To Date value that is not greater than the previous row.`);
                        alert(`Row ${index + 1} 's To Date value must be greater than that of the previous row.`);

                        // Set the current row's `datewit` to `previousValue + 1` or "end" if it's 31
                        let newValue = previousValue + 1;
                        if (newValue > 31) newValue = "end";
                        datewitSelect.value = newValue === "end" ? "end" : newValue.toString().padStart(2, "0");
                    }

                    // Update `previousValue` for the next row check
                    previousValue = datewitSelect.value === "end" ? 31 : parseInt(datewitSelect.value);
                }
                
            });
        }

        function newperi() {
            x++;
            var str = '';
            str += "<tr><td><select class='datewi datewis' id='datewis" + x + "' disabled ></select></td><td><select class='datewi datewit' id='datewit" + x + "' onchange='validateDateOrder()'></select></td><td><button type='button'  onclick='btnDeletion(this,event)'><img style='width: 28px;' src='https://img.icons8.com/ios-filled/512/delete.png'/></button></td></tr>";
            $('#dateperiod tbody').append(str);
            loaddatesdro();
            validateDateOrder();
        }
        function btnDeletion(ec, event) {
            event.preventDefault();
            event.stopPropagation();
            $(ec).closest('tr').remove();
        }
        var x = 1;
        x = parseInt(x);
        function loaddatesdro() {
            var datesd = '';
            var datetd = '';
            datesd = $('#datewis' + x).empty();
            datetd = $('#datewit' + x).empty();
            datetd.append($('<option value="0"> --Select-- </option >'));
            for ($i = 1; $i < 29; $i++) {
                if ($i < 10) { $i = '0'+$i }
                datesd.append($('<option value= ' + $i + ' >' + $i + '</option>'));
                datetd.append($('<option value= ' + $i + ' >' + $i + '</option>'));
            }
            datesd.append($('<option value="end"> End Of the Month </option >'));
            datetd.append($('<option value="end"> End Of the Month </option >'));
        }
        function loaddatemnro() {
            var datesmo = '';
            datesmo = $('#monthlyday').empty();
            for ($i = 1; $i < 29; $i++) {
                if ($i < 10) { $i = '0' + $i }
                datesmo.append($('<option value= ' + $i + ' >' + $i + '</option>'));
            }
            datesmo.append($('<option value="end"> End Of the Month </option >'));
        }
        function savemgrmails() {
           
            var Rulid = $('#ruleid').val();
            var Rulname = $('#rulename').val();
            if (Rulname == '') { alert('Enter the Rule Name'); $('#rulename').focus(); return false; }
            var Reponameid = $('#rptnme').val();
            var Reponame = $('#rptnme  option:selected').text();
            if (Reponame == '--- Select Report Name---') { alert('Select the Report Name'); $('#rptnme').focus(); return false; }
            var subdiv = $('#subdiv').val();
            if (subdiv == null) { alert('Select the Subdivision'); $('#subdiv').focus(); return false; }
            var states = $('#states').val();
            if (states == null) {
                states = '';
                //alert('Select The states'); $('#states').focus(); return false;
            }
            var design = $('#design').val();
            if (design == null) { alert('Select the Designation'); $('#design').focus(); return false; }
            var Sfcodes = $('#ddlff').val();
            if (Sfcodes == null) { alert('Select the Fieldforce'); $('#ddlff').focus(); return false; }
            var startdate = $('#startdate').val();
            if (startdate == '') { alert('Select the Start Date'); $('#startdate').focus(); return false; }
            var repeats = $('#repeats').val();
            if (repeats == '') { alert('Select the Repeats'); $('#repeats').focus(); return false; }
            var moderepeats = '';
            var modefromdate = '';
            var modetodate = '';
            $utr = $("#dateperiod > tbody").find("tr");
            var uitms = [];
            if (repeats == 'WE') {
                moderepeats = $('#daysofweek').val();
            }
            else if (repeats == 'MO') {
                moderepeats = $('#monthlyday').val();
            }
            else if (repeats == 'PE') {
                for (i = 1; i <= $utr.length; i++) {
                    itm = {};
                    tr = $utr[i - 1];
                    itm = $(tr).find(".datewit").val();
                    if (itm == 0) { alert('Select To date'); return false; }
                    //if (itm.length == 1) { itm = 0 + itm; }
                    uitms.push(itm);
                }
                modefromdate = '1';
                modetodate = uitms.join(",");
            }
            var graceperiod = $('#grcepr').val(); if (graceperiod == '') { alert('Select the Grace period'); $('#grcepr').focus(); return false; }
            var enddate = $('#enddate').val(); if (enddate == '') { alert('Select the End Date'); $('#enddate').focus(); return false; }
            var mailsub = $('#mailsub').val();
            var mailbody = $('#mailbody').val();

            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $('#mgrulesav').prop('disabled', true);
            $('.loading').show();
            $('#mgrulesav').prop('disabled', false);

            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/validatemgrrules",
                async: false,
                data: "{'divcode':'" + Divcode + "','Rulid':'" + Rulid + "','Reponame':'" + Reponame + "','Sfcodes':'" + Sfcodes + "','repeats':'" + repeats + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var messaege = data.d;
                    if (messaege == 'Sucesss') {
                        //alert('Auto Mail  Successfully');
                        //return false;
                        $.ajax({
                            type: "POST",
                            url: "Automailsetup.aspx/savemgrrules",
                            async: false,
                            data: "{'divcode':'" + Divcode + "','Rulid':'" + Rulid + "','Rulname':'" + Rulname + "','Reponame':'" + Reponame + "','subdiv':'" + subdiv + "','states':'" + states + "','design':'" + design + "','Sfcodes':'" + Sfcodes + "','startdate':'" + startdate + "','repeats':'" + repeats + "','moderepeats':'" + moderepeats + "','modefromdate':'" + modefromdate + "','modetodate':'" + modetodate + "','graceperiod':'" + graceperiod + "','enddate':'" + enddate + "','mailsub':'" + mailsub + "','mailbody':'" + mailbody + "'}",
                            contentType: "application/json; charset=utf-8",
                            dataType: "json",
                            success: function (data) {
                                var messaege = data.d;
                                if (messaege == 'Inserted') {
                                    alert('Auto Mail Rule Created Successfully');
                                    //window.location.reload();
                                    closewinmgr();
                                    loadmgrrepo();
                                }
                                else if (messaege == 'Alrady Exists') {
                                    alert('Already Rule Name Exists..Kindly Change the Rule Name..');
                                    return false;
                                }
                                else if (messaege == 'Alrady Report Exists') {
                                    alert('Already same Report name and Recurrence is Created..Kindly Change the Report Name or Repeats..');
                                    return false;
                                }
                                else if (messaege == 'Updated') {
                                    alert('Auto Mail Rule Updated Successfully');
                                    //window.location.reload();
                                    closewinmgr();
                                    loadmgrrepo();
                                }
                            },
                            error: function (response) { }
                        });
                    }
                    else if (messaege == 'Alrady Exists') {
                        alert('Selected manager already exists in another rule with the same Report name and Recurrence');
                        return false;
                    }                    
                },
                error: function (response) { }
            });

            
            $('.loading').hide();
        }
        function loadmgrrepo() {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            $.ajax({
                type: "POST",
                url: "Automailsetup.aspx/loadmgrrepo",
                async: false,
                data: "{'divcode':'" + Divcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    mgrrepos = JSON.parse(data.d) || [];
                    if (mgrrepos.length > 0) {
                        $('#mgrdatatab tbody').html('');
                        var str = '';
                        var slnum = 1;
                        for (var i = 0; i < mgrrepos.length; i++) {
                            slnum = i + 1;
                            var uniqueId = 'togglemgr' + i;
                            var statusChecked = mgrrepos[i].Active_Flag === 0 ? 'checked' : '';
                            var toggle = '<div class="toggle-switch">' +
                                '<input type="checkbox" id="' + uniqueId + '" class="toggle-checkbox" ' + statusChecked + '>' +
                                '<label for="' + uniqueId + '" class="toggle-label">' +
                                '<span class="toggle-inner"></span>' +
                                '<span class="toggle-knob"></span>' +
                                '</label></div>';
                            str += '<tr><td rulno=' + mgrrepos[i].Rule_No + '>' + slnum + '</td>' +
                                '<td>' + mgrrepos[i].Rule_Name + '</td><td>' + mgrrepos[i].Report_Name + '</td><td>' + mgrrepos[i].mode + '</td>' +
                                '<td>' + mgrrepos[i].Mail_Start_Date + '</td><td>' + mgrrepos[i].Mail_End_Date + '</td>' +
                                '<td><a href="javascript:void(0)" onclick="getrulewin(' + i + ',this)">Edit</a> | <a href="javascript:void(0)" onclick="deleterule(' + mgrrepos[i].Rule_No + ')">Delete</a></td>' +
                                '<td>' + toggle + '</td></tr>';
                        }

                        $('#mgrdatatab tbody').append(str);
                    }
                    else {
                        $('#mgrdatatab tbody').html('');
                    }
                    
                },
                error: function (response) { }
            });
        }
        function deleterule(Rule_N) {
            var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }
            if (confirm('Do you want to delete the Rule?')) {
                $.ajax({
                    type: "POST",
                    url: "Automailsetup.aspx/deleterule",
                    async: false,
                    data: "{'divcode':'" + Divcode + "','Rulid':'" + Rule_N + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        var messaege = data.d;
                        if (messaege == 'Success') {
                            alert('Mail Rule Deleted Successfully');
                            loadmgrrepo();
                            //window.location.reload();
                        }
                    },
                    error: function (response) { }
                });
            }

        }
        function getrulewin(index, thd) {
            toggleDivmgr(thd);
            var mgrru = mgrrepos[index];
            $('#edinw').html("Edit ");
            $('#ruleid').val(mgrru.Rule_No);
            $('#rulename').val(mgrru.Rule_Name); //$("#rulename").prop("readonly", true);
            //var Reponameid = $('#rptnme').val();
            var Report_Name = mgrru.Report_Name;
            $('#rptnme option').each(function () {
                if ($(this).text() === Report_Name) { $(this).prop('selected', true); }
            });
            $("#rptnme").prop("disabled", true);
            var Subdiv = mgrru.Subdiv.split(',') || [];
            for (var i = 0; i < Subdiv.length; i++) {
                for (var j = 0; j < subfdi.length; j++) {
                    if (Subdiv[i] == subfdi[j].subdivision_code) {
                        $("#subdiv option[value='" + subfdi[j].subdivision_code + "']").attr('selected', true);
                        $('#subdiv').multiselect('select', subfdi[j].subdivision_code);
                    }
                }
            }
            $("#subdiv").multiselect('reload');
            var selstate = mgrru.State.split(',') || [];
            for (var i = 0; i < selstate.length; i++) {
                for (var j = 0; j < states.length; j++) {
                    if (selstate[i] == states[j].State_Code) {
                        $("#states option[value='" + states[j].State_Code + "']").attr('selected', true);
                        $('#states').multiselect('select', states[j].State_Code);
                    }
                }
            }
            $("#states").multiselect('reload');
            loadmgrsfa();
            var Designation = mgrru.Designation.split(',') || [];
            for (var i = 0; i < Designation.length; i++) {
                for (var j = 0; j < designationsArray.length; j++) {
                    if (Designation[i] == designationsArray[j].code) {
                        $("#design option[value='" + designationsArray[j].code + "']").attr('selected', true);
                        $('#design').multiselect('select', designationsArray[j].code);
                    }
                }
            }
            $("#design").multiselect('reload');
            loadmgrlist();
            var Fieldforce = mgrru.Fieldforce.split(',') || [];
            for (var i = 0; i < Fieldforce.length; i++) {
                for (var j = 0; j < managerDetails.length; j++) {
                    if (Fieldforce[i] == managerDetails[j].Sf_Code) {
                        $("#ddlff option[value='" + managerDetails[j].Sf_Code + "']").attr('selected', true);
                        $('#ddlff').multiselect('select', managerDetails[j].Sf_Code);
                    }
                }
            }
            $("#ddlff").multiselect('reload');
            $('#startdate').val(mgrru.Mail_Start_Date1.split('T')[0]);
            $('#repeats').val(mgrru.Mode_of_Mail);
            showWeeklyOptions();
            if (mgrru.Mode_of_Mail == 'WE') {
                $('#daysofweek').val(mgrru.Mode_Of_Repeats);
            }
            else if (mgrru.Mode_of_Mail == 'MO') {
                $('#monthlyday').val(mgrru.Mode_Of_Repeats);
            }
            else if (mgrru.Mode_of_Mail == 'PE') {
                $('.datewis').val(mgrru.Period_From);
                var Period_to = mgrru.Period_to.split(',');
                for (var k = 0; k < Period_to.length; k++) {
                    sl = k + 1;
                    $('#datewit' + sl).val(Period_to[k])
                    newperi();
                }
                deletero(dateperiod)
                    ;
            }
            $('#grcepr').val(mgrru.Grace_Period);
            $('#enddate').val(mgrru.Mail_End_Date1.split('T')[0]);
            $('#mailsub').val(mgrru.Email_Subject);
            $('#mailbody').val(mgrru.Email_Body);

        }
        function deletero(dateperiod) {

            var table = document.getElementById('dateperiod');
            var rowCount = table.rows.length;
            x--;
            table.deleteRow(rowCount - 1);

        }
        function clearfields() {
            $('#ruleid').val('');
            $('#rulename').val('');
            $('#rptnme').val('');
            $('#subdiv').val(null); $("#subdiv").multiselect('reload');
            $('#states').val(null); $("#states").multiselect('reload');
            $('#design').empty(); designationsArray = []; $("#design").multiselect('reload');
            $('#ddlff').empty(); managerDetails = []; $("#ddlff").multiselect('reload');
            $('#startdate').val('');
            $('#repeats').val('');
            $('#grcepr').val('');
            $('#enddate').val('');
            $('#mailsub').val('');
            $('#mailbody').val(''); showWeeklyOptions();
        }

    </script>

</head>

<body>
    <form id="form1" runat="server">
        <div class="loading" align="center">
            <label style="margin-top: 250px;color: white;">Loading. Please wait.</label>
    <br />  
<br />
    <img src="../Images/loader.gif" alt="" />
</div>

<div id="mgrprod" style="display: none;padding: 15px;  position: absolute;width: 99vw;height:140vh;z-index: 2;background-color: rgba(0, 0, 0, 0.5);overflow: scroll;">
        <div id="mgrprodsas" style="width: 800px; padding: 15px; background-color: antiquewhite; position: absolute;">
    <div class="wScroll">
        <h3><label id="edinw" style="font-weight: 500;"></label> Mail Rule</h3>
        <div class="row">
            <div class="col-lg-2 col-sm-2">
                <input style="width: 250px; display: none" id="ruleid" /><label style="margin-top: 10px;">Rule Name</label><span style="color:red">*</span><br />
                <label style="margin-top: 12px;">Report Name</label><span style="color:red">*</span>
            </div>
            <div class="col-lg-4 col-sm-4">
                <input style="width: 250px;" id="rulename" maxlength="150"/><br />
                <br />
                <select id="rptnme" class="formselect" style="height: 35px; width: 250px; margin-top: -15px;"></select>
            </div>
            <div class="col-lg-6 col-sm-6 "></div>
        </div>
        <h4>Mail To</h4>
        <div style="padding: 15px; background-color: #c1c1c1;">
            <table style="width: 100%">
                <tr>
                    <td>
                        <label>Subdivision</label><span style="color:red">*</span></td>
                    <td>
                        <select id="subdiv" multiple="multiple" onchange="loadmgrsfa()"></select></td>
                    <td>
                        <label>State</label><span style="color:red">*</span></td>
                    <td>
                        <select id="states" multiple="multiple" onchange="loadmgsfa()"></select></td>
                </tr>
                <tr>
                    <td>
                        <label>Designation</label><span style="color:red">*</span></td>
                    <td>
                        <select id="design" multiple="multiple" onchange="loadmgrlist()" style="width: 250px;"></select></td>
                    <td>
                        <label>Fieldforce</label><span style="color:red">*</span></td>
                    <td>
                        <select id="ddlff" multiple="multiple" style="width: 250px;"></select></td>
                </tr>
                <tr>
                    <td colspan="2">
                        <div id="mgrlist" style="padding: 10px;"></div>
                    </td>
                    <td colspan="2">
                        <div id="selmgr"></div>
                    </td>
                </tr>
            </table>
        </div>
        <h4>Set Recurrence</h4>
        <div style="padding: 15px; background-color: #c1c1c1;">
            <table style="width: 100%">
                <tr>
                    <td>
                        <label>Start Date</label><span style="color:red">*</span></td>
                    <td>
                        <input type="date" id="startdate" onchange="validdate()" class="mgrdate" /></td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <label>Repeats</label><span style="color:red">*</span></td>
                    <td>
                        <select style="height: 30px; width: 150px;" id="repeats" onchange="showWeeklyOptions()">
                            <option value="">--Select--</option>
                            <option value="DA">Daily</option>
                            <option value="WE">Weekly</option>
                            <option value="PE">Periodically</option>
                            <option value="MO">Monthly</option>
                        </select></td>
                    <td>
                        <div id="weeklyOptions" style="display: none">
                            Every
                        <select style="height: 30px;" id="daysofweek">
                            <option value="Mon">Monday</option>
                            <option value="Tue">Tuesday</option>
                            <option value="Wed">Wednesday</option>
                            <option value="Thu">Thursday</option>
                            <option value="Fri">Friday</option>
                            <option value="Sat">Saturday</option>
                            <option value="Sun">Sunday</option>
                        </select>
                        </div>
                        <div id="monthlyopt" style="display: none">
                            Every
                            <select id="monthlyday" class="datewi" />Day
                        </div>
                    </td>
                    <td>
                        <div id="periodize" style="display: none">
                            <table id="dateperiod">
                                <thead>
                                    <tr>
                                        <th>From Date</th>
                                        <th>To Date</th>
                                        <th></th>
                                    </tr>
                                </thead>
                                <tbody>
                                </tbody>
                            </table>
                        </div>
                    </td>
                </tr>
                <tr>
                    <td>
                        <label>Grace Period</label><span style="color:red">*</span></td>
                    <td>
                        <input type="number" id="grcepr" maxlength="2" style="width: 60px;" oninput="validateInput(this)" min="1" max="31" />  Date</td>
                    <td></td>
                    <td></td>
                </tr>
                <tr>
                    <td>
                        <label>End Date</label><span style="color:red">*</span></td>
                    <td>
                        <input type="date" id="enddate" onchange="validdate()" class="mgrdate"/></td>
                    <td></td>
                    <td></td>
                </tr>
            </table>
        </div>
        <h4>Email Information</h4>
        <div style="padding: 15px; background-color: #c1c1c1;">
            <table style="width: 100%">
                <tr>
                    <td>
                        <label>Email Subject</label></td>
                    <td>
                        <input type="text" style="width: 500px" id="mailsub" placeholder="Subject..." maxlength="100"/></td>
                </tr>
                <tr>
                    <td>
                        <label>Email Body</label></td>
                    <td>
                        <textarea id="mailbody" name="w3review" rows="4" cols="60" placeholder="Body..." maxlength="300"></textarea></td>
                </tr>

            </table>
        </div>
    </div>
    <div style="height: 22px; padding: 2px; margin: 5px 0px; text-align: center;">
        <button class="btn btn-success" type="button" onclick="savemgrmails(event)" style="margin-right: 100px;" id="mgrulesav">Save</button>
        <button class="btn btn-secondary" type="button" onclick="closewinmgr()">Cancel</button>
    </div>
</div>
    </div>
        <div>
            <%--<ucl:Menu ID="menu1" runat="server" />--%>

            <div class="container home-section-main-body position-relative clearfix">
                <div class="row justify-content-center ">
                    <div class="col-lg-12">
                        <h2 class="text-center">Auto Mail Setup</h2>
                        <div class="nav-container">
                        <ul class="nav nav-tabs">
                            <li ><a data-toggle="tab" href="#admusr" id="admtab" onclick="changeadmtab()" style="background-color: #b5b5b5">Admin <span class="button__badge" id="admnot"></span> </a></li>
                            <li><a data-toggle="tab" href="#mgrusr" id="mgrtab" onclick="changemgrtab()">Fieldforce <span class="button__badge" id="mgrnot"></span></a></li>
                        </ul>
                            
                        </div>
                        <button type="button" class="btn btn-primary" style="float: right; margin-top: -40px;" onclick="backtourl()">Back</button>
                        <button type="button" class="btn btn-success" style="float: right; margin-top: -40px; display: none; margin-right: 100px;" id="save" onclick="Savejobs()">Save</button>
                        
                        <br />
                        <div id="admusr">
                            <div style="background-color: antiquewhite">
                                <table id="datatab" class="stad" style="width: 100%; border-collapse: collapse; text-align: center;">
                                    <thead>
                                        <tr>
                                            <th style="text-align: center">Sl No</th>
                                            <th style="text-align: center">Report Name</th>
                                            <th style="text-align: center">Starting Date</th>
                                            <th style="text-align: center">Mode</th>
                                            <th style="text-align: center">Status</th>
                                        </tr>
                                    </thead>
                                    <tbody id="table-body">
                                    </tbody>
                                </table>

                            </div>

                        </div>
                        <div id="mgrusr" style="display: none">
                            <button id="rulecreat" type="button" onclick="toggleDivmgr(this)">Create Rule</button>
                            <div style="background-color: #bee1f1; margin-top: 16px;">
                                <table id="mgrdatatab" class="stad" style="width: 100%; border-collapse: collapse; text-align: center;">
                                    <thead>
                                        <tr>
                                            <th style="text-align: center;">Rule No</th>
                                            <th style="text-align: center;">Rule Name</th>
                                            <th style="text-align: center;">Report Name</th>
                                            <th style="text-align: center;">Recurrence</th>
                                            <th style="text-align: center;">Start Date</th>
                                            <th style="text-align: center;">End Date</th>
                                            <th style="text-align: center">Actions</th>
                                            <th style="text-align: center">Status</th>
                                        </tr>
                                    </thead>
                                    <tbody id="sfe">
                                    </tbody>
                                </table>
                            </div>
                        </div>
                        <button class="block" id="start" onclick="startjobs()">Start</button>
                    </div>
                </div>
            </div>
        </div>
        
        <div id="wProd" class="wind-o" style="display: none; width: 400px; padding: 15px; background-color: rgb(255 248 248);">
            <div class="wScroll">
                <label>To mails</label>
                <button id="addMRow" type="button" style="float: right;" onclick="addMaRow()">Add Row</button>
                <table id="toMailsTable" style="background-color: antiquewhite; padding: 2px; width: 100%;">
                    <tr>
                        <th>Mail IDs</th>
                        <th>Delete</th>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" style="padding: 3px; width: 286px;" /></td>
                        <td>
                            <button class="deleteRow">Delete</button></td>
                    </tr>
                </table>
                <br />
                <br />
                <label>CC mails</label>
                <button id="addCCRow" type="button" style="float: right;" onclick="addCCRows()">Add Row</button>
                <table id="ccMailsTable" style="background-color: antiquewhite; padding: 2px; width: 100%;">
                    <tr>
                        <th>Mail IDs</th>
                        <th>Delete</th>
                    </tr>
                    <tr>
                        <td>
                            <input type="text" style="padding: 3px; width: 286px;" /></td>
                        <td>
                            <button class="deleteRow" type="button">Delete</button></td>
                    </tr>
                </table>
            </div>
            <div style="height: 22px; padding: 2px; margin: 5px 0px;">
                <button class="btn btn-success" type="button" onclick="savemails(event)">Save</button>
                <button class="btn btn-secondary" type="button" onclick="closewin()">Cancel</button>
            </div>
        </div>
        


    </form>
</body>
</html>
