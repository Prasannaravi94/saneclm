<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Secorder_booking.aspx.cs" Inherits="MasterFiles_Secorder_booking" %>

<!DOCTYPE html>
<html lang="en">

<head>
    <meta charset="UTF-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    <title>Secondary Order</title>
    <!-- Bootstrap CSS -->
    <%--<link href="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/css/bootstrap.min.css" rel="stylesheet" />--%>
    <link href="../css/order_managenew.css" rel="stylesheet" />

    <!-- jQuery -->
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>

    <!-- jQuery UI for datepicker -->
    <script src="https://code.jquery.com/ui/1.12.1/jquery-ui.min.js"></script>
    <link rel="stylesheet" href="https://code.jquery.com/ui/1.12.1/themes/base/jquery-ui.css" />

    <!-- Popper.js and Bootstrap JS -->
    <script src="https://cdn.jsdelivr.net/npm/@popperjs/core@2.9.2/dist/umd/popper.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.0.2/dist/js/bootstrap.min.js"></script>

    <!-- Bootstrap Select CSS and JavaScript (loaded once) -->
    <%--<link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/bootstrap-select@1.14.0-beta3/dist/css/bootstrap-select.min.css" />--%>
    <link rel="stylesheet" href="../css/Ordermanageselect.css" />
    <script src="https://cdn.jsdelivr.net/npm/bootstrap-select@1.14.0-beta3/dist/js/bootstrap-select.min.js"></script>
    <link rel="stylesheet" href="../css/Order_booking.css">
    <link rel="stylesheet" href="https://cdn.datatables.net/1.11.5/css/jquery.dataTables.min.css">
    <script src="https://cdn.datatables.net/1.11.5/js/jquery.dataTables.min.js"></script>
    <link rel="stylesheet" href="https://cdnjs.cloudflare.com/ajax/libs/font-awesome/4.7.0/css/font-awesome.min.css">


    <style>
        @media only screen and (max-width: 425px) {
            thead {
                table-layout: unset !important;
            }

            tfoot {
                display: none !important;
            }

            .input-group .bootstrap-select:not([class*=col-]):not([class*=form-control]):not(.input-group-btn) {
                width: 81% !important;
            }
        }

        @media only screen and (max-width: 760px) {
            #secondaryOrder tbody {
                max-height: 600px;
                min-height: 10px;
                overflow-y: auto; /* Enable scrolling if content overflows */
            }
        }

        /* Medium devices (tablet) */
        @media only screen and (min-width: 761px) and (max-width: 1024px) {
            #secondaryOrder tbody {
                max-height: 300px;
                min-height: 10px;
                overflow-y: auto; /* Enable scrolling if content overflows */
            }
        }

        /* Large devices (desktop) */
        @media only screen and (min-width: 1025px) {
            #secondaryOrder tbody {
                max-height: 300px;
                min-height: 10px;
                overflow-y: auto; /* Enable scrolling if content overflows */
            }
        }

        .serchprod {
            width: 100%;
            box-sizing: border-box;
            border: 2px solid #ccc;
            border-radius: 4px;
            font-size: 15px;
            background-color: white;
            background-image: url('../images/orderbook/searchicon.png');
            background-position: 10px 6px;
            background-repeat: no-repeat;
            padding: 5px 20px 5px 40px;
        }
        /* table, tr td {
            border: 1px solid red
        }*/

        tbody {
            display: block;
            /*width: calc( 100% - -14.5em);*/
            overflow: auto;
        }

        .input-group .bootstrap-select:not([class*=col-]):not([class*=form-control]):not(.input-group-btn) {
            width: 75%;
        }

        .prework {
            font-size: 10px;
        }

        tfoot, thead, tbody tr {
            display: table;
            width: 100%;
            table-layout: fixed;
        }

        thead, tfoot {
            /*    width: calc( 100% - -14.5em)*/
        }

        /* table {
            width: 400px;
        }*/
        /* Ensure expandable rows are hidden by default */
        .expandable-row {
            display: none;
        }

        /* For better visibility of expanded rows */
        .expandable-content {
            background-color: #f8f9fa;
            padding: 15px;
        }

        .search-icon {
            cursor: pointer;
            margin-left: 5px;
            color: #ffffff; /* Customize icon color */
        }

        /*#searchBar {*/
        /* Hide search bar initially */
        /*margin-top: 5px;
            width: 280px;
        }*/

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
            background-color: rgba(255, 255, 255, 0.8); /* Optional semi-transparent background */
            padding: 20px;
            border-radius: 10px;
            text-align: center;
        }

        div#ui-datepicker-div {
            z-index: 2 !important;
        }

        #confirmDialog {
            display: none; /* Hidden by default */
            position: fixed;
            top: 50%;
            left: 50%;
            transform: translate(-50%, -50%);
            padding: 20px;
            background-color: white;
            box-shadow: 0 0 10px rgba(0, 0, 0, 0.5);
            z-index: 1000;
            text-align: center;
            background: #754bc7;
            border-radius: 15px;
        }

            #confirmDialog button {
                margin: 5px;
                border-radius: 5px;
            }

        #overlay {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0, 0, 0, 0.5);
            z-index: 999;
        }

        .blink {
            animation: blinker 1.5s linear infinite;
            color: red;
            font-size: 1.5em;
            /* Larger, responsive font size */
            margin-bottom: 20px;
        }

        @keyframes blinker {
            50% {
                opacity: 0;
            }
        }

        #imageModal {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0, 0, 0, 0.8);
            justify-content: center;
            align-items: center;
            z-index: 1000;
        }

        #modalImage {
            max-width: 90%;
            max-height: 90%;
            border: 2px solid white;
        }

        #closeButton {
            position: absolute;
            top: 20px;
            right: 20px;
            background-color: red;
            color: white;
            border: none;
            padding: 10px;
            cursor: pointer;
            font-size: 16px;
            border-radius: 5px;
        }
        /*        .tableFixHead          { overflow: auto; height: 200px; }
.tableFixHead thead  { position: sticky; top: 0; z-index: 1; }
table  { border-collapse: collapse; width: 100%; }
th, td { padding: 8px 16px; }*/
    </style>

    <!-- <style>
      /* Hide columns on small screens */
      @media (max-width: 767px) {
        .d-md-table-cell {
          display: none;
        }
      }
    </style> -->
</head>


<body>
    <div class="container-fluid p-0" style="position: relative;">
        <header style="position: fixed; z-index: 5; width: 100vw;">
            <nav class="navbar navbar-expand-lg navbar-light sw-bg-color pt-1 pb-0 mb-3">
                <div class="container-fluid">
                    <%--<button class="navbar-toggler" type="button" data-bs-toggle="offcanvas" data-bs-target="#navbarSupportedContent" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
                        <span class="navbar-toggler-icon"></span>
                    </button>--%>
                    <label class="" style="color: blueviolet;">Secondary Order </label>
                    <buttton class="btn-primary" style="padding: 6px; border-radius: 8px; margin-right: 20px;" onclick="backurl()">Back</buttton>
                    <%--onclick="backtohome()"--%>
                    <%--<div class="collapse navbar-collapse " id="">
                        <ul class="navbar-nav me-auto mb-2 mb-lg-0">
                            <li class="nav-item px-2">
                                <a class="nav-link" aria-current="page" href="../Masterfiles/Order_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Order Status</a>
                            </li>
                            <li class="nav-item px-2">
                                <a class="nav-link " href="../Masterfiles/Priorder_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Primary Order</a>
                            </li>
                            <li class="nav-item px-2">
                                <a class="nav-link active" href="#">Secondary Order</a>
                            </li>
                            <li class="nav-item px-2">
                                <a class="nav-link" href="../Masterfiles/Order_Approval.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Approval</a>
                            </li>
                        </ul>
                    </div>

                    <div class="offcanvas offcanvas-start " id="navbarSupportedContent">
                        <div class="offcanvas-header" style="border-bottom: 1px solid">
                            <h5 class="offcanvas-title" id="offcanvasExampleLabel">Order Managemant</h5>
                            <button type="button" class="btn-close text-reset" data-bs-dismiss="offcanvas" aria-label="Close"></button>
                        </div>
                        <ul class="navbar-nav  mb-2 mb-lg-0">
                            <%--me-auto--%>
                    <%-- <li class="nav-item px-3">
                                <a class="nav-link" aria-current="page" href="../Masterfiles/Order_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Order Status</a>
                            </li>
                            <li class="nav-item px-3">
                                <a class="nav-link " href="../Masterfiles/Priorder_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Primary Order</a>
                            </li>
                            <li class="nav-item px-3" style="background-color: #754bc7;">
                                <a class="nav-link active" href="#" style="color: white;">Secondary Order</a>
                            </li>
                            <li class="nav-item px-3">
                                <a class="nav-link" href="../Masterfiles/Order_Approval.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Approval</a>
                            </li>
                        </ul>
                    </div>--%>
                </div>
            </nav>
        </header>

        <div class="px-3">
            <div class="card">
                <div class="card-body">
                    <div class="row mt-2">
                        <div class="col-12 col-xs-12 col-sm-12 col-md-6 col-lg-3 col-xl-3 col-xxl-3 ddlff" style="display: none;">
                            <div class="input-group mb-3">
                                <label class="form-label">Field Force List</label>
                                <select class="form-select form-select-lg selectpicker" data-live-search="true" id="fflist">
                                </select>
                                <button class="btn btn btn-info" type="button" onclick="loadproductlist()">GO</button>
                            </div>
                        </div>
                        <div class="col-12 col-xs-12 col-sm-12 col-md-6 col-lg-3 col-xl-3 col-xxl-3">
                            <div class="form-group mb-3">
                                <label class="form-label">Stockist</label>
                                <select class="form-select form-select-lg selectpicker" data-live-search="true" id="stocki">
                                </select>
                            </div>
                        </div>
                        <div class="col-12 col-xs-12 col-sm-12 col-md-6 col-lg-3 col-xl-3 col-xxl-3">
                            <div class="form-group mb-3">
                                <label class="form-label">Date of Order</label>
                                <input type="text" class="form-control form-control-lg startDate" max="" readonly />
                            </div>
                        </div>
                        <div class="col-12 col-xs-12 col-sm-12 col-md-6 col-lg-3 col-xl-3 col-xxl-3">
                            <div class="input-group mb-3">
                                <label class="form-label">Customer Type</label>
                                <select class="form-select form-select-lg selectpicker" data-live-search="true" id="cusmode">
                                    <option selected value="">---Select---</option>
                                    <option value="1">Pharmacist/Chemist</option>
                                    <option value="2">Hospital</option>
                                    <option value="3">Doctors</option>
                                    <option value="4">Unlisted Dr</option>
                                </select>
                                <button class="btn btn btn-info" type="button" id="button-addon2" onclick="loadcustomer()">GO</button>
                            </div>

                        </div>
                        <div class="col-12 col-xs-12 col-sm-12 col-md-6 col-lg-3 col-xl-3 col-xxl-3">
                            <div class="form-group mb-3">
                                <label class="form-label">Customer List</label>
                                <select class="form-select form-select-lg selectpicker" data-live-search="true" id="customers">
                                </select>
                            </div>
                        </div>
                    </div>
                    <div class="divider my-3"></div>
                    <div class="row" style="display: flex; justify-content: end;">
                        <div class=" col-12 col-md-2">
                            <input type="text" id="searchBar" class="search-bar form-control serchprod" placeholder="Search Product Name... " onkeyup="filterTable()">
                        </div>
                    </div>
                    <div class="table-responsive primary-order-table mt-3 tableFixHead">
                        <table class="table table-borderless" id="secondaryOrder">
                            <thead class="th-color">
                                <tr>
                                    <th style="width: 40px;"></th>
                                    <th>Product Name</th>
                                    <th>Order Qty</th>
                                    <th class="focneed">FOC </th>
                                    <th class="d-none d-md-table-cell">Pack</th>
                                    <th class="d-none d-md-table-cell">Rate</th>
                                    <th class="d-none d-md-table-cell">Order Value</th>
                                    <th class="d-none d-md-table-cell">Discount(%)</th>
                                    <th class="d-none d-md-table-cell">Remarks</th>
                                </tr>
                            </thead>
                            <tbody class="height-fix">
                            </tbody>
                            <tfoot class="">
                                <tr class="clickable-foot">
                                    <th colpan="2" class="th-color">TOTAL</th>
                                    <th>
                                        <lable class="totordqty">
                                    </th>
                                    <th>
                                        <lable class="totfocqty focneed">
                                    </th>
                                    <th class="d-none d-md-table-cell"></th>
                                    <th class="d-none d-md-table-cell"></th>
                                    <th class="d-none d-md-table-cell">
                                        <lable class="totordval"></lable>
                                    </th>
                                    <th class="d-none d-md-table-cell"></th>
                                    <th></th>
                                </tr>
                                <%--<tr class="expandable-row d-md-none">
                                    <td colspan="8">
                                        <div class="expandable-content">
                                            <div class="row">
                                                <div class="col-6">
                                                    <p>
                                                        <strong>Order Qty:</strong>
                                                        <lable class="totordqty">
                                                    </p>
                                                </div>

                                                <div class="col-6">
                                                    <p>
                                                        <strong>Order Value:</strong>
                                                        <lable class="totordval">
                                                    </p>
                                                </div>
                                                <div class="col-6">
                                                    <p><strong>Rate:</strong></p>
                                                </div>
                                                <div class="col-6">
                                                    <p><strong>Discount:</strong> 0%</p>
                                                </div>
                                            </div>
                                        </div>
                                    </td>
                                </tr>--%>
                            </tfoot>
                        </table>
                    </div>
                </div>
                <div class="card-footer p-3" style="margin-bottom: 80px;">
                    <div class="text-end" style="display: flex; align-items: center; justify-content: end;">
                        <button class="btn-th-outline" type="button" onclick="backurl()">BACK</button>
                        <button class="btn-th-bg ms-2 " type="button" onclick="openpreview()" data-bs-toggle="offcanvas" data-bs-target="#Preview">NEXT</button>
                        <%--d-block d-sm-none --%>
                        <%--<button class="btn-th-bg ms-2 d-none d-sm-block" type="button" onclick="Savepriord()">SAVE</button>--%>
                    </div>
                </div>
            </div>
        </div>
        <div id="loaderwrapper" class="loader-wrapper" tyle="display: none;">
            <div class="loaders">
                <img src="../images/orderbook/loader-Animation.gif" alt="Loading..." style="width: 100px; height: 100px;"><label style="font-weight: bolder;">Loading.....</label>
            </div>
        </div>
        <div id="loaderorder" class="loader-wrapper" style="display: none;">
            <div class="loaders">
                <img src="../images/orderbook/orderdone.png" alt="Loading..." style="width: 100px; height: 100px;"><label style="font-weight: bolder;">Order Successfully Placed...</label>
            </div>
        </div>
        <div id="overlay"></div>
        <div id="confirmDialog">
            <p style="color: white;">Do you want to go Back?</p>
            <button onclick="handleConfirm(true)">Yes</button>
            <button onclick="handleConfirm(false)">No</button>
        </div>
        <div id="alertbox" class="loader-wrapper" style="display: none; background-color: rgb(255 255 255 / 30%)">
            <div class="loaders d-block d-sm-none" style="background-color: darkgoldenrod; top: 90%; padding: 5px 12px 5px 14px;">
                <label style="font-weight: bolder;" class="alertmsg"></label>
            </div>
            <div class="loaders d-none d-sm-block" style="background-color: darkgoldenrod; top: 90%; padding: 5px 12px 5px 14px;">
                <label style="font-weight: bolder;" class="alertmsg"></label>
            </div>
        </div>
    </div>
    <!-- =================================== Remarks Offcanvas ================================= -->
    <section>
        <div class="offcanvas offcanvas-end" tabindex="-1" id="remarks" aria-labelledby="offcanvasExampleLabel">
            <div class="offcanvas-header py-3">
                <h5 class="mb-0 th-color">Remarks</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
            </div>
            <div class="divider"></div>
            <div class="offcanvas-body">
                <div>
                    <textarea class="form-control" id="floatingTextarea" style="min-height: 100px;" maxlength="150"></textarea>
                </div>
            </div>
            <div class="divider">
            </div>
            <div class="offcanvas-footer" style="margin-bottom: 80px;">
                <div class="text-end">
                    <button type="button" class="btn-th-bg" style="min-width: 200px;" onclick="savremks()">SAVE REMARKS</button>
                </div>
            </div>
        </div>
    </section>
    <!-- =================================== Remarks Offcanvas ================================= -->
    <!-- =================================== Preview Offcanvas ================================= -->
    <section>
        <div class="offcanvas offcanvas-end" tabindex="-1" id="Preview" aria-labelledby="offcanvasExampleLabel">
            <div class="offcanvas-header py-3">
                <h5 class="mb-0 th-color">Order Preview [Secondary]</h5>
                <button type="button" class="btn-close" data-bs-dismiss="offcanvas" aria-label="Close"></button>
            </div>
            <div class="divider"></div>
            <div class="offcanvas-body">
                <div>
                    <table class="prework">
                        <tr>
                            <td style="width: 110px;">
                                <label style="font-size: 10px;">Stockist Name:</label></td>
                            <td>
                                <label style="font-size: 10px;" id="ssnampre"></label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 110px;">
                                <label style="font-size: 10px;" id="cusmonam"></label>
                            </td>
                            <td>
                                <label style="font-size: 10px;" id="stkpre"></label>
                            </td>
                        </tr>
                        <tr>
                            <td style="width: 110px;">
                                <label style="font-size: 10px;">Order Date    :</label></td>
                            <td>
                                <label id="ordtpre" style="font-size: 10px;"></label>
                                <br />
                            </td>
                        </tr>
                    </table>
                </div>
                <div>
                    <table id="prewprod" class="prework" style="text-align: center;">
                        <thead>
                            <tr>
                                <th style="font-size: 10px;">Product Name</th>
                                <th style="font-size: 10px;">Order Qty</th>
                                <th style="font-size: 10px;" class="focneed">FOC Qty</th>
                                <th style="font-size: 10px;">Order Value</th>
                            </tr>
                        </thead>
                        <tbody style="min-height: 60px; max-height: 250px;"></tbody>
                    </table>
                </div>
                <div id="minorlbl" style="display: none">
                    <label class="blink" id="minvallbl"></label>
                </div>
            </div>
            <div class="divider">
                <table class="prework" style="margin-left: 10px;">
                    <tr>
                        <td>
                            <label style="font-size: 10px;">Net Qty</label></td>
                        <td>
                            <lable style="font-size: 10px;" id="totordpre"></lable>
                        </td>
                        <td>
                            <label style="font-size: 10px;">Order Value</label></td>
                        <td>
                            <lable style="font-size: 10px;" id="totvalpre"></lable>
                        </td>
                    </tr>
                    <tr id="discntrw">
                        <td>
                            <label style="font-size: 10px;">Discount %</label></td>
                        <td>
                            <input type="number" min="0" max="99" id="discper" /></td>
                        <td>
                            <label style="font-size: 10px;">Discount </label>
                        </td>
                        <td>
                            <lable style="font-size: 10px;" id="Discountvalue"></lable>
                        </td>
                    </tr>
                    <tr>
                        <td colspan="2"></td>
                        <td>
                            <label style="font-size: 10px;">Gross  Value</label></td>
                        <td>
                            <lable style="font-size: 10px;" id="Totgross"></lable>
                        </td>
                    </tr>
                </table>
            </div>
            <div id="imageModal" style="display: none">
                <button id="closeButton">Close</button>
                <img id="modalImage" />
            </div>
            <div class="offcanvas-footer p-3" style="margin-bottom: 150px;">
                <div class="text-end">
                    <div style="display: flex; display: none" id="attdiv">
                        <img id="preview" style="width: 60px; height: 60px; display: none; cursor: pointer" />
                        <input type="file" id="imageInput" accept="image/*" />
                        
                    </div>
                    <label>[Image only]</label>
                    <br />
                    <button type="button" class="btn-th-bg" style="min-width: 200px;" onclick="Savesecord()">Submit Order</button>
                </div>
            </div>
        </div>
    </section>
    <!-- =================================== Preview Offcanvas ================================= -->
    <script type="text/javascript" src="https://cdn.jsdelivr.net/momentjs/latest/moment.min.js"></script>
    <script type="text/javascript">
        $(function () {
            var start = moment().subtract(6, 'days');
            var end = moment();
        });
    </script>
    <script>
        var ssdetail = [], prddetail = [], fieldforce = []; var sfcode = '', stkmodes = ''; let foccondi = 0, attachcondi = 0, disccondi = 0;
        $(document).ready(function () {
            $('#loaderwrapper').show();
            $(".startDate").datepicker({
                dateFormat: "dd/mm/yy",
                maxDate: 0,
                minDate: -60
            });
            const today = $.datepicker.formatDate("dd/mm/yy", new Date());
            $(".startDate").val(today);
            $(".selectpicker").selectpicker();

            //$(".clickable-row").on("click", function () {
            //    $(this).parent().next(".expandable-row").toggle();
            //});
            //$(".clickable-foot").on("click", function () { 

            //    $(this).next(".expandable-row").toggle();
            //});
            //let selectedRow;
            //document.querySelectorAll('.remarks-td').forEach(td => {
            //    td.addEventListener('click', function () {
            //        selectedRow = this.closest('tr');
            //    });
            //});

            checkColumnVisibility();

            $(window).resize(function () {
                checkColumnVisibility();
            });
            sfcode = '<%=sfcode%>';
            if (sfcode.startsWith('MR')) {
                loadstokist(); loadfocned(); loadproduct();
            } else if (sfcode.startsWith('MGR')) {
                $('.ddlff').show(); loadfflist();
            } else {
                console.log('The sfcode does not start with MR or MGR.');
            }
            setTbodyHeight();
            $('#loaderwrapper').hide();
        });

        function updateNetworkStatus() {
            const statusDiv = document.getElementById('status');
            if (navigator.onLine) {
                var alrt = 'You are back Online..'; toggleOffcanvas(); showAndHideAlertBox(alrt); return;
            } else {
                var alrt = 'Check Network Connection..'; toggleOffcanvas(); showAndHideAlertBox(alrt); return;
            }
        }
        function updateNetworkStatusev() {
            const statusDiv = document.getElementById('status');
            if (navigator.onLine) {

            } else {
                var alrt = 'Check Network Connection..'; toggleOffcanvas(); showAndHideAlertBox(alrt); return;
            }
        }
        window.addEventListener('online', updateNetworkStatus);
        window.addEventListener('offline', updateNetworkStatus);
        document.addEventListener('click', updateNetworkStatusev);
        document.addEventListener('keydown', updateNetworkStatusev);


        const imageInput = document.getElementById('imageInput');
        const preview = document.getElementById('preview');
        const imageModal = document.getElementById('imageModal');
        const modalImage = document.getElementById('modalImage');
        const closeButton = document.getElementById('closeButton');
        const allowedExtensions = /\.(jpg|jpeg|png|rar|zip|zipx|7z)$/i; // Allowed extensions
        const maxSize = 2 * 1024 * 1024;
        //imageInput.addEventListener('change', function (event) {
        //    const file = event.target.files[0];

        //    if (file && file.type.startsWith('image/')) {
        //        const reader = new FileReader();
        //        reader.onload = function (e) {
        //            preview.src = e.target.result;
        //            modalImage.src = e.target.result;
        //            preview.style.display = 'block';
        //        };
        //        reader.readAsDataURL(file);
        //    } else {
        //        alert('Please upload a valid image file.');
        //        preview.style.display = 'none';
        //    }
        //});
        imageInput.addEventListener('change', function (event) {
            var fileUpload = $("#imageInput").get(0);
            var files = fileUpload.files;
            if (files.length > 1) {
                var attclbl = 'Cannot Submit multiple attached file..Select Single file only...';
                $('#minvallbl').html(''); $('#minvallbl').html(attclbl);
                $('#minorlbl').show();
                $('#loaderwrapper').hide();                
                return false;
            } 

            const file = event.target.files[0];
            if (file) {
                const fileName = file.name;
                const fileSize = file.size;
                
                if (!allowedExtensions.test(fileName)) {
                    var attclbl = 'Please upload a valid file (JPG, JPEG, PNG, RAR, ZIP, ZIPX, 7Z).';
                    $('#minvallbl').html('');
                    $('#minvallbl').html(attclbl);
                    $('#minorlbl').show();
                    $('#loaderwrapper').hide();
                    preview.style.display = 'none';
                    return;

                }
                
                if (fileSize > maxSize) {
                    var attclbl = 'File size exceeds 2MB. Please choose a smaller file.';
                    $('#minvallbl').html('');
                    $('#minvallbl').html(attclbl);
                    $('#minorlbl').show();
                    $('#loaderwrapper').hide();
                    preview.style.display = 'none';
                    return;
                }
                
                if (file.type.startsWith('image/')) {
                    const reader = new FileReader();
                    reader.onload = function (e) {
                        preview.src = e.target.result;
                        modalImage.src = e.target.result;
                        preview.style.display = 'block';
                         $('#minvallbl').html('');                    
                        $('#minorlbl').show()
                    };
                    reader.readAsDataURL(file);
                } else {                  
                    var attclbl = 'File uploaded successfully, but preview is available only for images.';
                    $('#minvallbl').html('');
                    $('#minvallbl').html(attclbl);
                    $('#minorlbl').show();
                    $('#loaderwrapper').hide();
                    preview.style.display = 'none';
                }
            } else {                
                var attclbl = 'No file selected.';
                    $('#minvallbl').html('');
                    $('#minvallbl').html(attclbl);
                    $('#minorlbl').show();
                    $('#loaderwrapper').hide();
                preview.style.display = 'none';
            }
        });

        preview.addEventListener('click', function () {
            imageModal.style.display = 'flex';
        });

        closeButton.addEventListener('click', function () {
            imageModal.style.display = 'none';
        });

        imageModal.addEventListener('click', function (event) {
            if (event.target === imageModal) {
                imageModal.style.display = 'none';
            }
        });
        function saveattach(fvsd) {
            var filename = "";
            var fileUpload = $("#imageInput").get(0);
            var files = fileUpload.files;

            var data = new FormData();
            if (files.length > 0) {
                for (var i = 0; i < files.length; i++) {
                    var fileSize = files[i].size;
                    var maxSize = 2 * 1024 * 1024;

                    //if (fileSize > maxSize) {
                    //    alert('File size exceeds 2MB. Please choose a smaller file.');
                    //    return false; // Prevent form submission
                    //}
                    const now = moment();
                    const formattedDate = now.format("YYYY-MM-DD-HH-mm-ss");
                    filename = fvsd + '-' + 'MR6456' + '-' + formattedDate + '.' + files[i].name.split('.').pop().toLowerCase();
                    //var fileExtension = files[i].name.split('.').pop().toLowerCase();
                    data.append(filename, files[i]);
                    data.append(filename, '');
                    //filename = filename + '.' + fileExtension;
                }

                //var allowedExtensions = /(\.jpg|\.jpeg|\.png|\.rar|\.zip|\.zipx|\.7z)$/i;

                //if (!allowedExtensions.exec(filename)) {
                //    alert('Please select a valid image file (JPG, JPEG, PNG, RAR, zip, zipx, 7Z).');
                //    return false;
                //}


                $.ajax({
                    //url: "Options/FileUploadHandler.ashx",
                    url: "orderbookHandler.ashx",
                    type: "POST",
                    data: data,
                    async: false,
                    contentType: false,
                    processData: false,
                    success: function (result) {
                        //alert(result);
                    },
                    error: function (err) {
                        alert(err.statusText)
                    }
                });
                 $.ajax({
                    type: "POST",
                    url: "Priorder_booking.aspx/updateattch",
                    async: false,
                    data: JSON.stringify({ trans_slno: fvsd, filename: filename }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        var messaege = JSON.parse(data.d) || [];

                    },
                });
            }
        }

        function setTbodyHeight() {
            const tbody = document.querySelector("#secondaryOrder tbody");
            const deviceWidth = window.innerWidth;

            if (deviceWidth <= 760) {

                tbody.style.maxHeight = "600px";
                tbody.style.minHeight = "10px";
            } else if (deviceWidth <= 1024) {

                tbody.style.maxHeight = "300px";
                tbody.style.minHeight = "10px";
            } else {

                tbody.style.maxHeight = "300px";
                tbody.style.minHeight = "10px";
            }
        }
        window.addEventListener("resize", setTbodyHeight);
        function backtohome() {
            var dAY = moment();
            var mon = dAY.format('MM');
            var yer = dAY.format('YYYY');
            const sfcode = '<%=sfcode%>';
            const result = sfcode.startsWith('MR') ? '1' : '2';
            window.location.href = "../MasterFiles/Dashboard_Menu.aspx?sfcode=<%=sfcode%>&cMnth=" + mon + "&cYr=" + yer + "&Div_code=<%=divcode%>&sf_type=" + result + "";
        }
        const textarea = document.getElementById('floatingTextarea');
        textarea.addEventListener('input', function () {

            textarea.value = textarea.value
                .replace(/['"]/g, '')
                .replace(/^\s+/, '');

            const maxLength = 150;
            if (textarea.value.length > maxLength) {
                textarea.value = textarea.value.substring(0, maxLength);
            }

        });
        document.getElementById("searchBar").addEventListener("focus", function () {
            const searchBar = document.getElementById("searchBar");
            const rect = searchBar.getBoundingClientRect();
            const offset = window.scrollY + rect.top;
            window.scrollTo({
                top: offset - 40,
                behavior: "smooth"
            });
        });
        function checkColumnVisibility() {
            var isOrderValueColumnHidden = $('#secondaryOrder th:contains("Order Value")').css('display') === 'none';
            if (isOrderValueColumnHidden) {
                //$(".expandable-row").show();
                filterTable();
            } else {
                $(".expandable-row").hide();
            }
        }
        function backurl() {

            document.getElementById('confirmDialog').style.display = 'block';
            document.getElementById('overlay').style.display = 'block';
        }
        function handleConfirm(isConfirmed) {

            document.getElementById('confirmDialog').style.display = 'none';
            document.getElementById('overlay').style.display = 'none';

            if (isConfirmed) {
                window.location.href = "../Masterfiles/order_booking.aspx?sfcode=<%=sfcode%>&div_code=<%=divcode%>";
            } else {
                return;
            }
        }
        function backurls() {

            window.location.href = "../Masterfiles/order_booking.aspx?sfcode=<%=sfcode%>&div_code=<%=divcode%>";
        }
        function filterTable() {
            const searchInput = document.getElementById("searchBar").value.toLowerCase();
            const table = document.getElementById("secondaryOrder");
            const rows = table.getElementsByTagName("tbody")[0].getElementsByTagName("tr");
            const rowfo = table.getElementsByTagName("tfoot")[0].getElementsByTagName("tr");

            for (let row of rows) {
                if (row.childElementCount > 2) {
                    const productName = row.cells[1].textContent.toLowerCase();
                    row.style.display = productName.includes(searchInput) ? "" : "none";
                    if (row.style.display == "none") {
                        row.nextElementSibling.style.display = 'none';
                    } else {
                        row.nextElementSibling.style.display = 'table-row';
                    }

                }
            }
            for (let row of rowfo) {
                if (row.childElementCount > 2) {
                    const productName = row.cells[1].textContent.toLowerCase();
                    if (row.style.display == "none") {
                        row.nextElementSibling.style.display = 'none';
                    }
                    //else {
                    //    row.nextElementSibling.style.display = 'table-row';
                    //}

                }
            }
        }
        function toggleSearchBar() {
            const searchBar = document.getElementById("searchBar");
            searchBar.style.display = searchBar.style.display === "none" ? "block" : "none";
            if (searchBar.style.display === "block") {
                $('#searchbr').show();
                searchBar.focus();
            } else {
                $('#searchbr').hide();
                $('#searchBar').val('');
                filterTable();
            }
        }
        //$(".toggle-checkbox").on("change", function () {
        //    $(this).closest("tr").find(".toggle-input").prop("disabled", !this.checked);
        //});
        function loadproductlist() {
            sfcode = $('#fflist').val();
            if (sfcode == '') { var alrt = 'Select Fieldforce..'; showAndHideAlertBox(alrt); return; }
            loadstokist(); loadfocned();
            loadproduct();
        }
        function loadfocned() {
            $.ajax({
                type: "POST",
                url: "secorder_booking.aspx/loadfocned",
                async: false,
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var focarru = JSON.parse(data.d) || [];
                    foccondi = parseFloat(focarru[0].FOC_Needed);
                    attachcondi = parseFloat(focarru[0].Attachment_Needed);
                    disccondi = parseFloat(focarru[0].Discount_Needed);
                },
                error: function (response) { }
            });
        }
        function loadfflist() {
            $.ajax({
                type: "POST",
                url: "Secorder_booking.aspx/loadffdetail",
                async: false,
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    fieldforce = JSON.parse(data.d) || [];
                    var Sf_name = $("#fflist");
                    Sf_name.empty();
                    if (fieldforce.length > 0) {
                        Sf_name.append($('<option value="">--- Select Field Force---</option>'));
                        for (var i = 0; i < fieldforce.length; i++) {
                            Sf_name.append($('<option value="' + fieldforce[i].Sf_Code + '">' + fieldforce[i].sf_name + '</option>'));
                        }
                    }
                    Sf_name.selectpicker('refresh');
                },
                error: function (response) { }
            });
        }
        function loadstokist() {
            $.ajax({
                type: "POST",
                url: "Secorder_booking.aspx/loadstokist",
                async: false,
                data: "{'sfcode':'" + sfcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var stkdetail = JSON.parse(data.d) || [];
                    var Stks = $("#stocki");
                    Stks.empty();
                    Stks.selectpicker('destroy');
                    Stks.selectpicker('refresh')
                    if (stkdetail.length > 0) {
                        Stks.append($('<option value="">--- Select Stockist---</option>'));
                        for (var i = 0; i < stkdetail.length; i++) {
                            Stks.append($('<option value="' + stkdetail[i].Stockist_Code + '" strate="' + stkdetail[i].State_Code + '">' + stkdetail[i].Stockist_Name + '</option>'));
                        }
                    }
                    Stks.selectpicker('refresh');
                },
                error: function (response) { }
            });
        }
        function loadcustomer() {
            var Sf_name = $("#customers");
            Sf_name.empty();// Get the select element
            var optionCount = Sf_name.find("option").length;
            Sf_name.selectpicker('destroy');
            Sf_name.selectpicker('refresh');
            var stkmode = $('#cusmode').val();
            var stkm = $('#cusmode option:selected').text();
            stkmodes = stkm;
            if (stkmode !== '') {
                $.ajax({
                    type: "POST",
                    url: "Secorder_booking.aspx/loadcustomer",
                    async: false,
                    data: JSON.stringify({ stkmode: stkmode, sfcode: sfcode }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        var customer = JSON.parse(data.d) || [];
                        if (customer.length > 0) {
                            Sf_name.append($('<option value="">--- Select Customer ---</option>'));
                            customer.forEach(function (cust) {
                                Sf_name.append(
                                    $('<option></option>')
                                        .val(cust.code)
                                        .text(cust.Name)
                                );
                            });
                        } else {
                            Sf_name.append($('<option value="">--- No Data Available ---</option>'));
                        }

                        Sf_name.selectpicker();
                        Sf_name.selectpicker('refresh');
                    },
                    error: function (response) {
                        console.error("Error loading customers:", response);
                    }
                });
            } else {
                var Sf_name = $("#customers");
                Sf_name.empty(); // Clear the old options
                Sf_name.append($('<option value="">--- Select Customer mode---</option>')); // Default option
                Sf_name.selectpicker('refresh'); // Refresh the selectpicker
            }
        }
        function loadproduct() {
            $('#loaderwrapper').show();
            $.ajax({
                type: "POST",
                url: "Secorder_booking.aspx/loadproduct",
                async: false,
                data: "{'sfcode':'" + sfcode + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    prddetail = JSON.parse(data.d) || [];
                    reloadproduct();
                },
                error: function (response) { }
            });
        }
        function reloadproduct() {

            $('#secondaryOrder tbody').html('');
            if (prddetail.length > 0) {
                str = '';
                for (var i = 0; i < prddetail.length; i++) {
                    str += '<tr><td code=' + prddetail[i].Product_Code_SlNo + ' style="width:40px;"><div class="form-check"><input class="form-check-input toggle-checkbox" type="checkbox" style="width: 22px; height: 22px"onchange="qtyenble(this)" /></div></td>' +
                        '<td class="text-uppercase clickable-row name" >' + prddetail[i].Product_Detail_Name + '</td ><td><input class="form-control toggle-input" type="number" min="0" step="1" style="min-width: 80px; max-width: 80%;" disabled onkeyup="validateInput(this)" onchange="validateInput(this)" /></td><td class="focneed"><input class="form-control foc-input" type="number" min="0" step="1" style="min-width: 80px; max-width: 80%;" disabled  /></td>' +
                        '<td class="d-none d-md-table-cell pack" >' + prddetail[i].Product_Sale_Unit + '</td><td class="d-none d-md-table-cell rate">' + prddetail[i].Retailor_Price + '</td><td class="d-none d-md-table-cell"><label class="orderval"></label></td><td class="d-none d-md-table-cell">0%</td> ' +
                        '<td class="d-none d-md-table-cell remarks-td" rmks="" onclick="selectRow(this)" data-bs-toggle="offcanvas" data-bs-target="#remarks" disabled><div class="pointer"><img src="../images/orderbook/remarks-icon.svg" alt="remarks-icon" /><span class="th-color">Remarks</span></div></td></tr >' +
                        '<tr class="expandable-row d-md-none"><td colspan="8" pname=\'' + prddetail[i].Product_Detail_Name + '\'><div class="expandable-content"><div class="row"><div class="col-6"><p><strong>Pack:</strong> ' + prddetail[i].Product_Sale_Unit + '</p></div>' +
                        '<div class="col-6"><p><strong>Rate:</strong> ' + prddetail[i].Retailor_Price + '</p></div><div class="col-6"><p><strong >Order Value:</strong> <label class="orderval"></label></p></div>' +
                        '<div class="col-6"><p><strong>Discount:</strong> 0%</p></div><div class="col-6"><p><strong>Remarks:</strong><img src="../images/orderbook/remarks-icon.svg" alt="remarks-icon" disabled class="remarks-td" data-bs-toggle="offcanvas" onclick="selectRow(this)" data-bs-target="#remarks" /></p></div>' +
                        '</div></div></td></tr>';
                }
                $('#secondaryOrder tbody').append(str);
                checkColumnVisibility();
            }
            //$('#secondaryOrder').on('click', '.remarks-td', function () {
            //    let row = $(this).closest('tr');
            //    var productName = row.find('.clickable-row').text().trim();
            //    if (productName == '') { productName = row.find('td:first').attr('pname'); }
            //    $('#floatingTextarea').attr('placeholder', `Enter remarks for ${productName}`);
            //    $('#floatingTextarea').val('');
            //});
            if (foccondi == 1) {
                $('.focneed').hide();
            }
            $('#loaderwrapper').hide();
        }
        function qtyenble(checkbox) {
            var row = $(checkbox).closest('tr');
            var tbody = $('#secondaryOrder tbody');
            var input = row.find('.toggle-input');
            var focinput = row.find('.foc-input');
            var btnn = row.find('.remarks-td');
            var btns = row.next('.expandable-row').find('.remarks-td');
            input.prop('disabled', !checkbox.checked);
            focinput.prop('disabled', !checkbox.checked);
            btnn.prop('disabled', !checkbox.checked);
            btns.prop('disabled', !checkbox.checked);

            if (checkbox.checked) {
                input.focus();
                var rowOffset = row.position().top; // Get position relative to the <tbody>
                var tbodyScrollTop = tbody.scrollTop(); // Current scroll position of the <tbody>
                var scrollToPosition = tbodyScrollTop + rowOffset - 25; // Adjust offset if needed
                tbody.animate({ scrollTop: scrollToPosition }, 100);
                const searchBar = document.querySelector('.toggle-input'); // Replace with actual search bar selector
                if (searchBar) {
                    //const rect = searchBar.getBoundingClientRect();
                    //const offset = window.scrollY + rect.top;
                    const rect = { bottom: 545, height: 33.5, left: 242.09375, right: 349.21875, top: 511.5, width: 107.125, x: 242.09375, y: 511.5 };
                    const offset = 411.5;
                    window.scrollTo({
                        top: offset - 180, // Adjust spacing for comfort
                        behavior: 'smooth' // Smooth scrolling effect
                    });
                }
            } else {
                input.val("");
                focinput.val("");
                updateOrderValue(input, 'ord');
            }
            input.off('keyup change').on('keyup change', function () {
                validateInput(this, "ord");
            });
            focinput.off('keyup change').on('keyup change', function () {
                validateInput(this, "f");
            });
        }
        function validateInput(input, tyo) {
            var row = $(input).closest('tr');
            var tbody = $('#secondaryOrder tbody');
            var rowOffset = row.position().top; // Get position relative to the <tbody>
            var tbodyScrollTop = tbody.scrollTop(); // Current scroll position of the <tbody>
            var scrollToPosition = tbodyScrollTop + rowOffset - 25; // Adjust offset if needed
            tbody.animate({ scrollTop: scrollToPosition }, 100);
            const searchBar = document.querySelector('.toggle-input'); // Replace with actual search bar selector
            if (searchBar) {
                //const rect = searchBar.getBoundingClientRect();
                //const offset = window.scrollY + rect.top;
                const rect = { bottom: 545, height: 33.5, left: 242.09375, right: 349.21875, top: 511.5, width: 107.125, x: 242.09375, y: 511.5 };
                const offset = 500.5;
                window.scrollTo({
                    top: offset - 180, // Adjust spacing for comfort
                    behavior: 'smooth' // Smooth scrolling effect
                });
            }
            const value = input.value.trim();

            // Regex to match up to 7 digits, with up to 2 decimal places
            const regex = /^\d{0,7}(\.\d{0,2})?$/;

            // Check if the value matches the regex
            if (!regex.test(value)) {
                // If not, remove invalid characters and reset the value
                const sanitizedValue = value.match(/^\d{0,7}(\.\d{0,2})?/);
                input.value = sanitizedValue ? sanitizedValue[0] : '';
            }
            updateOrderValue(input, tyo);
        }

        function updateOrderValue(input, tyo) {
            if (tyo == 'ord') {
                var row = $(input).closest('tr');
                var index = row.data('index');
                var quantity = ($(input).val() === "" || $(input).val() === undefined) ? "0" : $(input).val();

                var rate = row.find('.rate').text();
                if (rate && quantity) {
                    var orderValue = quantity * parseFloat(rate);
                    row.find('.orderval').text(orderValue.toFixed(2));
                    row.next('.expandable-row').find('.orderval').text(orderValue.toFixed(2));
                }
            }
            updateFooterTotals();
        }
        function updateFooterTotals() {
            var totalQty = 0;
            var totalfQty = 0;
            var totalValue = 0;
            $('#secondaryOrder tbody tr').each(function () {
                var row = $(this);
                var checkbox = row.find('.toggle-checkbox');

                if (checkbox.is(':checked')) {
                    var qty = parseFloat(row.find('.toggle-input').val()) || 0;
                    var fqty = parseFloat(row.find('.foc-input').val()) || 0;
                    var rate = parseFloat(row.find('.rate').text()) || 0;
                    totalQty += qty;
                    totalfQty += fqty;
                    totalValue += qty * rate;
                }
            });
            $('.totordqty').text(totalQty);
            $('.totfocqty').text(totalfQty);
            $('.totordval').text(totalValue.toFixed(2));
        }
        let selectedRow;

        function selectRow(tdElement) {
            selectedRow = tdElement.closest('tr');
            let remarks = tdElement.getAttribute('rmks');

            // If the current `rmks` is null, look for it in previous rows
            if (remarks == null) {
                let previousRow = selectedRow.previousElementSibling;
                while (previousRow) {
                    const previousRemarksTd = previousRow.querySelector('.remarks-td');
                    if (previousRemarksTd && previousRemarksTd.hasAttribute('rmks')) {
                        remarks = previousRemarksTd.getAttribute('rmks');
                        break;
                    }
                    previousRow = previousRow.previousElementSibling;
                }
            }

            // Set the placeholder and value in the textarea
            $('#floatingTextarea').attr('placeholder', 'Enter remarks');
            $('#floatingTextarea').val(remarks || '');  // If no remarks found, set empty
            if (remarks == null || remarks == '') {
                const $selectedRow = $(selectedRow);
                let productName = $selectedRow.find('.clickable-row').text().trim();

                if (productName == '') {
                    productName = $selectedRow.find('td:first').attr('pname');
                }

                $('#floatingTextarea').attr('placeholder', `Enter remarks for ${productName}`);
                $('#floatingTextarea').val('');;
            }

        }

        function savremks() {
            const remarks = document.getElementById('floatingTextarea').value;

            if (selectedRow) {
                let targetRow = selectedRow;
                let remarksTd = targetRow.querySelector('.remarks-td');
                while (!remarksTd.hasAttribute('rmks') && targetRow.previousElementSibling) {
                    targetRow = targetRow.previousElementSibling;
                    remarksTd = targetRow.querySelector('.remarks-td');
                }
                if (remarksTd) {
                    remarksTd.setAttribute('rmks', remarks);
                }
            }

            // Clear the input and hide the offcanvas
            document.getElementById('floatingTextarea').value = '';
            const offcanvas = bootstrap.Offcanvas.getInstance(document.getElementById('remarks'));
            offcanvas.hide();
        }
        function getCheckedProducts() {
            const saveprods = []; ordervalu = 0;
            const rows = document.querySelectorAll('#secondaryOrder tbody tr');

            for (let row of rows) {
                const checkbox = row.querySelector('.toggle-checkbox');

                // Check if checkbox is checked and the row has necessary elements
                if (checkbox && checkbox.checked) {
                    const code = row.querySelector('td[code]').getAttribute('code');
                    const name = row.querySelector('.name').textContent.trim();
                    const odqty = row.querySelector('.toggle-input').value;
                    const focqty = row.querySelector('.foc-input').value === '' ? '0' : row.querySelector('.foc-input').value;

                    if (odqty === '' || odqty == 0) {
                        var alrt = 'Enter the order qty for ' + name; toggleOffcanvas(); showAndHideAlertBox(alrt); return;
                    }

                    const pack = row.querySelector('.pack').textContent.trim();
                    const rate = row.querySelector('.rate').textContent.trim();
                    const orderval = row.querySelector('.orderval').textContent.trim();
                    const remarks = row.querySelector('.remarks-td').getAttribute('rmks');
                    ordervalu += parseFloat(orderval);
                    // Push the product details to the saveprods array
                    saveprods.push({
                        code: code,
                        name: name,
                        odqty: odqty,
                        pack: pack,
                        rate: rate,
                        orderval: orderval,
                        remarks: remarks,
                        focqty: focqty
                    });
                }
            }

            return saveprods; // Return collected products if no alert was triggered
        }
        function checkminorderval() {
            minval = 0;
            $('#minvallbl').html('');
            $.ajax({
                type: "POST",
                url: "secorder_booking.aspx/checkminorderval",
                async: false,
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var minvalarry = JSON.parse(data.d) || [];
                    minval = parseFloat(minvalarry[0].Min_order_Value_sec);
                    var alrlbl = 'Minimum Order Value is ' + minval;
                    $('#minvallbl').html(alrlbl);
                },
                error: function (response) { }
            });
            return minval;

        }
        var sstk = '', sstkname = '', stkmodes = '', ordate = '', stk = '', stkname = '', checkedProducts = []; let minval = 0, ordervalu = 0,
            Totorderval = 0, Totdiscper = 0, TotDiscval = 0, Totgrossval = 0;
        function Savesecord() {

            sstk = $('#stocki').val(); if (sstk == '') { var alrt = 'Select Stockist'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
            sstkname = $('#stocki option:selected').text();
            //stkmodes = $('#cusmode option:selected').text();
            if (stkmodes == '') { var alrt = 'Select Customer mode'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
            ordate = $('.startDate').val(); if (ordate == '') { var alrt = 'Select Order Date'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
            stk = $('#customers').val(); if (stk == '' || stk == null) { var alrt = 'Select Customer'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
            stkname = $('#customers option:selected').text();
            checkedProducts = getCheckedProducts();
            if (checkedProducts.length == 0) {
                var alrt = 'Select Products for Order'; toggleOffcanvas(); showAndHideAlertBox(alrt); return;
            }
            Totorderval = parseFloat(document.getElementById('totvalpre').innerText) || 0;
            Totdiscper = parseFloat($('#discper').val()) || 0;
            TotDiscval = parseFloat(document.getElementById('Discountvalue').innerText) || 0;
            Totgrossval = parseFloat(document.getElementById('Totgross').innerText) || 0;
            console.log(JSON.stringify({ sstk: sstk, sstkname: sstkname, stkmodes: stkmodes, ordate: ordate, stk: stk, stkname: stkname, checkedProducts: checkedProducts, Totorderval: Totorderval, Totdiscper: Totdiscper, TotDiscval: TotDiscval, Totgrossval: Totgrossval }));

            $('#loaderwrapper').show();
            var filename = "";
            var fileUpload = $("#imageInput").get(0);
            var files = fileUpload.files;
            if (files.length > 1) {
                var attclbl = 'Cannot Submit multiple attached file..Select Single file only...';
                $('#minvallbl').html(''); $('#minvallbl').html(attclbl);
                $('#minorlbl').show();
                $('#loaderwrapper').hide();
                // toggleoncanvas();
                return false;
            } else {
                if (files.length > 0) {
                    //for (var i = 0; i < files.length; i++) {

                    //    const now = moment();
                    //    const formattedDate = now.format("YYYY-MM-DD-HH-mm-ss");
                    //    filename = files[0].name.split('.').pop().toLowerCase();

                    //}
                    var filename = '.' + files[0].name.split('.').pop().toLowerCase();
                    var allowedExtensions = /\.(jpg|jpeg|png|rar|zip|zipx|7z)$/i;

                    if (!allowedExtensions.test(filename)) {
                        var attclbl = 'Please select a valid image file (JPG, JPEG, PNG, RAR, ZIP, ZIPX, 7Z).';
                        $('#minvallbl').html('');
                        $('#minvallbl').html(attclbl);
                        $('#minorlbl').show();
                        $('#loaderwrapper').hide();
                        return;
                    }
                    var fileSize = files[0].size; // Size in bytes
                    var maxSize = 2 * 1024 * 1024; // 2 MB in bytes

                    if (fileSize > maxSize) {
                        var attclbl = 'File size exceeds 2MB. Please choose a smaller file.';
                        $('#minvallbl').html('');
                        $('#minvallbl').html(attclbl);
                        $('#minorlbl').show();
                        $('#loaderwrapper').hide();
                        return;
                    }
                }

            }
            minorderval = checkminorderval();
            Totgrossval = parseFloat(document.getElementById('Totgross').innerText) || 0;
            if (Totgrossval >= minorderval) {
                toggleOffcanvas();
                const myTimeout = setTimeout(Savesecords, 2000);
                // alert('hdvbi');
            } else {
                $('#loaderwrapper').hide();
                $('#minorlbl').show();
                toggleoncanvas();
            }


        }
        function toggleoncanvas() {
            const offcanvasElement = document.getElementById('Preview');
            const offcanvasInstance = bootstrap.Offcanvas.getInstance(offcanvasElement);
            const isVisible = offcanvasElement.classList.contains('none');
            if (isVisible) {
                offcanvasInstance.show();
                console.log("Offcanvas is now show.");
            } else {
                offcanvasInstance.show();
                console.log("Offcanvas is already show.");
            }
        }
        function toggleOffcanvas() {
            const offcanvasElement = document.getElementById('Preview');
            const offcanvasInstance = bootstrap.Offcanvas.getInstance(offcanvasElement);
            const isVisible = offcanvasElement.classList.contains('show');
            if (isVisible) {
                offcanvasInstance.hide();
                console.log("Offcanvas is now hidden.");
            } else {
                console.log("Offcanvas is already hidden.");
            }
        }
        function Savesecords() {
            //saveattach('31');
            if (navigator.onLine) {
                $.ajax({
                    type: "POST",
                    url: "Secorder_booking.aspx/savesecorder",
                    async: false,
                    data: JSON.stringify({ sstk: sstk, sstkname: sstkname, stkmodes: stkmodes, ordate: ordate, stk: stk, stkname: stkname, checkedProducts: JSON.stringify(checkedProducts), Totorderval: Totorderval, Totdiscper: Totdiscper, TotDiscval: TotDiscval, Totgrossval: Totgrossval }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        var messaege = JSON.parse(data.d) || [];
                        if (messaege[0].Status == 'Success') {
                            $('#loaderorder').show();
                            saveattach(messaege[0].Detail);
                            const myTimeout = setTimeout(backurls, 2000);
                        } else {

                            var alrt = 'Error Occure- -:' + messaege[0].Detail; showAndHideAlertBox(alrt); return;
                        }
                    },
                    error: function (response) { }
                });
                $('#loaderwrapper').hide();
            } else {
                $('#loaderwrapper').hide();
                var alrt = 'Check Network Connection..'; toggleOffcanvas(); showAndHideAlertBox(alrt); return;
            }


        }
        function openpreview() {
            $('#minorlbl').hide();
            if ($('.ddlff').is(':visible')) {
                var ffman = $('#fflist').val(); if (ffman == '' || ffman == null) { var alrt = 'Select Field Force..'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
            }
            sstk = $('#stocki').val(); if (sstk == '' || sstk == null) { var alrt = 'Select Stockist'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
            sstkname = $('#stocki option:selected').text();
            //stkmodes = $('#cusmode option:selected').text();
            if (stkmodes == '') { var alrt = 'Select Customer mode'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
            ordate = $('.startDate').val(); if (ordate == '') { var alrt = 'Select Order Date'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
            stk = $('#customers').val(); if (stk == '' || stk == null) { var alrt = 'Select Customer'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
            stkname = $('#customers option:selected').text();
            checkedProducts = getCheckedProducts();
            if (checkedProducts.length == 0) {
                var alrt = 'Select Products for Order'; toggleOffcanvas(); showAndHideAlertBox(alrt); return;
            }
            let latitude = '', longitude = '';
            //if (navigator.geolocation) {
            //    navigator.geolocation.getCurrentPosition(
            //        (position) => {
            //            // Update the outer variables with the values
            //            latitude = position.coords.latitude;
            //            longitude = position.coords.longitude;

            //            console.log("Latitude: ", latitude, "Longitude: ", longitude);

            //            // Perform further actions here, e.g., send data to the server or use the values
            //        },
            //        (error) => {
            //            // Handle error
            //            const alrt = 'Unable to retrieve location.';
            //            toggleOffcanvas();
            //            showAndHideAlertBox(alrt);
            //            return;
            //        }
            //    );
            //} else {
            //    // Handle case where Geolocation is not supported
            //    const alrt = 'Geolocation is not supported by your browser.';
            //    toggleOffcanvas();
            //    showAndHideAlertBox(alrt);
            //    return;
            //}


            $('#ssnampre').html(sstkname);
            $('#cusmonam').html(stkmodes + ' Name :');
            $('#ordtpre').html(ordate);
            //$('#ordtpre').html(ordate + '-' + latitude + '-' + longitude);
            $('#stkpre').html(stkname);
            $('#prewprod tbody').html('');

            let stri = '';
            let totqty = 0;
            let totval = 0;

            for (let i = 0; i < checkedProducts.length; i++) {
                stri += '<tr>' +
                    '<td><label style="font-size:10px;">' + checkedProducts[i].name + '</label></td>' +
                    '<td><label style="font-size:10px;">' + checkedProducts[i].odqty + '</label></td>' +
                    '<td class="focneed"><label style="font-size:10px;">' + checkedProducts[i].focqty + '</label></td>' +
                    '<td><label style="font-size:10px;">' + checkedProducts[i].orderval + '</label></td>' +
                    '</tr>';
                totqty += parseFloat(checkedProducts[i].odqty) || 0;
                totval += parseFloat(checkedProducts[i].orderval) || 0;
            }
            $('#prewprod tbody').append(stri);
            if (foccondi == 1) {
                $('.focneed').hide();
            }
            if (attachcondi == 1) {
                $('#attdiv').hide();
            } else {
                $('#attdiv').show();
                $('#attdiv').css('display', 'flex');
            }
            if (disccondi == 0) { $('#discntrw').show(); }
            else { $('#discntrw').hide(); }
            $('#totordpre').html(totqty.toFixed(2));
            $('#totvalpre').html(totval.toFixed(2));
            calculateDiscount();
        }
        //function openpreview() {
        //    if ($('.ddlff').is(':visible')) {
        //        var ffman = $('#fflist').val(); if (ffman == '' || ffman == null) { var alrt = 'Select Field Force..'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
        //    }
        //    sstk = $('#stocki').val(); if (sstk == '' || sstk == null) { var alrt = 'Select Stockist'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
        //    sstkname = $('#stocki option:selected').text(); if (stkmodes == '') { var alrt = 'Select Customer mode'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
        //    ordate = $('.startDate').val(); if (ordate == '') { var alrt = 'Select Order Date'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
        //    stk = $('#customers').val(); if (stk == '' || stk == null) { var alrt = 'Select Customer'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
        //    stkname = $('#customers option:selected').text();
        //    checkedProducts = getCheckedProducts();
        //    if (checkedProducts.length == 0) { var alrt = 'Select Products for Order'; toggleOffcanvas(); showAndHideAlertBox(alrt); return; }
        //    if (navigator.geolocation) {
        //        navigator.geolocation.getCurrentPosition(
        //            (position) => {
        //                const latitude = position.coords.latitude;
        //                const longitude = position.coords.longitude;
        //                updatePreview(sstkname, stkmodes, ordate, latitude, longitude, stkname, checkedProducts);
        //            },
        //            (error) => {
        //                let alrt;
        //                if (error.code === 1) {
        //                    alrt = 'Location services are disabled. Please enable them and try again.';
        //                } else if (error.code === 2) {
        //                    alrt = 'Unable to retrieve your location. Please check your device settings.';
        //                } else if (error.code === 3) {
        //                    alrt = 'Location request timed out. Please try again.';
        //                } else {
        //                    alrt = 'An unknown error occurred while retrieving location.';
        //                }
        //                toggleOffcanvas();
        //                showAndHideAlertBox(alrt);
        //            }
        //        );
        //    } else {
        //        const alrt = 'Geolocation is not supported by your browser.';
        //        toggleOffcanvas();
        //        showAndHideAlertBox(alrt);
        //    }
        //}
        //function updatePreview(sstkname, stkmodes, ordate, latitude, longitude, stkname, checkedProducts) {
        //    $('#ssnampre').html(sstkname);
        //    $('#cusmonam').html(stkmodes + ' Name :');
        //    $('#ordtpre').html(`${ordate} - ${latitude} - ${longitude}`);
        //    $('#stkpre').html(stkname);
        //    $('#prewprod tbody').html('');
        //    let stri = '';
        //    let totqty = 0;
        //    let totval = 0;
        //    for (let i = 0; i < checkedProducts.length; i++) {
        //        stri += '<tr>' +
        //            '<td><label style="font-size:10px;">' + checkedProducts[i].name + '</label></td>' +
        //            '<td><label style="font-size:10px;">' + checkedProducts[i].odqty + '</label></td>' +
        //            '<td><label style="font-size:10px;">' + checkedProducts[i].orderval + '</label></td>' +
        //            '</tr>';
        //        totqty += parseFloat(checkedProducts[i].odqty) || 0;
        //        totval += parseFloat(checkedProducts[i].orderval) || 0;
        //    }
        //    $('#prewprod tbody').append(stri);
        //if (foccondi == 1) {
        //    $('.focneed').hide();
        //}
        //    $('#totordpre').html(totqty.toFixed(2));
        //    $('#totvalpre').html(totval.toFixed(2));
        //}

        function calculateDiscount() {
            const totvalpre = parseFloat(document.getElementById('totvalpre').innerText) || 0;
            const discper = parseFloat(document.getElementById('discper').value) || 0;

            // Calculate discount amount
            const discountValue = (totvalpre * discper) / 100;
            const totgross = totvalpre - discountValue;
            // Update the Discountvalue label
            document.getElementById('Discountvalue').innerText = discountValue.toFixed(2);
            document.getElementById('Totgross').innerText = totgross.toFixed(2);
        }
        document.getElementById('discper').addEventListener('input', function () {
            let value = parseFloat(this.value) || 0;

            // Clamp value to max 99
            if (value > 99) {
                this.value = 99;

            }
            if (value < 0) {
                this.value = 0;

            }
        });

        // Add event listener to the input field
        document.getElementById('discper').addEventListener('input', calculateDiscount);
        function showAndHideAlertBox(alrt) {
            const alertBox = document.getElementById('alertbox');
            $('.alertmsg').text(alrt);

            alertBox.style.display = 'block';
            setTimeout(() => {
                alertBox.style.display = 'none';
            }, 2000);
        }

    </script>
</body>

</html>
