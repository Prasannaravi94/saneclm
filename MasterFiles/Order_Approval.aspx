<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Order_Approval.aspx.cs" Inherits="MasterFiles_Order_Approval" %>

<!DOCTYPE html>
<html lang="en">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">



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




    <title>Order Status</title>
    <style>
        input[type=text] {
            width: 100%;
            box-sizing: border-box;
            border: 2px solid #ccc;
            border-radius: 4px;
            font-size: 15px;
            background-color: white;
            background-image: url('../images/Orderbook/searchicon.png');
            background-position: 10px 6px;
            background-repeat: no-repeat;
            padding: 5px 20px 5px 40px;
        }

        .input-group .bootstrap-select:not([class*=col-]):not([class*=form-control]):not(.input-group-btn) {
            width: 75%;
        }

        .confirm {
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

            .confirm button {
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

        .imageModal {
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

        .modalImage {
            margin: 5px;
            border-radius: 5px;
        }

        .buhw {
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

        .loader-wrapper {
            top: 0;
            left: 0;
            width: 100vw;
            height: 100vh;
            z-index: 99999;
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
    </style>
</head>
<body>
    <div class="container-fluid p-0" style="position: relative;">
        <header style="position: fixed; z-index: 1; width: 100vw;">
            <nav class="navbar navbar-expand-lg navbar-light sw-bg-color pt-1 pb-0 mb-3">
                <div class="container-fluid">
                    <%--<button class="navbar-toggler" type="button" data-bs-toggle="offcanvas" data-bs-target="#navbarSupportedContent" aria-controls="navbarSupportedContent" aria-expanded="false" aria-label="Toggle navigation">
                        <span class="navbar-toggler-icon"></span>
                    </button>--%>
                    <label style="color: blueviolet;">Approvals</label>
                    <buttton class="btn-primary" style="padding: 6px; border-radius: 8px;" onclick="backurl()">Back</buttton>
                    <%--<div class="collapse navbar-collapse " id="">
                        <ul class="navbar-nav me-auto mb-2 mb-lg-0">
                            <li class="nav-item px-2">
                                <a class="nav-link" aria-current="page" href="../Masterfiles/Order_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Order Status</a>
                            </li>
                            <li class="nav-item px-2">
                                <a class="nav-link" href="../Masterfiles/Priorder_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Primary Order</a>
                            </li>
                            <li class="nav-item px-2">
                                <a class="nav-link" href="../Masterfiles/Secorder_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>" onchange="changetab(2)">Secondary Order</a>
                            </li>
                            <li class="nav-item px-2">
                                <a class="nav-link active" href="#">Approval</a>
                            </li>
                        </ul>
                    </div>--%>

                    <%--<div class="offcanvas offcanvas-start " id="navbarSupportedContent">
                        <div class="offcanvas-header" style="border-bottom: 1px solid">
                            <h5 class="offcanvas-title" id="offcanvasExampleLabel">Order Managemant</h5>
                            <button type="button" class="btn-close text-reset" data-bs-dismiss="offcanvas" aria-label="Close"></button>
                        </div>
                        <ul class="navbar-nav  mb-2 mb-lg-0">--%>
                    <%--me-auto--%>
                    <%--<li class="nav-item px-3" style="background-color: #754bc7;">
                                <a class="nav-link " aria-current="page" href="../Masterfiles/Order_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Order Status</a>
                            </li>
                            <li class="nav-item px-3">
                                <a class="nav-link" href="../Masterfiles/Priorder_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Primary Order</a>
                            </li>
                            <li class="nav-item px-3">
                                <a class="nav-link" href="../Masterfiles/Secorder_booking.aspx?Sf_code=<%=sfcode%>&Div_code=<%=divcode%>">Secondary Order</a>
                            </li>
                            <li class="nav-item px-3">
                                <a class="nav-link active" href="#" style="color: white;">Approval</a>
                            </li>
                        </ul>
                    </div>--%>
                </div>
            </nav>
        </header>

        <div class="px-3">
            <div class="mb-3 row mt-2 " style="margin-left: auto;">
                <div class="col-12 col-xs-12 col-sm-12 col-md-6 col-lg-4 col-xl-4 col-xxl-4 ddlff">
                    <div class="input-group mb-3">
                        <select class="form-select form-select-lg custom-select2" data-live-search="true" id="fflist">
                        </select>
                        <button class="btn btn btn-info" type="button" onclick="loadtable()">GO</button>
                    </div>
                </div>
                <div class="col-12 col-xs-12 col-sm-12 col-md-6 col-lg-4 col-xl-4 col-xxl-4">
                    <input type="text" class="form-control" id="exampleInputEmail1" name="search" placeholder="Search.." style="width: 300px;" onkeyup="filtertable()">
                </div>
                <div class="col-12 col-xs-12 col-sm-12 col-md-6 col-lg-4 col-xl-4 col-xxl-4">
                    <%--<input type="date" class="form-control" id="exampleInputdate" style="width:300px;">--%>
                    <div id="reportrange" style="background: #fff; cursor: pointer; padding: 5px 10px; border: 1px solid #ccc; width: 300px;">
                        <i class="fa fa-calendar"></i>&nbsp;
                        <span></span><i class="fa fa-caret-down"></i>
                    </div>

                </div>
            </div>

            <div class="card mx-0">
                <div class="card-body">
                    <div class="table-responsive">
                        <table id="example" class="table" style="width: 100%">
                            <thead class="th-bg-color">
                                <tr>
                                    <%-- <th class="d-block d-sm-none">gerdg</th>--%>
                                    <th class="all">Customer Name</th>
                                    <th class="all d-none d-md-table-cell" style="text-align:center">Fieldforce Name</th>
                                    <th class="all d-none d-md-table-cell" style="text-align:center">Created Date</th>
                                    <th class="all" style="text-align: center">Status</th>
                                    <th class="all d-sm-block" style="text-align: center">Action</th>
                                    <!--  
                        <th class="none">Created Date</th>
                        <th class="none">Action</th>-->

                                </tr>
                            </thead>
                            <tbody>
                            </tbody>
                        </table>
                    </div>
                </div>
            </div>
        </div>



        <div class="offcanvas offcanvas-end" tabindex="-1" id="offcanvasRight" aria-labelledby="offcanvasRightLabel" style="width: 450px;">
            <div class="offcanvas-header">
                <h5 id="offcanvasRightLabel th-color">ORDER DETAILS</h5>
                <button type="button" class="btn-close text-reset" data-bs-dismiss="offcanvas" aria-label="Close"></button>
            </div>
            <div class="br"></div>
            <div class="offcanvas-body">
                <div class="card">
                    <div class="card-body opd">
                        <div class="d-sm-flex mb-3">
                            <div class="circle-3">
                                <p class="mb-0 w-color">
                                    <label id="stksrtname"></label>
                                </p>
                            </div>
                            <div class="ps-2">
                                <h5>
                                    <label id="stockiname"></label>
                                </h5>
                                <p class="mb-0 mt-1 ">
                                    <label id="custname"></label>
                                </p>
                            </div>
                        </div>
                        <div class="row">
                            <div class="col-4">
                                <div style="display: flex;">
                                    <%--class="d-sm-flex"--%>
                                    <img src="../images/Orderbook/date.svg" alt="date" />
                                    <h5 class="ms-2">
                                        <label id="orddate"></label>
                                    </h5>
                                </div>
                            </div>
                            <div class="col-4">
                                <div style="display: flex;">
                                    <%--class="d-sm-flex"--%>
                                    <img src="../images/Orderbook/money.png" alt="tick" />
                                    <h5 class="ms-2">
                                        <label id="ordvalue"></label>
                                    </h5>
                                </div>
                            </div>
                            <div class="col-4">
                                <div style="display: flex;">
                                    <%--class="d-sm-flex"--%>
                                    <img src="../images/Orderbook/orderid.png" alt="tick" />
                                    <h5 class="ms-2">
                                        <label id="ordid"></label>
                                    </h5>
                                </div>
                            </div>
                        </div>

                    </div>
                </div>
                <div id="ordprods">
                </div>
                <div style="border: 1px solid #ddd; padding: 10px; border-radius: 5px; max-width: 400px;display:none" id="atchdet"></div>
                <div id="imageModal">
                    <button id="closeButton">Close</button>
                    <img id="modalImage" />
                </div>
                <br />
                <div id="totvals" class="card-body opd">
                    <div class="">
                        <div class="row mb-3">
                            <div class="col-1">
                            </div>
                            <div class="col-11">
                                <div class="row">
                                    <div class="col-8">Order Value</div>
                                    <div class="col-4">
                                        <p class="mb-0"><span class="blk-color me-3">:</span><label id="ordval"></label></p>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-1">
                            </div>
                            <div class="col-11">
                                <div class="row">
                                    <div class="col-8">Discount (<label id="discper"></label>%)</div>
                                    <div class="col-4">
                                        <p class="mb-0"><span class="blk-color me-3">:</span><label id="discval"></label></p>
                                    </div>
                                </div>
                            </div>
                        </div>
                        <div class="row mb-3">
                            <div class="col-1">
                            </div>
                            <div class="col-11">
                                <div class="row">
                                    <div class="col-8">Gross Value</div>
                                    <div class="col-4">
                                        <p class="mb-0"><span class="blk-color me-3">:</span><label id="grossval"></label></p>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>


                </div>
                <div style="text-align: center; margin-bottom: 350px; display: none;" id="reasn">
                    Reason
                    <textarea id="reason" style="width: 100%; height: 100px;" class="reason" onkeyup="floady()"> </textarea>
                   <%-- <input id="reason" style="width: 100%; height: 100px;" class="reason" onkeyup="floady()" /> --%>
                    <div class="row">
                        <div class="col-6">
                            <button class="btn btn-success" id="Submit" onclick="savereject()">Submit</button>
                        </div>
                        <div class="col-6">
                            <button id="back" class="btn btn-danger" onclick="closereasn()">Back</button>
                        </div>
                    </div>
                </div>
                <div class="row" style="text-align: center; margin-bottom: 80px;" id="butons">
                    <div class="col-6">
                        <button class="btn btn-success" id="Approv" onclick="approvecon()">Approve</button>
                    </div>
                    <div class="col-6">
                        <button id="reject" class="btn btn-danger" onclick="openreasn(2)">Reject</button>
                    </div>
                </div>
                <label id="accessname" style="font-size: 16px; margin-top: 25px; background: #ff9494;"></label>
                <div id="rejection" style="display: none;">
                    Reject Reason:-
                <label id="rejectreason" style="font-size: 16px; margin-top: 25px; color: red"></label>
                </div>
            </div>
            <div class="buhw" id="buhww"></div>
            <div id="confirmappprove" class="imageModal">
                <p style="color: white;">Do you want to Approve?</p>
                <button onclick="approveConfirm(true)">Yes</button>
                <button onclick="approveConfirm(false)">No</button>
            </div>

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
    <div id="overlay"></div>
    <div id="confirmDialog" class="confirm">
        <p style="color: white;">Do you want to go Back?</p>
        <button onclick="handleConfirm(true)">Yes</button>
        <button onclick="handleConfirm(false)">No</button>
    </div>

    <script src="https://cdn.datatables.net/2.1.8/js/dataTables.js"></script>

    <script src="https://code.jquery.com/jquery-3.3.1.js"></script>
    <script src="https://cdn.datatables.net/1.10.19/js/jquery.dataTables.min.js"></script>
    <script src="https://cdn.datatables.net/responsive/2.2.3/js/dataTables.responsive.min.js"></script>
    <!-- for date range -->
    <script type="text/javascript" src="https://cdn.jsdelivr.net/jquery/latest/jquery.min.js"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/momentjs/latest/moment.min.js"></script>
    <script type="text/javascript" src="https://cdn.jsdelivr.net/npm/daterangepicker/daterangepicker.min.js"></script>
    <link rel="stylesheet" type="text/css" href="https://cdn.jsdelivr.net/npm/daterangepicker/daterangepicker.css" />

    <script type="text/javascript">
        $(function () {

            var start = moment().subtract(6, 'days');
            var end = moment();

            function cb(start, end) {
                $('#reportrange span').html(start.format('DD/MM/YYYY') + ' - ' + end.format('DD/MM/YYYY'));
                fdt = start.format('YYYY-MM-DD');
                tdt = end.format('YYYY-MM-DD');
                //loadtable();
                redirect()
            }

            $('#reportrange').daterangepicker({
                startDate: start,
                endDate: end,
                ranges: {
                    'Today': [moment(), moment()],
                    'Yesterday': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
                    'Last 7 Days': [moment().subtract(6, 'days'), moment()],
                    'Last 30 Days': [moment().subtract(29, 'days'), moment()],
                    'This Month': [moment().startOf('month'), moment().endOf('month')],
                    'Last Month': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')]
                }
            }, cb);

            cb(start, end);

        });
    </script>
    <link rel="stylesheet" href="//cdnjs.cloudflare.com/ajax/libs/bootstrap-select/1.6.3/css/bootstrap-select.min.css" />
    <link href="../../../assets/css/select2.min.css" rel="stylesheet" />
    <script src="//cdnjs.cloudflare.com/ajax/libs/select2/4.0.3/js/select2.full.min.js"></script>
    <script type="text/javascript">
        var Allorders = [], Orders = [], fdt = '', tdt = '';
        const Sf_code = '<%=sfcode%>';
        const Div_code = '<%=divcode%>';
        $(document).ready(function () {
            //loadtable();
            //$(".selectpicker").selectpicker();
            loadfflist(); loadpndlist();
            $(".custom-select2").select2();

            var table = $('#example').DataTable({
                responsive: {
                    details: {
                        type: 'column'
                    }
                },
                scrollX: true,
                scrollCollapse: true,
                scrollY: '500px',
                columnDefs: [{
                    className: 'control',
                    orderable: false,
                    targets: 0
                }],
                searching: false,

                order: [1, 'asc']
            });


            $('#btn-show-all-doc').on('click', expandCollapseAll);

            function expandCollapseAll() {
                table.rows('.parent').nodes().to$().find('td:first-child').trigger('click').length || table.rows(':not(.parent)').nodes().to$().find('td:first-child').trigger('click')
                
            }

        });

        $('#atchdet').on('click', '#preview', function () {
            attachEventListeners(this);
        });

        // Function to add event listeners and open the modal
        function attachEventListeners(preview) {
            const imageModal = document.getElementById('imageModal');
            const modalImage = document.getElementById('modalImage');
            const closeButton = document.getElementById('closeButton');

            if (preview && modalImage && imageModal) {
                
                modalImage.src = preview.src;

                imageModal.style.display = 'flex';

                closeButton.addEventListener('click', function () {
                    imageModal.style.display = 'none';
                });

                imageModal.addEventListener('click', function (event) {
                    if (event.target === imageModal) {
                        imageModal.style.display = 'none';
                    }
                });
            }
        }


        function closereasn() {
            $('#butons').show();
            $('#reasn').hide();

        }

        function openreasn(vs) {
            $('#butons').hide();
            $('#reasn').show();
            $('#reason').val('');
            //$('#reason').attr('placeholder', 'Enter Feedback..');
            const offcanvasBody = document.querySelector('.offcanvas-body');
            const reasonElement = document.getElementById('reasn');

            if (offcanvasBody && reasonElement) {
                const rect = reasonElement.getBoundingClientRect();
                const offset = rect.top + offcanvasBody.scrollTop - offcanvasBody.offsetTop;

                offcanvasBody.scrollTo({
                    top: offset,
                    behavior: 'smooth',
                });
            }
           
        }
        function floady() {
            const offcanvasBody = document.querySelector('.offcanvas-body');
            const reasonElement = document.getElementById('reasn');

            if (offcanvasBody && reasonElement) {
                const rect = reasonElement.getBoundingClientRect();
                const offset = rect.top + offcanvasBody.scrollTop - offcanvasBody.offsetTop;

                offcanvasBody.scrollTo({
                    top: offset,
                    behavior: 'smooth',
                });
            }
        }
       
        function savereject() {
            var reason = $('#reason').val(); if (reason == '') { var alrt = 'Enter The Reject reason...'; showAndHideAlertBox(alrt); return false; }
            $.ajax({
                type: "POST",
                url: "Order_approval.aspx/savereject",
                async: false,
                data: "{'Trans_SlNo':'" + TransSlNo + "','reason':'" + reason + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var messaege = data.d;
                    if (messaege == 'Success') {
                        //alert('Rejected Successfully..');                        
                        toggleOffcanvas(); showAndHideAlertBox('Rejected Successfully..'); redirect();
                        return false;
                        // window.location.reload();
                    }
                },
            });
        }
        function loadpndlist() {            
            $.ajax({
                type: "POST",
                url: "Order_approval.aspx/loadpndlist",
                async: false,
                data: "{'fdt':'" + fdt + "','tdt':'" + tdt + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    Allorders = JSON.parse(data.d) || [];
                    Orders = Allorders;
                    reloadtable();
                },
            });
        }
        function toggleOffcanvas() {
            const offcanvasElement = document.getElementById('offcanvasRight');
            const offcanvasInstance = bootstrap.Offcanvas.getInstance(offcanvasElement);
            const isVisible = offcanvasElement.classList.contains('show');
            if (isVisible) {
                offcanvasInstance.hide();
                console.log("Offcanvas is now hidden.");
            } else {
                console.log("Offcanvas is already hidden.");
            }
        }
        function loadfflist() {
            $.ajax({
                type: "POST",
                url: "Order_Approval.aspx/loadffdetail",
                async: false,
                data: "{}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var fieldforce = JSON.parse(data.d) || [];
                    var Sf_name = $("#fflist");
                    Sf_name.empty();

                    if (fieldforce.length > 0) {
                        Sf_name.append($('<option value="">--- Select Fielf Force---</option>'));
                        for (var i = 0; i < fieldforce.length; i++) {
                            Sf_name.append($('<option value="' + fieldforce[i].Sf_Code + '">' + fieldforce[i].sf_name + '</option>'));
                        }
                    }
                    //Sf_name.selectpicker('refresh');
                    Sf_name.select2({
                        placeholder: "--- Select FieldForce---",
                        allowClear: true
                    });
                },
                error: function (response) { }
            });
        }
        function approvecon() {
            document.getElementById('confirmappprove').style.display = 'block';
            document.getElementById('buhww').style.display = 'block';
        }
        function approveConfirm(isConfirmed) {
            document.getElementById('confirmappprove').style.display = 'none';
            document.getElementById('buhww').style.display = 'none';
            if (isConfirmed) {
                $.ajax({
                    type: "POST",
                    url: "Order_approval.aspx/saveapprov",
                    async: false,
                    data: "{'Trans_SlNo':'" + TransSlNo + "'}",
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (data) {
                        var messaege = JSON.parse(data.d) || [];
                        if (messaege[0].Status == 'Success') {
                            //alert('Approved Successfully..');
                            toggleOffcanvas();
                            showAndHideAlertBox('Approved Successfully..')
                            redirect();
                            return false;
                            // window.location.reload();
                        } else {

                        }
                    },
                });
            } else {
                return;
            }
        }
        function redirect() {
            if (sfco == '' || sfco == null) {
                loadpndlist();
            } else {
                loadtable();
            }
        }
        function showAndHideAlertBox(alrt) {
            const alertBox = document.getElementById('alertbox');
            $('.alertmsg').text(alrt);

            alertBox.style.display = 'block';
            setTimeout(() => {
                alertBox.style.display = 'none';
            }, 2000);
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
        function backtohome() {
            var dAY = moment();
            var mon = dAY.format('MM');
            var yer = dAY.format('YYYY');
            const sfcode = '<%=sfcode%>'; // Get the value rendered from the server
            const result = sfcode.startsWith('MR') ? '1' : '2';
            window.location.href = "../MasterFiles/Dashboard_Menu.aspx?sfcode=<%=sfcode%>&cMnth=" + mon + "&cYr=" + yer + "&div_code=<%=divcode%>&sf_type=" + result + "";
        }
        function filtertable() {
            var input, filter, table, tr, td, i, txtValue;
            input = document.getElementById("exampleInputEmail1");
            filter = input.value.toUpperCase();
            table = document.getElementById("example");
            tr = table.getElementsByTagName("tr");

            for (i = 1; i < tr.length; i++) {
                tr[i].style.display = "none";
                let td1 = tr[i].getElementsByTagName("td")[0];
                let td3 = tr[i].getElementsByTagName("td")[2];
                if (td1 || td3) {
                    let txtValue1 = td1 ? (td1.textContent || td1.innerText) : "";
                    let txtValue3 = td3 ? (td3.textContent || td3.innerText) : "";

                    if (txtValue1.toUpperCase().indexOf(filter) > -1 || txtValue3.toUpperCase().indexOf(filter) > -1) {
                        tr[i].style.display = "";
                    }
                }
            }
        }
        var sfco = '', TransSlNo = '';
        function loadtable() {
            <%--var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }--%>
            sfco = $("#fflist").val();
            $.ajax({
                type: "POST",
                url: "Order_approval.aspx/loadtable",
                async: false,
                data: "{'fdt':'" + fdt + "','tdt':'" + tdt + "','sfcode':'" + sfco + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    Allorders = JSON.parse(data.d) || [];
                    Orders = Allorders;
                    reloadtable();
                },
                error: function (response) { }
            });
        }
        function reloadtable() {
            $('#example tbody').html('');
            var str = '', stru='';
            if (Orders.length > 0) {
                for (var i = 0; i < Orders.length; i++) {
                    var staclr = '', stats = '', orderty = '';
                    if (Orders[i].approve_flag == 0 || Orders[i].approve_flag == 1) { staclr = 'y', stats = 'MGR Pending'; }
                    else if (Orders[i].approve_flag == 3) { staclr = 'y', stats = 'Admin Pending'; }
                    else if (Orders[i].approve_flag == 4) { staclr = 'g', stats = 'Approved'; }
                    else if (Orders[i].approve_flag == -1) { staclr = 'r', stats = 'Rejected'; }
                    if (Orders[i].ordertype == 'Primary') { orderty = 'circle-1'; } else { orderty = 'circle-2' }
                    str = '<tr>/*< td class="d-block d-sm-none" ></td>*/<td><div class="d-sm-flex"><div class=' + orderty + '><p class="mb-0 w-color">' + Orders[i].ordertype.substring(0, 1) + '</p></div><div class="ps-2"><h5>' + Orders[i].Stockist_Name + '</h5> ' +
                        '<p class="mb-0 mt-1 ">' + Orders[i].DHP_Name + ' - (' + Orders[i].ordertype + ')</p></div><div class="ps-2 d-block d-sm-none"><h5>' + Orders[i].Order_Date + '</h5></div><div class="ps-2 d-block d-sm-none"><h5>' + Orders[i].sfname + '</h5></div></div></td><td class="d-none d-md-table-cell" style="text-align:center">' + Orders[i].sfname +'</td><td class="d-none d-md-table-cell" style="text-align:center">' + Orders[i].Order_Date + '</td><td  style="text-align:center"><span class="badge ' + staclr + '-color blk-color">' + stats + '</span></td> ' +
                        '<td class="d-sm-block" data-bs-toggle="offcanvas" data-bs-target="#offcanvasRight" style="text-align:center" onclick="viewordlist(\'' + Orders[i].Trans_SlNo + '\')"><img src="../images/Orderbook/eyeicon.svg"><span class="th-color ms-1 pointer">View & Approve</span></td> ' +
                        '<!-- <td class="">22/10/2023</td><td class="" data-bs-toggle="offcanvas" data-bs-target="#offcanvasRight"><img src="../images/Orderbook/eyeicon.svg"><span class="th-color ms-1 pointer">View</span></td> --></tr > ';
                   
                    $('#example tbody').append(str);
                    
                }
            }
            else {
                str = '<tr><td colspan="5" style="text-align:center;">No Data Found...</td></tr>';
                $('#example tbody').append(str);
            }

        }
        function viewordlist(Trans_SlNo) {
            TransSlNo = Trans_SlNo;
            closereasn();
            <%--var Divcode = '<%=Session["div_code"]%>';
            if (Divcode == '') {
                window.location.href = '../index.aspx';
            }--%>

            if (sfco == null) { sfco = Sf_code; }
            $.ajax({
                type: "POST",
                url: "Order_approval.aspx/viewordlist",
                async: false,
                data: "{'Trans_SlNo':'" + Trans_SlNo + "','sfcode':'" + sfco + "'}",
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (data) {
                    var prodlist = JSON.parse(data.d) || [];
                    if (prodlist.length > 0) {
                        $('#stockiname').html(prodlist[0].Stockist_Name);
                        $('#stksrtname').html(prodlist[0].ordertype.substring(0, 1));
                        $('#custname').html(prodlist[0].DHP_Name + '  [' + prodlist[0].ordertype + ']');
                        $('#orddate').html(prodlist[0].order_date);
                        $('#ordid').html(prodlist[0].Trans_SlNo);

                        $('#ordprods').html('');
                        var str = '', totord = 0;
                        for (var j = 0; j < prodlist.length; j++) {
                            str += '<div class="card odl"><div class="card-header"><h5 class="th-color">' + prodlist[j].Product_Name + '</h5></div> ' +
                                '<div class="card-body" ><div class="row mb-3"><div class="col-6"><div class="row"><div class="col-6">Rate</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>' + prodlist[j].Order_Rate + '</p></div></div></div>' +
                                '<div class="col-6"><div class="row"><div class="col-6">Discount</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>' + prodlist[j].Discount + '%</p></div></div></div></div> ' +
                                '<div class="row"><div class="col-6"><div class="row"><div class="col-6">Value</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>' + prodlist[j].Order_value + '</p></div></div></div>' +
                                '<div class="col-6"><div class="row"><div class="col-6">Quantity</div><div class="col-6"> <p class="mb-0"><span class="blk-color me-3"> :</span>' + prodlist[j].Order_Sal_Qty + '</p></div></div></div></div></div >' +
                                '<div class="card-footer"><h5 class="mb-2">Remarks :</h5><p class="mb-0">' + prodlist[j].Remarks + '</p></div></div>';
                            totord += prodlist[j].Order_value;

                        }
                        var grsval = (prodlist[0].grsval === 0) ? totord : prodlist[0].grsval;
                        $('#ordvalue').html(grsval.toFixed(2));
                        $('#ordprods').append(str);

                        $('#ordval').html(prodlist[0].netval.toFixed(2));
                        $('#discval').html(prodlist[0].disval.toFixed(2));
                        $('#discper').html(prodlist[0].discper.toFixed(2));
                        $('#grossval').html(prodlist[0].grsval.toFixed(2));

                        if (prodlist[0].acces == '<%=sfcode%>') { $('#Approv').prop("disabled", false); $('#reject').prop("disabled", false); $('#accessname').hide(); }
                        else { $('#Approv').prop("disabled", true); $('#reject').prop("disabled", true); $('#accessname').html('Pending With ' + prodlist[0].access_name); $('#accessname').show(); }

                        if (prodlist[0].approve_flag == '-1') {
                            $('#butons').hide(); $('#rejectreason').show(); $('#rejectreason').html((prodlist[0].reject_Reason).trim()); $('#rejection').show(); $('#accessname').show(); $('#accessname').html('Rejected By ' + prodlist[0].access_name); 
                        }
                        else if (prodlist[0].approve_flag == '4') {
                            $('#butons').hide(); $('#rejection').hide(); $('#accessname').hide();
                        }
                        else {
                            $('#butons').show(); $('#rejectreason').hide(); $('#rejection').hide(); $('#accessname').html('Pending With ' + prodlist[0].access_name); $('#accessname').show();
                        }

                        if (prodlist[0].acces == '<%=sfcode%>') { $('#Approv').prop("disabled", false); $('#reject').prop("disabled", false); $('#accessname').hide();  }
                        else { $('#Approv').prop("disabled", true); $('#reject').prop("disabled", true); }

                        if (prodlist[0].attachname != '') {
                            const { origin } = window.location;                    
                            $('#atchdet').html('');
                            var str = '<h5>Attachments</h5><div style="display: flex; align-items: center; gap: 10px;"><img id = "preview" src = "' + origin +'/orderbookattach/' + prodlist[0].subfold + '/'+prodlist[0].attachname+' " style = "width: 100px; height: auto; border-radius: 5px; cursor: pointer;" > ' +
                                '<div><p style="margin: 0; font-weight: bold;">Name: ' + prodlist[0].attachname +'</p> ' +
                                '<button class="d-none d-lg-block" style="text-decoration: none; padding: 5px 10px; background-color: #008CBA; color: white; border: none; border-radius: 5px; cursor: pointer;"  ' +
                                ' onclick=\'downloadImage("' + origin +'/orderbookattach/' + prodlist[0].subfold + '/' + prodlist[0].attachname + '", "' + prodlist[0].attachname +'")\'>Download</button></div></div> ';
                            $('#atchdet').append(str);   
                            $('#atchdet').show();

                        } else {
                            $('#atchdet').hide();
                        }

                    } else {
                        $('#ordprods').html('');
                    }

                },
                error: function (response) { }
            });
        }

        //function previewImage(imageSrc) {
        //    // Create a modal for full-screen preview
        //    const modal = document.createElement('div');
        //    modal.style.position = 'fixed';
        //    modal.style.top = '0';
        //    modal.style.left = '0';
        //    modal.style.width = '100%';
        //    modal.style.height = '100%';
        //    modal.style.backgroundColor = 'rgba(0, 0, 0, 0.8)';
        //    modal.style.display = 'flex';
        //    modal.style.justifyContent = 'center';
        //    modal.style.alignItems = 'center';
        //    modal.style.zIndex = '1000';

        //    // Create the image element
        //    const img = document.createElement('img');
        //    img.src = imageSrc;
        //    img.style.maxWidth = '90%';
        //    img.style.maxHeight = '90%';
        //    img.style.borderRadius = '5px';

        //    // Add a close button
        //    const closeButton = document.createElement('button');
        //    closeButton.textContent = 'Close';
        //    closeButton.style.position = 'absolute';
        //    closeButton.style.top = '20px';
        //    closeButton.style.right = '20px';
        //    closeButton.style.padding = '10px 15px';
        //    closeButton.style.backgroundColor = '#f44336';
        //    closeButton.style.color = 'white';
        //    closeButton.style.border = 'none';
        //    closeButton.style.borderRadius = '5px';
        //    closeButton.style.cursor = 'pointer';
        //    closeButton.onclick = () => document.body.removeChild(modal);

        //    // Append the elements to the modal
        //    modal.appendChild(img);
        //    modal.appendChild(closeButton);

        //    // Add the modal to the body
        //    document.body.appendChild(modal);
        //}
        function downloadImage(imageSrc, fileName) {
            fetch(imageSrc, { mode: 'cors' }) // Ensure CORS is enabled for the external resource
                .then(response => {
                    if (!response.ok) {
                        throw new Error('Network response was not ok');
                    }
                    return response.blob(); // Convert the response to a blob
                })
                .then(blob => {
                    const url = URL.createObjectURL(blob); // Create a temporary URL for the blob
                    const a = document.createElement('a'); // Create a download link
                    a.href = url;
                    a.download = fileName; // Set the filename for the download
                    document.body.appendChild(a); // Append the link to the DOM
                    a.click(); // Trigger the download
                    document.body.removeChild(a); // Clean up
                    URL.revokeObjectURL(url); // Release the URL
                })
                .catch(error => {
                    console.error('There was a problem with the fetch operation:', error);
                });
        }


    </script>
</body>
</html>


